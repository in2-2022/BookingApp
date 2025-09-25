namespace BookingApp.Services.Dtos;

public class ForumCommentDto
{
    public int Id { get; set; }
    public string Text { get; set; }
    public string UserType { get; set; }
    public string CreationTime { get; set; }
    public string UserName { get; set; }
    public bool IsHighlighted { get; set; }
    public string UserIcon { get; set; }
    public bool IsReported { get; set; }
    public int ReportCount { get; set; }
}