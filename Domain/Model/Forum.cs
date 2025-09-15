using System;
using System.Collections.Generic;
using ISerializable = BookingApp.Serializer.ISerializable;

namespace BookingApp.Domain.Model
{
    public class Forum : ISerializable
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int CreatorId { get; set; }

        public enum ForumStatus
        {
            Open,
            Closed
        }

        public List<ForumComment> Comments { get; set; }
        public ForumStatus Status { get; set; }
        public bool IsUseful { get; set; }

        public Forum()
        {
            Comments = new List<ForumComment>();
        }


        public Forum(int id, string name, string location, int creatorId, List<ForumComment> comments,
            ForumStatus status, bool isUseful)
        {
            Id = id;
            Name = name;
            Location = location;
            CreatorId = creatorId;
            Comments = comments;
            Status = status;
            IsUseful = isUseful;
        }


        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Name,
                Location,
                CreatorId.ToString(),
                Status.ToString(),
                IsUseful.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Name = values[1];
            Location = values[2];
            CreatorId = int.Parse(values[3]);
            Status = Enum.Parse<ForumStatus>(values[4]);
            IsUseful = bool.Parse(values[5]);
        }
    }
}