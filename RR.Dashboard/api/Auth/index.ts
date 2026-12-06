import { useWretch } from "~/composables/use-wretch";

export const login = async (user: object) =>
  useWretch().url("/Auth/login").post(user).json();
