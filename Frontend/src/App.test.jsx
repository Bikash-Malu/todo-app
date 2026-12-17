import { render, screen, waitFor } from '@testing-library/react'
import { afterEach, expect, test, vi } from 'vitest'
import App from './App'

afterEach(() => vi.restoreAllMocks())

test('shows todos returned by the API', async () => {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue({
    ok: true,
    json: async () => [{ id: 1, title: 'Learn Azure', isCompleted: false }],
  }))

  render(<App />)

  expect(await screen.findByText('Learn Azure')).toBeInTheDocument()
})

test('shows an error when the API is unreachable', async () => {
  vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error('down')))

  render(<App />)

  await waitFor(() => expect(screen.getByText(/Could not reach the API/)).toBeInTheDocument())
})
