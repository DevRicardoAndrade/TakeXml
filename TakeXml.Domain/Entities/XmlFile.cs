using System;
using System.Collections.Generic;
using System.Text;
using TakeXml.Domain.Enums;

namespace TakeXml.Domain.Entities
{
    public class XmlFile
    {
        public int Id { get; set; }
        public Guid BatchId { get; set; }
        public string Name { get; set; }
        public string OldName { get; set; }
        public string Path { get; set; }
        public long Length { get; set; }    
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; } = null;
        public Status Status { get; set; } = Status.PENDING;

        public XmlFile(Guid batchId, string name, string oldName, string path, long length)
        {
            BatchId = batchId;
            Name = name;
            OldName = oldName;
            Path = path;
            Length = length;
        }
    }
}
