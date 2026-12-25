import { AuthTokensResponse } from 'app/core/api';

export function createTokens(email = 'ada@example.com'): AuthTokensResponse {
  return {
    accessToken: createJwt(email),
    accessTokenExpiresAt: '2099-01-01T00:00:00Z',
    refreshToken: 'refresh-token',
    refreshTokenExpiresAt: '2099-01-08T00:00:00Z',
  };
}

export function createJwt(email: string): string {
  const payload = btoa(JSON.stringify({ email })).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/g, '');
  return `header.${payload}.signature`;
}
