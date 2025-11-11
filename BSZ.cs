using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchuelerVerwaltung
{
    public class BSZ
    {
        private List<Klasse> klassen;
        private int anzahl = 0;
        public List<Klasse> Klassen { get => klassen; }
        public int Anzahl { get => anzahl; set => anzahl = value; }

        public BSZ()
        {
            klassen = new List<Klasse>();
            ladeKlassen();
        }


        private void aufnehmen(Klasse neueKlasse)
        {

        }

        private void ladeKlassen()
        {
            

            using var reader = new StreamReader("Klassen.csv");
            while (reader.EndOfStream != true)
            {
                Klasse klasse = new Klasse(reader.ReadLine());
                klassen.Add(klasse);
                anzahl++;
                
            }
        }

    }
}
