using System;
using System.Collections.Generic;
using System.Linq;
using SportsClubManager.Data;
using SportsClubManager.Models;

namespace SportsClubManager.Services;

public enum EventSort
{
    DataCrescator,
    DataDescrescator,
    PretCrescator,
    PretDescrescator,
    Nume
}

public class EventService
{
    /// <summary>
    /// Returneaza evenimentele filtrate dupa text si sortate.
    /// Daca <paramref name="onlyUpcoming"/> este true (cazul abonatului) se intorc
    /// doar evenimentele viitoare.
    /// </summary>
    public List<SportEvent> Query(string? search, EventSort sort, bool onlyUpcoming)
    {
        using var db = new AppDbContext();
        IEnumerable<SportEvent> q = db.Events.ToList();

        if (onlyUpcoming)
            q = q.Where(e => e.IsUpcoming);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            q = q.Where(e =>
                e.Name.ToLowerInvariant().Contains(s) ||
                e.Sport.ToLowerInvariant().Contains(s) ||
                e.Location.ToLowerInvariant().Contains(s));
        }

        q = sort switch
        {
            EventSort.DataCrescator => q.OrderBy(e => e.Date),
            EventSort.DataDescrescator => q.OrderByDescending(e => e.Date),
            EventSort.PretCrescator => q.OrderBy(e => e.TicketPrice),
            EventSort.PretDescrescator => q.OrderByDescending(e => e.TicketPrice),
            EventSort.Nume => q.OrderBy(e => e.Name),
            _ => q
        };

        return q.ToList();
    }

    public SportEvent Add(SportEvent e)
    {
        using var db = new AppDbContext();
        db.Events.Add(e);
        db.SaveChanges();
        return e;
    }

    public void Update(SportEvent e)
    {
        using var db = new AppDbContext();
        db.Events.Update(e);
        db.SaveChanges();
    }

    public void Delete(int eventId)
    {
        using var db = new AppDbContext();
        var e = db.Events.Find(eventId);
        if (e is not null)
        {
            db.Events.Remove(e);
            db.SaveChanges();
        }
    }
}
