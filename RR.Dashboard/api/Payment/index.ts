import { useWretch } from "~/composables/use-wretch";

export const getPayments = async () =>
  useWretch().url("/Payment/get-payments").get().json();

export const getPayment = async (id: string | number) =>
  useWretch().url(`/Payment/get-payment/${id}`).get().json();
