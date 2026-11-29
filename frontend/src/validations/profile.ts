// Ref: workflow.md §13 Component & API Documentation Template | Feature: Profile Validation
import { z } from "zod";

const interestSchema = z
  .string()
  .trim()
  .min(1, "Interest must not be empty")
  .max(50, "Interest must not exceed 50 characters");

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
  interests: z.array(interestSchema).max(10, "Choose at most 10 interests").optional(),
});

export type UpdateProfileValues = z.infer<typeof updateProfileSchema>;

export const onboardingSchema = updateProfileSchema.extend({
  major: z
    .string()
    .trim()
    .min(1, "Major is required")
    .max(100, "Major must not exceed 100 characters"),
  bio: z
    .string()
    .trim()
    .min(1, "Bio is required")
    .max(1000, "Bio must not exceed 1000 characters"),
  interests: z
    .array(interestSchema)
    .min(1, "Choose at least one interest")
    .max(10, "Choose at most 10 interests"),
});

export type OnboardingValues = z.infer<typeof onboardingSchema>;
