using System.Reflection.Metadata;

namespace Zadanie1
{
    public partial class Form1 : Form
    {
        DziennikStudentow dziennik = new DziennikStudentow();
        public Form1()
        {
            InitializeComponent();
            List<string> cyfry_rzymskie = new List<string>();
            cyfry_rzymskie.Add("I");
            cyfry_rzymskie.Add("II");
            cyfry_rzymskie.Add("III");
            comboBox_RokStudiow.DataSource = cyfry_rzymskie;

        }
        public void refreshListBox()
        {
            listBox_Studenci.Items.Clear();
            for (int i = 0; i < dziennik.getStudenciCount(); i++)
            {
                listBox_Studenci.Items.Add(dziennik.getStudent(i));
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button_wyslij_Click(object sender, EventArgs e)
        {
            if(!sprawdzPoprawnoscDanych())
            {
                return;
            }
            string imie = textBox_Imie.Text;
            string nazwisko = textBox_Nazwisko.Text;
            DateTime dataUrodzenia = dateTime_DataUrodzenia.Value;
            Student.RokStudiow rokStudiow = (Student.RokStudiow)comboBox_RokStudiow.SelectedIndex;

            string miejscowosc = textBox_Miasto.Text;
            int kodPocztowyTop = int.Parse(textBox_KodPocztowyTop.Text);
            int kodPocztowyBot = int.Parse(textBox_KodPocztowyBot.Text);
            string ulica = textBox_Ulica.Text;
            int nrBudynku = int.Parse(textBox_NrBudynku.Text);

            Adres adres = new Adres(miejscowosc, kodPocztowyTop, kodPocztowyBot, ulica, nrBudynku);


            Student student = new Student(imie, nazwisko, dataUrodzenia, rokStudiow, adres);

            MessageBox.Show(student.ToString());

            dziennik.addStudent(student);
            refreshListBox();

        }

        private void textBox_Imie_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var fileContent = string.Empty;
            var filePath = string.Empty;

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = "c:\\";
                openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 2;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    //Get the path of specified file
                    filePath = openFileDialog.FileName;

                    //Read the contents of the file into a stream
                    var fileStream = openFileDialog.OpenFile();

                    using (StreamReader reader = new StreamReader(fileStream))
                    {
                        fileContent = reader.ReadToEnd();
                    }
                }
            }

            MessageBox.Show(fileContent, "File Content at path: " + filePath, MessageBoxButtons.OK);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void listBox_Studenci_SelectedIndexChanged(object sender, EventArgs e)
        {
            Student student = dziennik.getStudent(listBox_Studenci.SelectedIndex);

            textBox_Imie.Text = student.imie;
            textBox_Nazwisko.Text = student.nazwisko;
            textBox_Miasto.Text = student.adresZamieszkania.miejscowosc;
            textBox_KodPocztowyBot.Text = student.adresZamieszkania.kodPocztowyBot.ToString();
            textBox_KodPocztowyTop.Text = student.adresZamieszkania.kodPocztowyTop.ToString();
            textBox_Ulica.Text = student.adresZamieszkania.ulica;
            textBox_NrBudynku.Text = student.adresZamieszkania.numerBudynku.ToString();

        }

        private void checkBox_CzyNrMieszkania_CheckStateChanged(object sender, EventArgs e)
        {
            if (checkBox_CzyNrMieszkania.Checked)
            {
                textBox_NrMieszkania.Enabled = true;
            }
            else
            {
                textBox_NrMieszkania.Enabled = false;
            }
        }

        private void button_EdytujDane_Click(object sender, EventArgs e)
        {
            if(!sprawdzPoprawnoscDanych())
            {
                return;
            }
            Student student = dziennik.getStudent(listBox_Studenci.SelectedIndex);
            student.imie = textBox_Imie.Text;
            student.nazwisko = textBox_Nazwisko.Text;
            student.dataUrodzenia = dateTime_DataUrodzenia.Value;
            student.rokStudiow = (Student.RokStudiow)comboBox_RokStudiow.SelectedIndex;

            student.adresZamieszkania.miejscowosc = textBox_Miasto.Text;
            student.adresZamieszkania.kodPocztowyTop = int.Parse(textBox_KodPocztowyTop.Text);
            student.adresZamieszkania.kodPocztowyBot = int.Parse(textBox_KodPocztowyBot.Text);
            student.adresZamieszkania.ulica = textBox_Ulica.Text;
            student.adresZamieszkania.numerBudynku = int.Parse(textBox_NrBudynku.Text);

            MessageBox.Show(this, "Pomyslnie zaktualizowano dane studenta.", "Lista Studentow", MessageBoxButtons.OK, MessageBoxIcon.Information);

            refreshListBox();
        }
        public bool sprawdzPoprawnoscDanych()
        {
            if (string.IsNullOrWhiteSpace(textBox_Imie.Text) || string.IsNullOrWhiteSpace(textBox_Nazwisko.Text) ||
                string.IsNullOrWhiteSpace(textBox_Miasto.Text) || string.IsNullOrWhiteSpace(textBox_KodPocztowyTop.Text) ||
                string.IsNullOrWhiteSpace(textBox_KodPocztowyBot.Text) || string.IsNullOrWhiteSpace(textBox_Ulica.Text) ||
                string.IsNullOrWhiteSpace(textBox_NrBudynku.Text))
            {
                MessageBox.Show(this, "Wszystkie pola muszą być wypełnione.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!int.TryParse(textBox_KodPocztowyTop.Text, out _) || !int.TryParse(textBox_KodPocztowyBot.Text, out _) ||
                !int.TryParse(textBox_NrBudynku.Text, out _))
            {
                MessageBox.Show(this, "Kod pocztowy i numer budynku muszą być liczbami.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if(checkBox_CzyNrMieszkania.Checked && !int.TryParse(textBox_NrMieszkania.Text, out _))
            {
                MessageBox.Show(this, "Numer mieszkania musi być liczbą.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
    }
}

//System.Diagnostics.Debug.WriteLine() - do debugowania

//delegata - wybieramy jakie metody maja sie wykonac i wykonuja sie wszystkie, a z ostatniej zwraca sie wynik.