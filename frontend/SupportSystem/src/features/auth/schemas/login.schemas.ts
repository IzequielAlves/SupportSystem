import { z } from "zod";

export const loginSchema = z.object({
  username: z.string().trim().min(1, "Missing username"),
  password: z.string().trim().min(1, "Missing password"),
});

export type LoginFormData = z.infer<typeof loginSchema>;
