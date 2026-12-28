"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/providers/auth-provider";
import { LoadingScreen } from "@/components/loading-screen";

export default function GuestLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  const { status } = useAuth();
  const router = useRouter();

  useEffect(() => {
    if (status === "in") router.replace("/");
  }, [status, router]);

  if (status === "loading" || status === "in") return <LoadingScreen />;

  return <>{children}</>;
}
