using Domain.Common.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Deals
{
    public class Deal : Entity
    {
        public Guid CustomerId { get; private set; }
        public string Title { get; private set; }
        public decimal Amount { get; private set; }
        public DealStage Stage { get; private set; }
        public Guid? AssignedUserId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        private readonly List<Note> _notes = new List<Note>();
        public IReadOnlyCollection<Note> Notes => _notes;

        private Deal(
            Guid id, 
            Guid customerId, 
            string title, 
            decimal amount) : base(id)
        {
            CustomerId = customerId;
            Title = title;
            Amount = amount;
            Stage = DealStage.New;
            CreatedAt = DateTime.UtcNow;
        }

        public static Deal Create(Guid customerId, string title, decimal amount)
        {
            if (customerId == Guid.Empty)
                throw new ArgumentException("CustomerId is required");

            if (string.IsNullOrEmpty(title))
                throw new ArgumentException("Title is required");

            if (amount < 0)
                throw new ArgumentException("Amount cannot be negative");

            return new Deal(Guid.NewGuid(), customerId, title, amount);
        }

        public void AssignUser(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("Invalid user");

            AssignedUserId = userId;
        }

        public void ChangeStage(DealStage newStage)
        {
            if (!IsValidTransition(Stage, newStage))
                throw new InvalidOperationException("Invalid stage transition");

            Stage = newStage;
        }

        public void AddNote(string text, Guid userId)
        {
            if (Stage == DealStage.Won || Stage == DealStage.Lost)
                throw new InvalidOperationException("Cannot add note to closed deal");

            var note = new Note(Guid.NewGuid(), text, userId);

            _notes.Add(note);
        }

        private bool IsValidTransition(DealStage current, DealStage next)
        {
            return current switch
            {
                DealStage.New => next == DealStage.InProgress,
                DealStage.InProgress => next == DealStage.Won || next == DealStage.Lost,
                _ => false,
            };
        }
    }
}
