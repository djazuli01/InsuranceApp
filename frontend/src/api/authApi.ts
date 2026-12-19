import type { LoginResponse, RegisterResponse } from '../types/insurance'
import { API_BASE, ensureOk } from './apiClient'

export async function registerUser(
  username: string,
  password: string,
): Promise<RegisterResponse> {
  const response = await fetch(`${API_BASE}/api/auth/register`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
    body: JSON.stringify({ username, password }),
  })
  await ensureOk(response)
  return (await response.json()) as RegisterResponse
}

export async function loginUser(
  username: string,
  password: string,
): Promise<LoginResponse> {
  const response = await fetch(`${API_BASE}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
    body: JSON.stringify({ username, password }),
  })
  await ensureOk(response)
  return (await response.json()) as LoginResponse
}

/**
 * Calls POST /api/auth/refresh with a valid (non-expired) Bearer access token
 * and the current opaque refresh token (per the project's Option 2 decision).
 */
export async function refreshTokens(
  accessToken: string,
  refreshToken: string,
): Promise<LoginResponse> {
  const response = await fetch(`${API_BASE}/api/auth/refresh`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Accept: 'application/json',
      Authorization: `Bearer ${accessToken}`,
    },
    body: JSON.stringify({ refreshToken }),
  })
  await ensureOk(response)
  return (await response.json()) as LoginResponse
}

export async function logoutSession(
  accessToken: string,
  refreshToken: string,
): Promise<void> {
  const response = await fetch(`${API_BASE}/api/auth/logout`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${accessToken}`,
    },
    body: JSON.stringify({ refreshToken }),
  })
  if (!response.ok && response.status !== 401) {
    await ensureOk(response)
  }
}
