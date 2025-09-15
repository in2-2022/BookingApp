using System.Collections.Generic;
using BookingApp.Domain.Model;

namespace BookingApp.Domain.RepositoryInterfaces;

public interface IForumCommentRepository
{
    List<ForumComment> GetAll();
    void Save(ForumComment forumComment);
    void Update(ForumComment forumComment);
    ForumComment GetById(int id);
    int GetNextId();
    List<ForumComment> GetByForumId(int forumId);
    
}