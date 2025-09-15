using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Model;
using BookingApp.Domain.RepositoryInterfaces;
using BookingApp.Serializer;
using System;

namespace BookingApp.Repository;

public class ForumRepository : IForumRepository
{
    private readonly Serializer<Forum> _serializer;
    private const string FilePath = "../../../Resources/Data/forums.csv";
    private List<Forum> _forums;
    private readonly IForumCommentRepository _forumCommentRepo;
    
    public ForumRepository()
    {
        _serializer = new Serializer<Forum>();
        _forums = _serializer.FromCSV(FilePath);
        _forumCommentRepo = new ForumCommentRepository();
        foreach (var forum in _forums) //povezi odgovarajuce komentare za forum
        {
            forum.Comments = _forumCommentRepo.GetByForumId(forum.Id);
        }
    }
    public List<Forum> GetAll()
    {
        return _forums;
    }

    public int GetNextId()
    {
        if (_forums.Count == 0)
        {
            return 1;
        }
        
        return _forums.Max(r => r.Id) + 1;
    }

    public void Save(Forum forum)
    {
        _forums.Add(forum);
        _serializer.ToCSV(FilePath, _forums);
    }

    public void Update(Forum forum)
    {
        _forums = _serializer.FromCSV(FilePath);
        var index = _forums.FindIndex(f => f.Id == forum.Id);
        if (index >= 0)
            _forums[index] = forum;
        _serializer.ToCSV(FilePath, _forums);
    }

    public Forum GetById(int id)
    {
        return _forums.FirstOrDefault(f => f.Id == id);
    }
}