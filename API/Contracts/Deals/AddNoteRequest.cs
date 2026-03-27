namespace API.Contracts.Deals
{
    public class AddNoteRequest
    {
        public string Text { get; set; }
        public Guid UserId { get; set; }
    }
}
