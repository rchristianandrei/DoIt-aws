import { Spinner } from "@/components/ui/spinner";

export function LoadingScreen({ message }: { message?: string }) {
  return (
    <div className="flex min-h-svh w-full flex-col items-center justify-center gap-3">
      <Spinner className="size-8" />
      <p className="text-sm text-muted-foreground">
        {message || "Loading Do It!..."}
      </p>
    </div>
  );
}
