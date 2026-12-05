import { useWretch } from "~/composables/use-wretch";
import type { Blogs } from "./types";

export const getBlogPosts = async (): Promise<Blogs[]> =>
  useWretch().url("/Blog/get-blog-posts").get().json<Blogs[]>();

export const getBlogPost = async (id: string | number): Promise<Blogs> =>
  useWretch().url(`/Blog/get-blog-post/${id}`).get().json<Blogs>();
