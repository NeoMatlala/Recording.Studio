import { useWretch } from "~/composables/use-wretch";

export const createCheckoutSession = async (session: object) =>
  useWretch().url("/Checkout/create-checkout-session").post(session).json();