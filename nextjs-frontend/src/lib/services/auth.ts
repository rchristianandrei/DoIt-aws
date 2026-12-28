import { api } from "@/lib/api";

export const authService = {
  getMe: () => api.get<{ email: string }>("/me").then((r) => r.data),
};
