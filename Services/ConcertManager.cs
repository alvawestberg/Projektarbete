using System;
using System.Collections.Generic;
using System.Text;
using HighwaytoDone_projektgrupp1.Models;
using System.IO;
using System.Globalization;

namespace HighwaytoDone_projektgrupp1.Services
{
    internal class ConcertManager
    {
        private List<Concert> concerts = new List<Concert>();

        public void AddConcert (Concert concert)
        {
            concerts.Add(concert);

        }

        public List<Concert> GetConcerts ()
        {
            return concerts;
        }

        public void LoadFromCsv(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');

                Concert concert = new Concert();

                concert.Id = int.Parse(parts[0]);
                concert.Datum = DateTime.ParseExact(
                    parts[1], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                concert.Tid = TimeSpan.Parse(parts[2]);
                concert.Band = parts[3];
                concert.Spelstalle = parts[4];
                concert.Stad = parts[5];
                concert.Pris = decimal.Parse(
                    parts[6], CultureInfo.InvariantCulture);

                concerts.Add(concert);
            }
        }

        public List<string> FindConcertConflicts()
        {
            List<string> conflicts = new List<string>();

            for (int i = 0; i < concerts.Count; i++)
            {
                for (int j = i + 1; j < conerts.Count; j++)
                {
                    if (concerts[i].Datum == concerts[j].Datum &&
                        concerts[i].Tid == concerts[j].Tid)
                    {
                        string conflict = concerts[i].Band + " och " + concerts[j].Band + " spelar samtidigt.";

                        conflicts.Add(conflict);
                    }
                }
            }

            return conflicts;
        }
    }
}
