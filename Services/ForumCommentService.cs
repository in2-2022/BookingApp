using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Model;

namespace BookingApp.Services;

public class ForumCommentService
{
    private readonly IForumCommentRepository _forumCommentRepo;
    private readonly IForumRepository _forumRepo;
    private readonly ForumService _forumService =  new ForumService();
    private readonly ReservationService  _reservationService = new ReservationService();
    private readonly AccommodationService _accommodationService = new AccommodationService();
    private readonly UserService _userService = new UserService();

    public ForumCommentService()
    {
        _forumCommentRepo = Injector.CreateInstance<IForumCommentRepository>();
        _forumRepo = Injector.CreateInstance<IForumRepository>();
    }

    public void Save(ForumComment comment)
    {
         _forumCommentRepo.Save(comment);
    }
    
    public int GetNextId()
    {
        return _forumCommentRepo.GetNextId();
    }

    public List<ForumComment> GetByForumId(int forumId)
    {
        return _forumCommentRepo.GetByForumId(forumId);
    }

    //za vlasnika je potrebno dodatno proveriti da li ima smestaj na toj lokaciji ili nekako drugacije implementirati
    public ForumComment AddComment(int forumId, int userId, string text)
    {
        var forum = _forumRepo.GetById(forumId);
        var parts = forum.Location.Split(',', StringSplitOptions.TrimEntries);
        var forumCity = parts[0];
        var forumCountry = parts[1];
        var user = _userService.GetUserById(userId);

        var newComment = new ForumComment
        {
            Id = _forumCommentRepo.GetNextId(),
            ForumId = forumId,
            Text = text,
            CreationTime = DateTime.Now,
            UserType = user.Role.ToString(),
            UserId = userId,
            IsHighlighted = false,
            IsReported = false,
            ReportCount = 0
        };
        
        // ako je guest bio na lokaciji, oznaci komentar
        if (user.Role == User.UserRole.Guest && HasGuestVisitedLocation(userId, forumCity, forumCountry))
            newComment.IsHighlighted = true;
        
        _forumCommentRepo.Save(newComment);
        forum.Comments.Add(newComment);
        _forumService.Update(forum);
        
        _forumService.UpdateForumUsefulness(forum);
        
        
        return newComment;

    }
    
    public bool HasGuestVisitedLocation(int guestId, string forumCity, string forumCountry)
    {
        var guestReservations = _reservationService.GetByGuestId(guestId);
        foreach (var res in guestReservations )
        {
            var accommodation = _accommodationService.GetById(res.AccommodationId);
            if (accommodation.City == forumCity && accommodation.Country == forumCountry &&
                res.CheckOutDate <= DateTime.Now)
            {
                return true;
            }
        }
        return false;

      /*  return guestReservations.Any(r =>
        {
            var accommodation = _accommodationService.GetById(r.AccommodationId);
            return accommodation.City == forumCity && accommodation.Country == forumCountry && r.CheckOutDate<=DateTime.Now;
        }); */
    }
    
    public void UpdateForumUsefulness(Forum forum)
    {
        int guestHighlighted = forum.Comments.Count(c => c.UserType == "Guest" && c.IsHighlighted);
        int ownerComments = forum.Comments.Count(c => c.UserType == "Owner"); 
        //samo vlasnici koji imaju smestaj na lokaciji foruma mogu komentarisati, pa je dovoljno samo izbrojati owner komentare
        if (guestHighlighted >= 20 && ownerComments >= 10)
        {
            forum.IsUseful = true;
            _forumService.Update(forum);
        }
    }
    
    //-----Owner forum-----
    
    public ForumComment AddOwnerComment(int forumId, int ownerId, string text)
    {
        var forum = _forumService.GetForumById(forumId);
        if (forum == null || forum.Status == Forum.ForumStatus.Closed)
            return null;

        if (!OwnerHasAccommodationOnLocation(ownerId, forum.Location))
            return null; // vlasnik ne može da doda komentar ako nema smeštaj na lokaciji

        //var user = _userService.GetUserById(ownerId);

        var newComment = new ForumComment
        {
            Id = _forumCommentRepo.GetNextId(),
            ForumId = forumId,
            Text = text,
            CreationTime = DateTime.Now,
            UserType = "Owner", // vlasnik
            UserId = ownerId,
            IsHighlighted = true, // ističemo komentare vlasnika
            IsReported = false,
            ReportCount = 0
        };

        _forumCommentRepo.Save(newComment);
        forum.Comments.Add(newComment);
        _forumService.Update(forum);

        // Provera da li forum postaje "veoma koristan"
        UpdateForumUsefulness(forum);

        return newComment;
    }

    // Metoda za proveru da li vlasnik ima smeštaj na lokaciji
    public bool OwnerHasAccommodationOnLocation(int ownerId, string cityCountry)
    {
        if (string.IsNullOrWhiteSpace(cityCountry))
            return false;

        var parts = cityCountry.Split(',', StringSplitOptions.TrimEntries);
        if (parts.Length < 2)
            return false;

        var city = parts[0];
        var country = parts[1];

        return _accommodationService.GetAll()
            .Any(a =>
                a.OwnerId == ownerId &&
                a.City.Equals(city, StringComparison.InvariantCultureIgnoreCase) &&
                a.Country.Equals(country, StringComparison.InvariantCultureIgnoreCase)
            );
    }

    
    public void ReportComment(int commentId, int userId)
    {
        var comment = _forumCommentRepo.GetAll().FirstOrDefault(c => c.Id == commentId);
        if (comment == null) return;

        // ✅ Proveri da li je korisnik već prijavio
        if (!comment.ReportedByUserIds.Contains(userId))
        {
            comment.ReportedByUserIds.Add(userId);
            comment.ReportCount++;
            comment.IsReported = true;
            _forumCommentRepo.Update(comment);
        }
    }



    public ForumComment GetById(int id)
    {
        return _forumCommentRepo.GetById(id);
    }

    public void Update(ForumComment forumComment)
    {
        _forumCommentRepo.Update(forumComment);
    }
}