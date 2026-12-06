import { useWretch } from "~/composables/use-wretch";

export const getBlogPosts = async () =>
  useWretch().url("/Blog/get-blog-posts").get().json();

export const getBlogPost = async (id: string | number) =>
  useWretch().url(`/Blog/get-blog-post/${id}`).get().json();

export const createBlogPost = async (formData: FormData) =>
  useWretch().url("/Blog/create-blog-post").post(formData).json();

export const updateBlogPost = async (id: string | number, formData: FormData) =>
  useWretch().url(`/Blog/update-blog-post/${id}`).put(formData).json();

export const deleteBlogPost = async (id: string | number) =>
  useWretch().url(`/Blog/delete-blog-post/${id}`).delete().json();
