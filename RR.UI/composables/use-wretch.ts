import wretch from "wretch";

const API_BASE_URL = "https://localhost:7179/api";

export const useWretch = () =>
  wretch(API_BASE_URL).accept("application/json").content("application/json");
