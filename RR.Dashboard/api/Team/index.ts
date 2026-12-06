import { useWretch } from "~/composables/use-wretch";

export const getTeamMembers = async () =>
  useWretch().url("/Team/get-team-members").get().json();

export const getTeamMember = async (id: string | number) =>
  useWretch().url(`/Team/get-team-member/${id}`).get().json();

export const createTeamMember = async (formData: FormData) =>
  useWretch().url("/Team/create-team-member").post(formData).json();

export const updateTeamMember = async (id: string | number, formData: FormData) =>
  useWretch().url(`/Team/update-team-member/${id}`).put(formData).json();

export const deleteTeamMember = async (id: string | number) =>
  useWretch().url(`/Team/delete-team-member/${id}`).delete().json();
