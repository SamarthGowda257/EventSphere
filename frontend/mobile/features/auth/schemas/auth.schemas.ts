import { z } from 'zod';

const passwordSchema = z
  .string()
  .min(8, 'Password must be at least 8 characters')
  .regex(/[A-Z]/, 'Must contain an uppercase letter')
  .regex(/[0-9]/, 'Must contain a number');

export const loginSchema = z.object({
  email:    z.string().min(1, 'Email is required').email('Enter a valid email address'),
  password: z.string().min(1, 'Password is required'),
});

export const registerSchema = z
  .object({
    firstName:       z.string().min(2, 'First name is too short'),
    lastName:        z.string().min(2, 'Last name is too short'),
    email:           z.string().email('Enter a valid email address'),
    password:        passwordSchema,
    confirmPassword: z.string().min(1, 'Please confirm your password'),
  })
  .refine((data) => data.password === data.confirmPassword, {
    message: 'Passwords do not match',
    path:    ['confirmPassword'],
  });

export const forgotPasswordSchema = z.object({
  email: z.string().email('Enter a valid email address'),
});

export type LoginFormValues        = z.infer<typeof loginSchema>;
export type RegisterFormValues     = z.infer<typeof registerSchema>;
export type ForgotPasswordValues   = z.infer<typeof forgotPasswordSchema>;
