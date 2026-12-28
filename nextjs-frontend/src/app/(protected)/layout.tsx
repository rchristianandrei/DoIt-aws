"use client";

import { useEffect } from "react";
import { useAuth } from "@/providers/auth-provider";
import { AppShell } from "@/components/app-shell";
import { LoadingScreen } from "@/components/loading-screen";

export default function ProtectedLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  const { status } = useAuth();

  useEffect(() => {
    // full page navigation, since /bff is handled by the backend
    if (status === "out") window.location.assign("/bff/login");
  }, [status]);

  if (status === "error") return <p>Something went wrong. Try refreshing.</p>;
  if (status !== "in") return <LoadingScreen />;

  return <AppShell>{children}</AppShell>;
}
