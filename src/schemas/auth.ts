import { z } from "zod";

export const signInSchema = z.object({
  email: z.string().email("Invalid email"),
  password: z.string().min(1, "Password required"),
});

export const publicRegisterSchema = z.object({
  email: z.string().email("Invalid email"),
  password: z.string().min(12, "At least 12 characters"),
  ageConfirm: z.boolean().refine((v) => v === true, "You must be 18+"),
  terms: z.boolean().refine((v) => v === true, "You must accept"),
});