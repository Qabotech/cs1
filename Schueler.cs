using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchuelerVerwaltung
{
    public class Schueler
    {
        private string nachname;
        private string vorname;        
        private DateTime gebDatum;
        private string konfession;

        public Schueler(string nachname, string vorname, DateTime gebDatum, string konfession)
        {
            this.nachname = nachname;
            this.vorname = vorname;
            this.gebDatum = gebDatum;
            this.konfession = konfession;
        }

        public string Nachname { get => nachname; set => nachname = value; }
        public string Vorname { get => vorname; set => vorname = value; }
        public DateTime GebDatum { get => gebDatum; set => gebDatum = value; }
        public string Konfession { get => konfession; set => konfession = value; }




        public override string ToString()
        {
            return nachname + " " + vorname + " " + gebDatum + " " + konfession;
        }


    }
}
