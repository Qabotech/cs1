using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace SchuelerVerwaltung
{
    public partial class Form1 : Form
    {

        BSZ bsz = new BSZ();
        Klasse klasse = new Klasse();

        public Form1()
        {
            InitializeComponent();
            KlassenBefullen();
        }



        private void buttonSaveSelectedClass_Click(object sender, EventArgs e)
        {
            String ausgewaehlteKlasse = Convert.ToString(comboBoxClassList.SelectedItem);
            klasse.Save(ausgewaehlteKlasse);
        }

        private void buttonLoadSelectedClass_Click(object sender, EventArgs e)
        {
            String ausgewaehlteKlasse = Convert.ToString(comboBoxClassList.SelectedItem);
            klasse.Load(ausgewaehlteKlasse);
            SchuelerBefullen();
        }

  

        private void buttonAddStudent_Click(object sender, EventArgs e)
        {
            klasse.SchuelerHinzufuegen(textBoxNachname.Text, textBoxVorname.Text, Convert.ToDateTime(textBoxGebDatum.Text), Convert.ToString(comboBoxKonfession.SelectedItem));
            SchuelerBefullen();
        }


        public void KlassenBefullen()
        {
            comboBoxClassList.DataSource = null;
            comboBoxClassList.DataSource = bsz.Klassen;
        }

        public void SchuelerBefullen()
        {
            listBoxSchueler.DataSource = null;
            listBoxSchueler.DataSource = klasse.LstSchueler;
        }
    }
}

