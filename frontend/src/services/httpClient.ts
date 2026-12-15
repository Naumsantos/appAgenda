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
    const validationMessages = Object.values(problem.errors ?? {}).flat()
    const fallbackMessage =
      validationMessages.length > 0
        ? validationMessages.join(' ')
        : problem.title ?? `The request failed with status ${status}.`
    super(problem.detail || fallbackMessage)
    this.name = 'ApiProblemError'
    this.status = status
    this.problem = problem
  }
}

let accessTokenProvider: () => string | null = () => null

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

  const response = await fetch(`${apiBaseUrl}${path}`, { ...init, headers })
  if (response.status === 204) {
    return undefined as T
  }

  if (!response.headers.get('content-type')?.includes('json')) {
    if (!response.ok) {
      throw new ApiProblemError(response.status, {
        title: response.statusText || 'The request failed.',
      })
    }

    throw new Error('The API returned an unsupported response format.')
  }

  const body: unknown = await response.json()
  if (!response.ok) {
    throw new ApiProblemError(response.status, parseProblemDetails(body))
  }

  return body as T
}

function parseProblemDetails(value: unknown): ProblemDetails {
  if (!isRecord(value)) {
    return { title: 'The request failed.' }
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
