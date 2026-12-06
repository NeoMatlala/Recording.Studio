import { useWretch } from "~/composables/use-wretch";

export const getAllUsers = async () =>
  useWretch().url("/Users/get-all-users").get().json();
