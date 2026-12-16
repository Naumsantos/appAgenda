export interface ProblemDetails {
  type?: string
  title?: string
  status?: number
  detail?: string
  instance?: string
  errors?: Record<string, string[]>
}

export class ApiProblemError extends Error {
  readonly status: number
  readonly problem: ProblemDetails

  constructor(
    status: number,
    problem: ProblemDetails,
  ) {
    super(getProblemMessage(status, problem))
    this.name = 'ApiProblemError'
    this.status = status
    this.problem = problem
  }
}

let accessTokenProvider: () => string | null = () => null

const knownMessages = new Map<string, string>([
  ['The name must contain between 3 and 100 characters.', 'O nome deve ter entre 3 e 100 caracteres.'],
  ['At least one email is required.', 'Informe pelo menos um email.'],
  ['Each email must have a valid format.', 'Informe um endereço de email válido.'],
  [
    'Each email must have a valid format and be at most 256 characters.',
    'Informe um endereço de email válido com até 256 caracteres.',
  ],
  ['At least one phone is required.', 'Informe pelo menos um telefone.'],
  [
    'Each phone must contain 10 or 11 digits and only supported formatting.',
    'Cada telefone deve conter 10 ou 11 dígitos e usar apenas formatos aceitos.',
  ],
  ['The password must contain a digit.', 'A senha deve conter pelo menos um número.'],
  ['The password must contain a lowercase letter.', 'A senha deve conter uma letra minúscula.'],
  ['The password must contain an uppercase letter.', 'A senha deve conter uma letra maiúscula.'],
  ['The password must contain a symbol.', 'A senha deve conter um símbolo.'],
  ['An account with this email already exists.', 'Já existe uma conta com este email.'],
  [
    'The password does not meet the security requirements.',
    'A senha não atende aos requisitos de segurança. Confira os critérios e tente novamente.',
  ],
  ['A contact with this name already exists.', 'Já existe um contato com este nome.'],
  ['An email already belongs to an active contact.', 'Este e-mail já pertence a um contato ativo.'],
  ['A phone already belongs to an active contact.', 'Este telefone já pertence a um contato ativo.'],
  ['An email already belongs to a contact.', 'Este e-mail já pertence a outro contato.'],
  ['No values are available to restore.', 'Não há e-mails ou telefones disponíveis para restaurar.'],
  ['Contact not found.', 'O contato não foi encontrado.'],
  ['Authentication is required.', 'Entre na sua conta para continuar.'],
  ['Email ou senha inválidos.', 'Email ou senha inválidos.'],
])

const fallbackMessages = new Map<number, string>([
  [400, 'Confira os dados informados e tente novamente.'],
  [401, 'Sua sessão expirou ou os dados de acesso são inválidos. Entre novamente.'],
  [403, 'Você não tem permissão para realizar esta ação.'],
  [404, 'O conteúdo solicitado não foi encontrado.'],
  [409, 'Não foi possível concluir a operação porque há um conflito com os dados existentes.'],
  [429, 'Muitas solicitações foram feitas. Aguarde um pouco e tente novamente.'],
  [503, 'A agenda está temporariamente indisponível. Tente novamente.'],
])

export function setAccessTokenProvider(provider: () => string | null): void {
  accessTokenProvider = provider
}

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? '/api'

export async function request<T>(
  path: string,
  init: RequestInit = {},
): Promise<T> {
  const headers = new Headers(init.headers)
  headers.set('Accept', 'application/json, application/problem+json')

  if (init.body && !(init.body instanceof FormData) && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }

  const accessToken = accessTokenProvider()
  if (accessToken) {
    headers.set('Authorization', `Bearer ${accessToken}`)
  }

  let response: Response
  try {
    response = await fetch(`${apiBaseUrl}${path}`, { ...init, headers })
  } catch (reason) {
    if (reason instanceof TypeError) {
      throw new Error('Não foi possível conectar à agenda. Verifique sua conexão e tente novamente.')
    }

    throw reason
  }

  if (response.status === 204) {
    return undefined as T
  }

  if (!response.headers.get('content-type')?.includes('json')) {
    if (!response.ok) {
      throw new ApiProblemError(response.status, {
        title: response.statusText,
      })
    }

    throw new Error('A agenda retornou uma resposta em formato não reconhecido.')
  }

  let body: unknown
  try {
    body = await response.json()
  } catch (reason) {
    if (reason instanceof SyntaxError || reason instanceof TypeError) {
      throw new Error('A agenda retornou uma resposta inválida. Tente novamente.')
    }

    throw reason
  }

  if (!response.ok) {
    throw new ApiProblemError(response.status, parseProblemDetails(body))
  }

  return body as T
}

function getProblemMessage(status: number, problem: ProblemDetails): string {
  const validationMessages = Object.values(problem.errors ?? {})
    .flat()
    .map((message) => knownMessages.get(message))
    .filter((message): message is string => message !== undefined)
  if (validationMessages.length > 0) {
    return [...new Set(validationMessages)].join(' ')
  }

  const translatedDetail = problem.detail ? knownMessages.get(problem.detail) : undefined
  if (translatedDetail) {
    return translatedDetail
  }

  if (status >= 500) {
    return status === 503
      ? 'A agenda está temporariamente indisponível. Tente novamente.'
      : 'Não foi possível concluir a solicitação. Tente novamente.'
  }

  return fallbackMessages.get(status) ?? 'Não foi possível concluir a solicitação. Tente novamente.'
}

function parseProblemDetails(value: unknown): ProblemDetails {
  if (!isRecord(value)) {
    return { title: 'A solicitação falhou.' }
  }

  const errors = isRecord(value.errors)
    ? Object.fromEntries(
        Object.entries(value.errors).map(([field, messages]) => [
          field,
          Array.isArray(messages)
            ? messages.filter((message): message is string => typeof message === 'string')
            : [],
        ]),
      )
    : undefined

  return {
    type: asString(value.type),
    title: asString(value.title),
    status: typeof value.status === 'number' ? value.status : undefined,
    detail: asString(value.detail),
    instance: asString(value.instance),
    errors,
  }
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null && !Array.isArray(value)
}

function asString(value: unknown): string | undefined {
  return typeof value === 'string' ? value : undefined
}
