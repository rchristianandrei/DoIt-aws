"use client";

import { createContext, useContext, useEffect, useState } from "react";
import { authService } from "@/lib/services/auth";

type Auth = { email: string; status: "loading" | "in" | "out" | "error" };

const AuthContext = createContext<Auth | null>(null);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [auth, setAuth] = useState<Auth>({ email: "", status: "loading" });

  useEffect(() => {
    authService
      .getMe()
      .then(({ email }) => setAuth({ email, status: "in" }))
      .catch((err) =>
        setAuth({
          email: "",
          status: err.response?.status === 401 ? "out" : "error",
        }),
      );
  }, []);

  return <AuthContext.Provider value={auth}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used inside AuthProvider");
  return ctx;
}
