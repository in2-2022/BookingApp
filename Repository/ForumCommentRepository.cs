using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;

namespace BookingApp.Repository;

public class ForumCommentRepository : IForumCommentRepository
{
    private readonly Serializer<ForumComment> _serializer;
    private const string FilePath = "../../../Resources/Data/forumComments.csv";
    private List<ForumComment> _forumComments;
    
    public ForumCommentRepository()
    {
        _serializer = new Serializer<ForumComment>();
        _forumComments = _serializer.FromCSV(FilePath);
    }
    
    public List<ForumComment> GetAll()
    {
        return _forumComments;
    }

    public void Save(ForumComment forumComment)
    {
        _forumComments.Add(forumComment);
        _serializer.ToCSV(FilePath, _forumComments);
    }

    public void Update(ForumComment forumComment)
    {
        _forumComments = _serializer.FromCSV(FilePath);
        var existing = _forumComments.FirstOrDefault(f => f.Id == forumComment.Id);
        if (existing != null)
        {
            var index = _forumComments.IndexOf(existing);
            _forumComments[index] = forumComment;
        }
        else
        {
            _forumComments.Add(forumComment); // fallback
        }
        _serializer.ToCSV(FilePath, _forumComments);
    }

    public ForumComment GetById(int id)
    {
        return _forumComments.FirstOrDefault(f => f.Id == id);
    }

    public int GetNextId()
    {
        if (_forumComments.Count == 0)
        {
            return 1;
        }
        
        return _forumComments.Max(r => r.Id) + 1;
    }

    public List<ForumComment> GetByForumId(int forumId)
    {
        return _forumComments.Where(r => r.ForumId == forumId).ToList();
    }
}