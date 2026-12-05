import { useWretch } from "~/composables/use-wretch";

export const createPayment = async (payment: object) =>
  useWretch().url("/Payment/create-payment").post(payment).json();