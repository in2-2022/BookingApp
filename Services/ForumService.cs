using System;
using System.Collections.Generic;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using System.Linq;


namespace BookingApp.Services;

public class ForumService
{
    private readonly IForumRepository _forumRepo;
    private readonly IForumCommentRepository _forumCommentRepo;
    //private readonly ForumCommentService _forumCommentService;
    private readonly OwnerNotificationService _ownerNotificationService = new OwnerNotificationService();
    private readonly AccommodationService _accommodationService = new AccommodationService();

    public ForumService()
    {
        _forumRepo = Injector.CreateInstance<IForumRepository>();
        _forumCommentRepo = Injector.CreateInstance<IForumCommentRepository>();
    }
    
    public Forum OpenForum(string name, string location, int guestId, string firstCommentText)
    {
        var forum = new Forum
        {
            Id = _forumRepo.GetNextId(),
            Name = name,
            Location = location,
            CreatorId = guestId,
            Status = Forum.ForumStatus.Open,
            IsUseful = false
        };
        
        var parts = location.Split(',', StringSplitOptions.TrimEntries);
        var forumCity = parts[0];
        var forumCountry = parts[1];

        // prvi komentar
        var comment = new ForumComment
        {
            Id = _forumCommentRepo.GetNextId(),
            ForumId = forum.Id,
            Text = firstCommentText,
            UserType = "Guest",
            UserId = guestId,
            IsHighlighted = false,
            IsReported = false,
            CreationTime = DateTime.Now,
            ReportCount = 0
        };
        
        var commentService = new ForumCommentService();
        if (commentService.HasGuestVisitedLocation(guestId, forumCity, forumCountry))
        {
            comment.IsHighlighted = true;
        }

        forum.Comments.Add(comment);
        _forumRepo.Save(forum);
        var _forumCommentService = new ForumCommentService();
        _forumCommentService.Save(comment);

        // obavesti vlasnike sa smestajem na toj lokaciji
        var owners = _accommodationService.GetOwnersByLocation(forumCity,forumCountry);
        foreach (var owner in owners)
        {
            _ownerNotificationService.CreateNotification(owner, 
                $"New forum opened for Location:{location}, Forum name:{forum.Name}");
        }

        return forum;
    }
    
    
    public void CloseForum(int forumId, int userId)
    {
        var forum = _forumRepo.GetById(forumId);
        if (forum.CreatorId == userId && forum.Status == Forum.ForumStatus.Open)
        {
            forum.Status = Forum.ForumStatus.Closed;
            _forumRepo.Update(forum);
        }
    }
    
    public void UpdateForumUsefulness(Forum forum)
    {
        int guestHighlighted = forum.Comments.Count(c => c.UserType == "Guest" && c.IsHighlighted);
        int ownerComments = forum.Comments.Count(c => c.UserType == "Owner"); 
        //samo vlasnici koji imaju smestaj na lokaciji foruma mogu komentarisati, pa je dovoljno samo izbrojati owner komentare
        if (guestHighlighted >= 20 && ownerComments >= 10)
        {
            forum.IsUseful = true;
            _forumRepo.Update(forum);
        }
    }

    public List<Forum> GetAllForums()
    {
        return _forumRepo.GetAll();
    }

    public void Update(Forum forum)
    {
        _forumRepo.Update(forum);
    }

    public Forum GetForumById(int forumId)
    {
        return _forumRepo.GetById(forumId);
    }
}