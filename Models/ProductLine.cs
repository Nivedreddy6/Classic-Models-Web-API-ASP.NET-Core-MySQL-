using System.ComponentModel.DataAnnotations;

namespace ClassicModelsAPI.Models
{
    public class ProductLine
    {
        [Key]
        public string? ProductLineName { get; set; }
        public string? TextDescription { get; set; }
        public string? HtmlDescription { get; set; }
        public byte[]? Image { get; set; }
    }
}