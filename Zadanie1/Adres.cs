using System;
using System.Collections.Generic;
using System.Text;

namespace Zadanie1
{
    public class Adres
    {
        public string miejscowosc {  get; set; }
        public int kodPocztowyTop { get; set; }
        public int kodPocztowyBot { get; set; }
        public string ulica { get; set; }
        public int numerBudynku { get; set; }
        public int numerMieszkania { get; set; }

        public Adres(string miejscowosc, int kodPocztowyTop, int kodPocztowyBot, string ulica, int numerBudynku, int numerMieszkania = 0)
        {
            this.miejscowosc = miejscowosc;
            this.kodPocztowyTop = kodPocztowyTop;
            this.kodPocztowyBot = kodPocztowyBot;
            this.ulica = ulica;
            this.numerBudynku = numerBudynku;
            this.numerMieszkania = numerMieszkania;
        }
    }
}
