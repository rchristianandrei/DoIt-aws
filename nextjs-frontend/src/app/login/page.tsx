"use client";
import { useEffect, useState } from "react";
import { Button } from "@/components/ui/button";
import {
  Card,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";

export default function Login() {
  const [email, setEmail] = useState<string | null>(null);
  const [status, setStatus] = useState<"loading" | "in" | "out" | "error">(
    "loading",
  );

  useEffect(() => {
    fetch("/api/me")
      .then(async (res) => {
        if (res.status === 401) return setStatus("out");
        if (!res.ok) return setStatus("error");
        setEmail((await res.json()).email);
        setStatus("in");
      })
      .catch(() => setStatus("error"));
  }, []);

  return (
    <main className="flex min-h-svh items-center justify-center p-4">
      <Card className="w-full max-w-sm">
        <CardHeader>
          <CardTitle>DoIt</CardTitle>
          <CardDescription>
            {status === "loading" && "Loading…"}
            {status === "in" && `Signed in as ${email}`}
            {status === "out" && "Sign in to continue"}
            {status === "error" &&
              "Couldn't reach the API. Check that it's running."}
          </CardDescription>
        </CardHeader>
        <CardFooter>
          {status === "out" && (
            <Button
              className="w-full"
              onClick={() => (window.location.href = "/bff/login")}
            >
              Sign in
            </Button>
          )}
          {status === "in" && (
            <form action="/bff/logout" method="post">
              <Button type="submit" variant="outline">
                Sign out
              </Button>
            </form>
          )}
        </CardFooter>
      </Card>
    </main>
  );
}
