import { useWretch } from "~/composables/use-wretch";

export const getSlots = async () =>
  useWretch().url("/Slot/get-slots").get().json();

export const getSlot = async (id: string | number) =>
  useWretch().url(`/Slot/get-slot/${id}`).get().json();