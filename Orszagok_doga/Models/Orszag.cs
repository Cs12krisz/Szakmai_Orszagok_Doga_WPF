using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orszagok_doga.Models
{
    internal class Orszag
    {
        public string Nev { get; set; }
        public int Nepesseg { get; set; }
        public string Kontinens { get; set; }

        public Orszag() 
        { 
            
        }

        public override string ToString()
        {
            return $"{Nev} {Nepesseg} {Kontinens}";
        }
    }
}
