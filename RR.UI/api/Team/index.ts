import { useWretch } from "~/composables/use-wretch";

export const getTeamMembers = async () =>
  useWretch().url("/Team/get-team-members").get().json();
