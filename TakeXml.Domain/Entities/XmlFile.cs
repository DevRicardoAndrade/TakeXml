using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TakeXml.Domain.Enums;

namespace TakeXml.Domain.Entities
{
    public class XmlFile
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public Guid BatchId { get; set; }
        [Required]
        [MaxLength(500, ErrorMessage = "O nome não pode exceder 500 caracteres.")]
        public string Name { get; set; }
        [Required]
        [MaxLength(500, ErrorMessage = "O nome antigo não pode exceder 500 caracteres.")]
        public string OldName { get; set; }
        [Required]
        [MaxLength(1000, ErrorMessage = "O caminho não pode exceder 1000 caracteres.")]
        public string Path { get; set; }
        [Required]
        public long Length { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; } = null;
        [Required]
        public Status Status { get; set; } = Status.PENDING;
        public string? ErrorMessage { get; set; } = null;
        public XmlFile(int id, Guid batchId, string name, string oldName, string path, long length)
        {
            Id = id;
            BatchId = batchId;
            Name = name;
            OldName = oldName;
            Path = path;
            Length = length;
        }
    }
}
