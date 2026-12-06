using RR.API.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace RR.API.DTOs
{
    public class Blogs
    {
        public int BlogId { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public DateTime DatePublished { get; set; }
        public string Body { get; set; }

        [Column(TypeName = "image")]
        public byte[]? Image { get; set; }
        public List<string> Tags { get; set; } = [];
    }
}
