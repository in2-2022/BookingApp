using System.Collections.Generic;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;

namespace BookingApp.Services;

public class ForumCommentService
{
    private readonly IForumCommentRepository _forumCommentRepo;

    public ForumCommentService()
    {
        _forumCommentRepo = Injector.CreateInstance<IForumCommentRepository>();
    }

    public void Save(ForumComment comment)
    {
         _forumCommentRepo.Save(comment);
    }

    public List<ForumComment> GetByForumId(int forumId)
    {
        return _forumCommentRepo.GetByForumId(forumId);
    }
}