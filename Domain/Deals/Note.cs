using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Deals
{
    public class Note
    {
        public Guid Id { get; }
        public string Text { get; }
        public DateTime CreatedAt { get; }
        public Guid CreatedByUserId { get; }

        public Note (Guid id, string text, Guid createdByUserId)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Note text is required");

            if (createdByUserId == Guid.Empty)
                throw new ArgumentException("Invalid user");

            Id = id;
            Text = text;
            CreatedAt = DateTime.UtcNow;
            CreatedByUserId = createdByUserId;
        }
    }
}
