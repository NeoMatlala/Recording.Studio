import { useWretch } from "~/composables/use-wretch";

export const createBooking = async (booking: object) =>
  useWretch().url("/Bookings/create-booking").post(booking).json();

export const getBookingsForUser = async (userId: string | null) =>
  useWretch().url(`/Bookings/get-bookings-for-Id/${userId}`).get().json();

export const getBooking = async (id: string | number) =>
  useWretch().url(`/Bookings/get-booking/${id}`).get().json();

export const updateBooking = async (id: string | number, booking: object) =>
  useWretch().url(`/Bookings/update-booking/${id}`).post(booking).json();

export const deleteBooking = async (id: string | number) =>
  useWretch().url(`/Bookings/delete-booking/${id}`).delete().json();