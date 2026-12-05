import { createFileRoute } from "@tanstack/react-router";
import { Button } from "@components/ui/button";
import { CircleX, KeyRound, LockIcon, UserRound } from "lucide-react";
import { Input } from "@components/ui/input";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import {
  loginSchema,
  type LoginFormData,
} from "../../features/auth/schemas/login.schemas";

export const Route = createFileRoute("/_auth/Login")({
  component: RouteComponent,
});

function RouteComponent() {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginFormData>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      username: "",
      password: "",
    },
  });

  function onValidSubmit(data: LoginFormData) {
    console.log("Testing...", data);
  }

  return (
    <div className="relative flex flex-col items-center justify-center w-full min-h-screen">
      <div className="absolute inset-0 bg-background" />
      <form onSubmit={handleSubmit(onValidSubmit)}>
        <div className="relative flex flex-col items-center gap-y-3 bg-primary border-2 rounded-lg py-4 px-8">
          <h1 className="text-secondary font-bold text-2xl">Support System</h1>

          <div className="grid grid-cols-[110px_1fr] gap-3 text-secondary">
            <label
              htmlFor="user"
              className="flex items-center gap-2 text-sm font-medium text-secondary"
            >
              <UserRound size={16} />
              User:
            </label>

            <Input id="user" type="text" {...register("username")} />

            <label
              htmlFor="pswd"
              className="flex items-center gap-2 text-sm font-medium text-secondary"
            >
              <LockIcon size={16} />
              <span>Password:</span>
            </label>

            <Input id="pswd" type="password" {...register("password")} />
          </div>

          {(errors.username || errors.password) && (
            <span className="flex items-center gap-1 text-xs text-red-500">
              <CircleX size={14} />
              Username and password are required.
            </span>
          )}

          <Button variant="secondary" type="submit">
            <KeyRound />
            Login
          </Button>
        </div>
      </form>
      <p className="relative text-foreground text-sm font-bold">
        v0.01 (BETA) - by Izequiel Alves
      </p>
    </div>
  );
}
