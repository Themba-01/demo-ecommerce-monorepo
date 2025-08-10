// File: C:\Users\USER\demo-ecommerce-monorepo\apps\frontend\src\app\core\constants\endpoints.constants.ts
export function getEndpoints() {
  const API_BASE_URL = 'http://localhost:5100';
  return {
    auth: {
      v1: {
        authentication: `${API_BASE_URL}/api/authentication/register`,
        login: `${API_BASE_URL}/api/authentication/login`,
        refreshToken: `${API_BASE_URL}/api/authentication/refresh-token`,
      },
    },
    user: {
      v1: {
        user: `${API_BASE_URL}/api/user`,
        pokemonCatch: `${API_BASE_URL}/api/user/pokemon-catch`,
      },
    },
    products: {
      v1: {
        products: `${API_BASE_URL}/api/products`,
      },
    },
    analytics: {
      v1: {
        realtimeUsers: `${API_BASE_URL}/api/analytics/realtime-users`,
      },
    },
    pokemon: {
      v1: {
        pokemon: (idOrName: string | number) => `${API_BASE_URL}/api/pokemon/${idOrName}`,
      },
    },
  };
}