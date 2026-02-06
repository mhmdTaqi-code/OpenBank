import React, { createContext, useContext, useEffect, useState } from 'react';
import { apiClient, loadAccessTokenFromStorage, setAccessToken } from '../api/client';

type User = {
  id: string;
  email: string;
};

type AuthContextValue = {
  user: User | null;
  token: string | null;
  login: (email: string, password: string) => Promise<void>;
  register: (email: string, password: string) => Promise<void>;
  logout: () => void;
};

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [user, setUser] = useState<User | null>(null);
  const [token, setTokenState] = useState<string | null>(null);

  useEffect(() => {
    const stored = loadAccessTokenFromStorage();
    if (stored) {
      setTokenState(stored);
      setAccessToken(stored);
      // optional: call /auth/me to hydrate user
    }
  }, []);

  const login = async (email: string, password: string) => {
    const res = await apiClient.post('/auth/login', { email, password });
    const { token: jwt, user: userDto } = res.data;

    setTokenState(jwt);
    setAccessToken(jwt);
    setUser({ id: userDto.id, email: userDto.email });
  };

  const register = async (email: string, password: string) => {
    const res = await apiClient.post('/auth/register', { email, password });
    const { token: jwt, user: userDto } = res.data;

    setTokenState(jwt);
    setAccessToken(jwt);
    setUser({ id: userDto.id, email: userDto.email });
  };

  const logout = () => {
    setUser(null);
    setTokenState(null);
    setAccessToken(null);
  };

  const value: AuthContextValue = { user, token, login, register, logout };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useAuth = (): AuthContextValue => {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
};

