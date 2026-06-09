using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using SportsClubManager.Data;
using SportsClubManager.Models;

namespace SportsClubManager.Services;

/// <summary>
/// Import / export al datelor. Pe langa fisierul SQLite (care ESTE baza de date),
/// permite export/import in CSV si JSON pentru evenimente.
/// </summary>
public class ImportExportService
{
    // ---------- EXPORT ----------

    public void ExportEventsCsv(string path)
    {
        using var db = new AppDbContext();
        var sb = new StringBuilder();
        sb.AppendLine("Id;Name;Sport;Location;Date;TicketPrice;Capacity;TicketsSold");
        foreach (var e in db.Events.OrderBy(e => e.Date))
        {
            sb.AppendLine(string.Join(';',
                e.Id,
                Escape(e.Name),
                Escape(e.Sport),
                Escape(e.Location),
                e.Date.ToString("o", CultureInfo.InvariantCulture),
                e.TicketPrice.ToString(CultureInfo.InvariantCulture),
                e.Capacity,
                e.TicketsSold));
        }
        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }

    public void ExportEventsJson(string path)
    {
        using var db = new AppDbContext();
        var events = db.Events.OrderBy(e => e.Date).ToList();
        var json = JsonSerializer.Serialize(events, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json, Encoding.UTF8);
    }

    // ---------- IMPORT ----------

    /// <summary>Importa evenimente dintr-un CSV (cele cu Id existent sunt actualizate).</summary>
    public int ImportEventsCsv(string path)
    {
        var lines = File.ReadAllLines(path);
        var imported = new List<SportEvent>();

        foreach (var line in lines.Skip(1)) // sare peste header
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var c = line.Split(';');
            if (c.Length < 8) continue;

            imported.Add(new SportEvent
            {
                Id = int.TryParse(c[0], out var id) ? id : 0,
                Name = Unescape(c[1]),
                Sport = Unescape(c[2]),
                Location = Unescape(c[3]),
                Date = DateTime.Parse(c[4], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                TicketPrice = decimal.Parse(c[5], CultureInfo.InvariantCulture),
                Capacity = int.Parse(c[6]),
                TicketsSold = int.Parse(c[7])
            });
        }

        return Upsert(imported);
    }

    public int ImportEventsJson(string path)
    {
        var json = File.ReadAllText(path);
        var events = JsonSerializer.Deserialize<List<SportEvent>>(json) ?? new();
        return Upsert(events);
    }

    // ---------- helpers ----------

    private static int Upsert(List<SportEvent> events)
    {
        using var db = new AppDbContext();
        var count = 0;
        foreach (var e in events)
        {
            var existing = e.Id > 0 ? db.Events.Find(e.Id) : null;
            if (existing is null)
            {
                e.Id = 0; // lasam baza de date sa atribuie un id nou
                db.Events.Add(e);
            }
            else
            {
                existing.Name = e.Name;
                existing.Sport = e.Sport;
                existing.Location = e.Location;
                existing.Date = e.Date;
                existing.TicketPrice = e.TicketPrice;
                existing.Capacity = e.Capacity;
                existing.TicketsSold = e.TicketsSold;
            }
            count++;
        }
        db.SaveChanges();
        return count;
    }

    private static string Escape(string s) => s.Replace(";", ",");
    private static string Unescape(string s) => s.Trim();
}
