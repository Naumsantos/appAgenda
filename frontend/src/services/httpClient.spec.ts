import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { request, setAccessTokenProvider } from './httpClient'

function problemResponse(status: number, body: unknown): Response {
  return new Response(JSON.stringify(body), {
    status,
    headers: { 'Content-Type': 'application/problem+json' },
  })
}

describe('httpClient error messages', () => {
  beforeEach(() => {
    setAccessTokenProvider(() => null)
    vi.stubGlobal('fetch', vi.fn())
  })

  afterEach(() => {
    vi.unstubAllGlobals()
    vi.restoreAllMocks()
  })

  it('translates known validation errors from ProblemDetails', async () => {
    vi.mocked(fetch).mockResolvedValue(problemResponse(400, {
      title: 'One or more validation errors occurred.',
      errors: {
        name: ['The name must contain between 3 and 100 characters.'],
      },
    }))

    await expect(request('/contacts', { method: 'POST', body: '{}' }))
      .rejects.toMatchObject({
        name: 'ApiProblemError',
        message: 'O nome deve ter entre 3 e 100 caracteres.',
      })
  })

  it('does not expose unknown server details or English fallback text', async () => {
    vi.mocked(fetch).mockResolvedValue(problemResponse(500, {
      title: 'Internal server error',
      detail: 'Database password and stack trace',
    }))

    await expect(request('/contacts')).rejects.toMatchObject({
      name: 'ApiProblemError',
      message: 'Não foi possível concluir a solicitação. Tente novamente.',
    })
  })

  it('uses a localized fallback for a non-JSON API error', async () => {
    vi.mocked(fetch).mockResolvedValue(new Response('unavailable', {
      status: 503,
      statusText: 'Service Unavailable',
    }))

    await expect(request('/contacts')).rejects.toMatchObject({
      name: 'ApiProblemError',
      message: 'A agenda está temporariamente indisponível. Tente novamente.',
    })
  })

  it('does not expose parser errors when the API returns invalid JSON', async () => {
    vi.mocked(fetch).mockResolvedValue(new Response('invalid', {
      status: 500,
      headers: { 'Content-Type': 'application/problem+json' },
    }))

    await expect(request('/contacts')).rejects.toMatchObject({
      message: 'A agenda retornou uma resposta inválida. Tente novamente.',
    })
  })
})
