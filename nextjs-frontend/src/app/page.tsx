"use client";

import { Button } from "@/components/ui/button";

export default function Home() {
  return (
    <Button className="inline" onClick={() => alert("Hi")}>
      Click me
    </Button>
  );
}
