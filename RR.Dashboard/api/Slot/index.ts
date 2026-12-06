import { useWretch } from "~/composables/use-wretch";

export const getSlots = async () =>
  useWretch().url("/Slot/get-slots").get().json();

export const getSlot = async (id: string | number) =>
  useWretch().url(`/Slot/get-slot/${id}`).get().json();

export const createSlot = async (slot: object) =>
  useWretch().url("/Slot/create-slot").post(slot).json();

export const updateSlot = async (id: string | number, slot: object) =>
  useWretch().url(`/Slot/update-slot/${id}`).post(slot).json();

export const deleteSlot = async (id: string | number) =>
  useWretch().url(`/Slot/delete-slot/${id}`).delete().json();
