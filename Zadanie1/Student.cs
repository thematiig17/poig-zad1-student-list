using System;
using System.Collections.Generic;
using System.Text;

namespace Zadanie1
{
    public class Student
    {
        public Guid id { get; set; }
        public string imie { get; set; }
        public string nazwisko { get; set; }
        public DateTime dataUrodzenia { get; set; }
        public Adres adresZamieszkania { get; set; }
        public RokStudiow rokStudiow { get; set; }
        
        public enum RokStudiow
        {
            I = 1,
            II = 2,
            III = 3
        }
        public Student()
        {
        }
        public Student(string imie, string nazwisko, DateTime dataUrodzenia, RokStudiow rokStudiow, Adres adres)
        {
            this.imie = imie;
            this.nazwisko = nazwisko;
            this.dataUrodzenia = dataUrodzenia;
            this.rokStudiow = rokStudiow;
            adresZamieszkania = adres;
            id = Guid.NewGuid();
        }

        public override string ToString()
        {
            return $"{imie} {nazwisko}, (ID: {id})";
        }
    }
}
