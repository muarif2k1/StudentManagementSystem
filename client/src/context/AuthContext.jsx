import React, { createContext, useContext, useState, useCallback } from "react";
import { login as loginApi } from "../api/authApi";

const AuthContext = createContext(null);

export const AuthProvider = ({ children }) => {
  const [username, setUsername] = useState(localStorage.getItem("username"));
  const [token, setToken] = useState(localStorage.getItem("token"));

  const login = useCallback(async (user, password) => {
    const result = await loginApi(user, password);
    localStorage.setItem("token", result.token);
    localStorage.setItem("username", result.username);
    setToken(result.token);
    setUsername(result.username);
    return result;
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem("token");
    localStorage.removeItem("username");
    setToken(null);
    setUsername(null);
  }, []);

  const value = {
    isAuthenticated: Boolean(token),
    username,
    login,
    logout,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
};

export const useAuth = () => {
  const ctx = useContext(AuthContext);
  if (!ctx) {
    throw new Error("useAuth must be used within an AuthProvider");
  }
  return ctx;
};
