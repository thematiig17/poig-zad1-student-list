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
            if (!sprawdzPoprawnoscDanych())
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
            string nrBudynku = textBox_NrBudynku.Text;
            int nrMieszkania = 0;

            if (checkBox_CzyNrMieszkania.Checked)
            {
                nrMieszkania = int.Parse(textBox_NrMieszkania.Text);
            }

            Adres adres = new Adres(miejscowosc, kodPocztowyTop, kodPocztowyBot, ulica, nrBudynku, nrMieszkania);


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
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Pliki JSON (*.json)|*.json|Wszystkie pliki (*.*)|*.*";
            openFileDialog.Title = "Wczytaj listę studentów";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    dziennik.setWszyscyStudenci(StudentJsonHelper.OdczytajZJsona(openFileDialog.FileName));
                    refreshListBox();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Wystąpił błąd podczas wczytywania: {ex.Message}");
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void listBox_Studenci_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_Studenci.SelectedIndex < 0)
            {
                return;
            }
            Student student = dziennik.getStudent(listBox_Studenci.SelectedIndex);

            dateTime_DataUrodzenia.Value = student.dataUrodzenia;
            comboBox_RokStudiow.SelectedIndex = (int)student.rokStudiow;

            textBox_Imie.Text = student.imie;
            textBox_Nazwisko.Text = student.nazwisko;
            textBox_Miasto.Text = student.adresZamieszkania.miejscowosc;
            if (student.adresZamieszkania.kodPocztowyTop < 10)
            {
                textBox_KodPocztowyTop.Text = "0" + student.adresZamieszkania.kodPocztowyTop.ToString();
            }
            else
            {
                textBox_KodPocztowyTop.Text = student.adresZamieszkania.kodPocztowyTop.ToString();
            }
            if (student.adresZamieszkania.kodPocztowyBot < 10)
            {
                textBox_KodPocztowyBot.Text = "00" + student.adresZamieszkania.kodPocztowyBot.ToString();
            }
            else if (student.adresZamieszkania.kodPocztowyBot < 100)
            {
                textBox_KodPocztowyBot.Text = "0" + student.adresZamieszkania.kodPocztowyBot.ToString();
            }
            else
            {
                textBox_KodPocztowyBot.Text = student.adresZamieszkania.kodPocztowyBot.ToString();
            }
            textBox_Ulica.Text = student.adresZamieszkania.ulica;
            textBox_NrBudynku.Text = student.adresZamieszkania.numerBudynku.ToString();
            if (student.adresZamieszkania.numerMieszkania == 0)
            {
                textBox_NrMieszkania.Text = string.Empty;
                textBox_NrMieszkania.Enabled = false;
                checkBox_CzyNrMieszkania.Checked = false;
            }
            else
            {
                textBox_NrMieszkania.Text = student.adresZamieszkania.numerMieszkania.ToString();
                textBox_NrMieszkania.Enabled = true;
                checkBox_CzyNrMieszkania.Checked = true;
            }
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
            if (listBox_Studenci.SelectedIndex < 0)
            {
                return;
            }
            if (!sprawdzPoprawnoscDanych())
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
            student.adresZamieszkania.numerBudynku = textBox_NrBudynku.Text;

            if (checkBox_CzyNrMieszkania.Checked)
            {
                student.adresZamieszkania.numerMieszkania = int.Parse(textBox_NrMieszkania.Text);
            }
            else
            {
                student.adresZamieszkania.numerMieszkania = 0;
            }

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
            if (!int.TryParse(textBox_KodPocztowyTop.Text, out _) || !int.TryParse(textBox_KodPocztowyBot.Text, out _))
            {
                MessageBox.Show(this, "Kod pocztowy musi składać się wyłącznie z liczb!", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (checkBox_CzyNrMieszkania.Checked && !int.TryParse(textBox_NrMieszkania.Text, out _))
            {
                MessageBox.Show(this, "Numer mieszkania musi być liczbą.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (textBox_KodPocztowyTop.Text.Length != 2 || textBox_KodPocztowyBot.Text.Length != 3)
            {
                MessageBox.Show(this, "Kod pocztowy musi składać się z 5 cyfr (format: XX-XXX).", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!Char.IsDigit(textBox_NrBudynku.Text[0]))
            {
                MessageBox.Show(this, "Numer budynku musi zaczynać się od cyfry.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void button_ZapiszPlik_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Pliki JSON (*.json)|*.json|Wszystkie pliki (*.*)|*.*";
            saveFileDialog.Title = "Zapisz liste studentów";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                StudentJsonHelper.ZapiszDoJsona(dziennik.getWszyscyStudenci(), saveFileDialog.FileName);
                MessageBox.Show("Lista studentów została zapisana do pliku JSON.", "Zapisano", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button_UsunDane_Click(object sender, EventArgs e)
        {
            if (listBox_Studenci.SelectedIndex < 0)
            {
                MessageBox.Show(this, "Nie wybrano studenta do usunięcia.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            dziennik.usunStudenta(listBox_Studenci.SelectedIndex);
            refreshListBox();
        }

        private void textBox_Nazwisko_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox_Miasto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox_KodPocztowyTop_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox_KodPocztowyBot_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}