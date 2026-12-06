import { useWretch } from "~/composables/use-wretch";

export const getTags = async () =>
  useWretch().url("/Tag/get-tags").get().json();

export const getTag = async (id: string | number) =>
  useWretch().url(`/Tag/get-tag/${id}`).get().json();

export const createTag = async (tag: object) =>
  useWretch().url("/Tag/create-tag").post(tag).json();

export const updateTag = async (id: string | number, tag: object) =>
  useWretch().url(`/Tag/update-tag/${id}`).put(tag).json();

export const deleteTag = async (id: string | number) =>
  useWretch().url(`/Tag/delete-tag/${id}`).delete().json();
