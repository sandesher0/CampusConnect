// Ref: workflow.md §13 Component & API Documentation Template | Feature: Profile Validation
import { z } from "zod";

export const updateProfileSchema = z.object({
  firstName: z
    .string()
    .min(1, "First name is required")
    .min(2, "First name must be at least 2 characters")
    .max(50, "First name must not exceed 50 characters"),
  lastName: z
    .string()
    .min(1, "Last name is required")
    .min(2, "Last name must be at least 2 characters")
    .max(50, "Last name must not exceed 50 characters"),
  major: z
    .string()
    .max(100, "Major must not exceed 100 characters")
    .optional()
    .or(z.literal("")),
  bio: z
    .string()
    .max(1000, "Bio must not exceed 1000 characters")
    .optional()
    .or(z.literal("")),
});

export type UpdateProfileValues = z.infer<typeof updateProfileSchema>;
