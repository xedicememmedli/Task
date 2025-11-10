using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task1.Interfaces;

namespace Task1.Models
{
  public class Movie : Media, IPlayable
    {
        public Genre Genre { get; set; }
        public bool Watched { get; set; }

        public Movie(string Title, int Year, Genre Genre, bool Watched) 
        {
            this.Title = Title;
            this.Year = Year;
            this.Genre = Genre;
            this.Watched = Watched;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"{Title} | {Genre} | {Watched}");
        }

        public void MarkAsWatched()
        {
            Watched = true;
            Console.WriteLine($"(Title) izlenilib deye isarelendi.");
        }

        public void MarkAsUnwatched()
        {
            Watched = false;
            Console.WriteLine($"(Title) izlenilmeyib deye isarelendi.");
        }

        public void Play()
        {
            Console.WriteLine($"Playing {Title}...");
        }

        public void Stop()
        {
            Console.WriteLine($"{Title} stopped.");
        }
    }
}

    

