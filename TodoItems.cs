namespace MyMirrorApp
{
    public class TodoItems
    {
        public string? Item { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool? Isdone { get; set; } = false;
        public DateTime? AllocatedDateTime { get; set; } = default(DateTime?);


    }
}
