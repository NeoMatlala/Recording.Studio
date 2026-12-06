using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RR.API.Data;
using RR.API.DTOs;
using RR.API.Models;

namespace RR.API.Providers
{
    public class BlogProvider
    {
        private readonly ApplicationDbContext _db;

        public BlogProvider(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Blogs>> GetBlogPostsAsync()
        {
            return await _db.Blogs
                .AsNoTracking()
                .Select(p => new Blogs
                {
                    BlogId = p.BlogId,
                    Title = p.Title,
                    SubTitle = p.SubTitle,
                    DatePublished = p.DatePublished,
                    Body = p.Body,
                    Image = p.Image,
                    Tags = p.BlogTags.Select(bt => bt.Tag.TagName).ToList()
                })
                .ToListAsync();
        }

        public async Task<Blogs?> GetBlogPostAsync(int id)
        {
            return await _db.Blogs
                .AsNoTracking()
                .Where(post => post.BlogId == id)
                .Select(post => new Blogs
                {
                    BlogId = post.BlogId,
                    Title = post.Title,
                    SubTitle = post.SubTitle,
                    DatePublished = post.DatePublished,
                    Body = post.Body,
                    Image = post.Image,
                    Tags = post.BlogTags.Select(blogTag => blogTag.Tag.TagName).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Blog> CreatePostAsync(CreateBlogPostDto model, IFormFile? image)
        {
            var post = new Blog
            {
                Title = model.Title,
                SubTitle = model.SubTitle,
                DatePublished = model.DatePublished,
                Body = model.Body,
                Image = await ReadImageAsync(image)
            };

            _db.Blogs.Add(post);
            await _db.SaveChangesAsync();

            foreach (var tagId in model.TagIds)
            {
                _db.BlogTags.Add(new BlogTag
                {
                    BlogId = post.BlogId,
                    TagId = tagId
                });
            }

            await _db.SaveChangesAsync();
            return post;
        }

        public async Task<Blog?> UpdateBlogPostAsync(int id, CreateBlogPostDto model, IFormFile? image)
        {
            var post = await _db.Blogs
                .Include(blog => blog.BlogTags)
                .FirstOrDefaultAsync(blog => blog.BlogId == id);

            if (post == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(model.Title))
            {
                post.Title = model.Title;
            }

            if (!string.IsNullOrWhiteSpace(model.SubTitle))
            {
                post.SubTitle = model.SubTitle;
            }

            if (!string.IsNullOrWhiteSpace(model.Body))
            {
                post.Body = model.Body;
            }

            if (image != null)
            {
                post.Image = await ReadImageAsync(image);
            }

            _db.Blogs.Update(post);
            await _db.SaveChangesAsync();

            if (model.TagIds != null && model.TagIds.Length > 0)
            {
                foreach (var blogTag in post.BlogTags.ToList())
                {
                    _db.BlogTags.Remove(blogTag);
                }

                foreach (var tagId in model.TagIds)
                {
                    _db.BlogTags.Add(new BlogTag
                    {
                        BlogId = post.BlogId,
                        TagId = tagId
                    });
                }

                await _db.SaveChangesAsync();
            }

            return post;
        }

        public async Task<Blog?> DeletePostAsync(int id)
        {
            var post = await _db.Blogs.FindAsync(id);

            if (post == null)
            {
                return null;
            }

            _db.Blogs.Remove(post);
            await _db.SaveChangesAsync();
            return post;
        }

        private static async Task<byte[]?> ReadImageAsync(IFormFile? image)
        {
            if (image == null)
            {
                return null;
            }

            using var stream = new MemoryStream();
            await image.CopyToAsync(stream);
            return stream.ToArray();
        }
    }
}
