using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;

namespace BookingApp.Services;

public class ForumCommentService
{
    private readonly IForumCommentRepository _forumCommentRepo;
    private readonly ForumService _forumService =  new ForumService();
    private readonly ReservationService  _reservationService = new ReservationService();
    private readonly AccommodationService _accommodationService = new AccommodationService();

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

    //za vlasnika je potrebno dodatno proveriti da li ima smestaj na toj lokaciji
    public ForumComment AddComment(int forumId, int userId, ForumComment.UserStatus userType, string text)
    {
        var forum = _forumService.GetForumById(forumId);
        if (forum == null || forum.Status == Forum.ForumStatus.Closed)
            return null;
        var parts = forum.Location.Split(',', StringSplitOptions.TrimEntries);

        var forumCity = parts[0];
        var forumCountry = parts[1];

        var newComment = new ForumComment
        {
            Id = _forumCommentRepo.GetNextId(),
            ForumId = forumId,
            Text = text,
            CreationTime = DateTime.Now,
            UserType = userType,
            UserId = userId,
            IsHighlighted = false,
            IsReported = false,
            ReportCount = 0
        };
        
        // ako je guest bio na lokaciji, oznaci komentar
        if (userType == ForumComment.UserStatus.Guest && HasGuestVisitedLocation(userId, forumCity, forumCountry))
            newComment.IsHighlighted = true;
        
        _forumCommentRepo.Save(newComment);
        forum.Comments.Add(newComment);
        _forumService.Update(forum);
        
        UpdateForumUsefulness(forum);
        
        
        return newComment;

    }
    
    public bool HasGuestVisitedLocation(int guestId, string forumCity, string forumCountry)
    {
        var guestReservations = _reservationService.GetByGuestId(guestId);

        return guestReservations.Any(r =>
        {
            var accommodation = _accommodationService.GetById(r.AccommodationId);
            return accommodation.City == forumCity && accommodation.Country == forumCountry && r.CheckOutDate<=DateTime.Now;
        });
    }
    
    private void UpdateForumUsefulness(Forum forum)
    {
        int guestHighlighted = forum.Comments.Count(c => c.UserType == ForumComment.UserStatus.Guest && c.IsHighlighted);
        int ownerComments = forum.Comments.Count(c => c.UserType == ForumComment.UserStatus.Owner); 
        //samo vlasnici koji imaju smestaj na lokaciji foruma mogu komentarisati, pa je dovoljno samo izbrojati owner komentare
        if (guestHighlighted >= 20 && ownerComments >= 10)
        {
            forum.IsUseful = true;
            _forumService.Update(forum);
        }
    }
}