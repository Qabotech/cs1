using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchuelerVerwaltung
{
    public class Klasse
    {
        private String bezeichnung;
        private List<Schueler> lstSchueler;
        private Schueler schueler;
        public Klasse(string bezeichnung)
        {
            this.bezeichnung = bezeichnung;
            lstSchueler = new List<Schueler>();
        }

        public Klasse()
        {
            lstSchueler = new List<Schueler>();
        }

        public List<Schueler> LstSchueler { get => lstSchueler; }
        public string Bezeichnung { get => bezeichnung; set => bezeichnung = value; }

        



        public void Save(String bezeichnung)
        {
            using var writer = new StreamWriter(bezeichnung + ".csv", false);
            
            foreach(Schueler schueler in lstSchueler)
            {
                writer.WriteLine(schueler.Nachname + ";" + schueler.Vorname + ";" + schueler.GebDatum + ";" + schueler.Konfession);
            }
        }


        public void Load(String bezeichnung)
        {
            lstSchueler.Clear();

            using var reader = new StreamReader(bezeichnung + ".csv");
            while(reader.EndOfStream != true)
            {
                String line = reader.ReadLine();
                String[] array = line.Split(";");
                schueler = new Schueler(array[0], array[1], Convert.ToDateTime(array[2]), array[3]);
                lstSchueler.Add(schueler);
            }
        }



        public void SchuelerHinzufuegen(string nachname, string vorname, DateTime gebDatum, string konfession)
        {
            schueler = new Schueler(nachname, vorname, gebDatum, konfession);
            lstSchueler.Add(schueler);
        }


        public override string ToString()
        {
            return bezeichnung;
        }
    }
}
