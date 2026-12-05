import { useWretch } from "~/composables/use-wretch";

export const register = async (user: object) =>
  useWretch().url("/Auth/register").post(user).json();

export const login = async (user: object) =>
  useWretch().url("/Auth/login").post(user).json();