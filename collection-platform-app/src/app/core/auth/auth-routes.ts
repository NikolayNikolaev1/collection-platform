const AUTH_API_PREFIX = '/api/auth';

export const AUTH_API_ROUTES = {
  register: `${AUTH_API_PREFIX}/register`,
  login: `${AUTH_API_PREFIX}/login`,
  googleLogin: `${AUTH_API_PREFIX}/google`,
  refresh: `${AUTH_API_PREFIX}/refresh`,
  logout: `${AUTH_API_PREFIX}/logout`,
  passwordForgot: `${AUTH_API_PREFIX}/password/forgot`,
  passwordReset: `${AUTH_API_PREFIX}/password/reset`,
} as const;

export const ANONYMOUS_AUTH_PATHS = [
  AUTH_API_ROUTES.register,
  AUTH_API_ROUTES.login,
  AUTH_API_ROUTES.googleLogin,
  AUTH_API_ROUTES.refresh,
  AUTH_API_ROUTES.passwordForgot,
  AUTH_API_ROUTES.passwordReset,
] as const;
