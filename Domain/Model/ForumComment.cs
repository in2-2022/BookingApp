using System;
using System.Collections.Generic;
using System.Linq;
using ISerializable = BookingApp.Serializer.ISerializable;

namespace BookingApp.Domain.Model;

public class ForumComment: ISerializable
{

    public int Id { get; set; }
    public int ForumId { get; set; }
    public string Text { get; set; }
    public DateTime CreationTime { get; set; }
  /*  public enum UserStatus
    {
        Guest,
        Owner
    }
    public UserStatus UserType { get; set; } */
    public int UserId { get; set; }
    public string UserType { get; set; }
    public bool IsHighlighted { get; set; }
    public bool IsReported { get; set; }
    public int ReportCount { get; set; }

    public List<int> ReportedByUserIds { get; set; } = new List<int>();
    
    public ForumComment(){}
    
    
    public ForumComment(int id, int forumId, string text, DateTime creationTime, string userType, int userId, bool isHighlighted, bool isReported, int reportCount, List<int> reportedByUserIds)
    {
        Id = id;
        ForumId = forumId;
        Text = text;
        CreationTime = creationTime;
        UserType = userType;
        UserId = userId;
        IsHighlighted = isHighlighted;
        IsReported = isReported;
        ReportCount = reportCount;
        ReportedByUserIds = reportedByUserIds;
    }

    public string[] ToCSV()
    {
        return new string[]
        {
            Id.ToString(),
            ForumId.ToString(),
            Text,
            CreationTime.ToString("yyyy-MM-dd"),
            UserType,
            UserId.ToString(),
            IsHighlighted.ToString(),
            IsReported.ToString(),
            ReportCount.ToString(),
            string.Join(",", ReportedByUserIds)
        };
    }

    public void FromCSV(string[] values)
    {
        if (values.Length != 10)
        {
            throw new ArgumentException("Invalid number of values for ForumComment.");
        }
        
        Id = int.Parse(values[0]);
        ForumId = int.Parse(values[1]);
        Text = values[2];
        CreationTime = DateTime.Parse(values[3]);
        UserType = values[4];
        UserId = int.Parse(values[5]);
        IsHighlighted = bool.Parse(values[6]);
        IsReported = bool.Parse(values[7]);
        ReportCount = int.Parse(values[8]);
        ReportedByUserIds = values.Length > 9 && !string.IsNullOrEmpty(values[9])
            ? values[9].Split(',').Select(int.Parse).ToList()
            : new List<int>();
    }
}