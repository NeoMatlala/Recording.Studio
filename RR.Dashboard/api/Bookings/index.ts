import { useWretch } from "~/composables/use-wretch";

export const getAllBookings = async () =>
  useWretch().url("/Bookings/get-all-bookings").get().json();

export const getBooking = async (id: string | number) =>
  useWretch().url(`/Bookings/get-booking/${id}`).get().json();
