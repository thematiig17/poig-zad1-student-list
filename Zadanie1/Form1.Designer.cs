namespace Zadanie1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBox_Imie = new TextBox();
            textBox_Nazwisko = new TextBox();
            comboBox_RokStudiow = new ComboBox();
            listBox_Studenci = new ListBox();
            button_DodajDane = new Button();
            button_WczytajPlik = new Button();
            groupBox1 = new GroupBox();
            dateTime_DataUrodzenia = new DateTimePicker();
            label4 = new Label();
            groupBox2 = new GroupBox();
            textBox_NrMieszkania = new TextBox();
            checkBox_CzyNrMieszkania = new CheckBox();
            textBox_NrBudynku = new TextBox();
            textBox_KodPocztowyBot = new TextBox();
            label10 = new Label();
            textBox_KodPocztowyTop = new TextBox();
            label9 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textBox_Miasto = new TextBox();
            textBox_Ulica = new TextBox();
            label11 = new Label();
            label12 = new Label();
            button_EdytujDane = new Button();
            button_UsunDane = new Button();
            button_ZapiszPlik = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 29);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(30, 15);
            label1.TabIndex = 0;
            label1.Text = "Imie";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 51);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 1;
            label2.Text = "Nazwisko";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 98);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 2;
            label3.Text = "Rok studiów";
            label3.Click += label3_Click;
            // 
            // textBox_Imie
            // 
            textBox_Imie.Location = new Point(104, 27);
            textBox_Imie.Margin = new Padding(2, 1, 2, 1);
            textBox_Imie.Name = "textBox_Imie";
            textBox_Imie.Size = new Size(208, 23);
            textBox_Imie.TabIndex = 3;
            textBox_Imie.KeyPress += textBox_Imie_KeyPress;
            // 
            // textBox_Nazwisko
            // 
            textBox_Nazwisko.Location = new Point(104, 50);
            textBox_Nazwisko.Margin = new Padding(2, 1, 2, 1);
            textBox_Nazwisko.Name = "textBox_Nazwisko";
            textBox_Nazwisko.Size = new Size(208, 23);
            textBox_Nazwisko.TabIndex = 4;
            textBox_Nazwisko.KeyPress += textBox_Nazwisko_KeyPress;
            // 
            // comboBox_RokStudiow
            // 
            comboBox_RokStudiow.FormattingEnabled = true;
            comboBox_RokStudiow.Location = new Point(104, 97);
            comboBox_RokStudiow.Margin = new Padding(2, 1, 2, 1);
            comboBox_RokStudiow.Name = "comboBox_RokStudiow";
            comboBox_RokStudiow.Size = new Size(81, 23);
            comboBox_RokStudiow.TabIndex = 5;
            // 
            // listBox_Studenci
            // 
            listBox_Studenci.BackColor = Color.LightGray;
            listBox_Studenci.FormattingEnabled = true;
            listBox_Studenci.Location = new Point(420, 50);
            listBox_Studenci.Margin = new Padding(2, 1, 2, 1);
            listBox_Studenci.Name = "listBox_Studenci";
            listBox_Studenci.Size = new Size(438, 334);
            listBox_Studenci.TabIndex = 6;
            listBox_Studenci.SelectedIndexChanged += listBox_Studenci_SelectedIndexChanged;
            // 
            // button_DodajDane
            // 
            button_DodajDane.Location = new Point(12, 378);
            button_DodajDane.Margin = new Padding(2, 1, 2, 1);
            button_DodajDane.Name = "button_DodajDane";
            button_DodajDane.Size = new Size(123, 68);
            button_DodajDane.TabIndex = 7;
            button_DodajDane.Text = "Dodaj studenta";
            button_DodajDane.UseVisualStyleBackColor = true;
            button_DodajDane.Click += button_wyslij_Click;
            // 
            // button_WczytajPlik
            // 
            button_WczytajPlik.Location = new Point(420, 394);
            button_WczytajPlik.Margin = new Padding(2, 1, 2, 1);
            button_WczytajPlik.Name = "button_WczytajPlik";
            button_WczytajPlik.Size = new Size(215, 52);
            button_WczytajPlik.TabIndex = 8;
            button_WczytajPlik.Text = "Wczytaj liste studentów z pliku";
            button_WczytajPlik.UseVisualStyleBackColor = true;
            button_WczytajPlik.Click += button1_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LightGray;
            groupBox1.Controls.Add(dateTime_DataUrodzenia);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(comboBox_RokStudiow);
            groupBox1.Controls.Add(textBox_Imie);
            groupBox1.Controls.Add(textBox_Nazwisko);
            groupBox1.Location = new Point(12, 50);
            groupBox1.Margin = new Padding(1);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(1);
            groupBox1.Size = new Size(397, 131);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dane podstawowe";
            // 
            // dateTime_DataUrodzenia
            // 
            dateTime_DataUrodzenia.Location = new Point(104, 74);
            dateTime_DataUrodzenia.Margin = new Padding(1);
            dateTime_DataUrodzenia.Name = "dateTime_DataUrodzenia";
            dateTime_DataUrodzenia.Size = new Size(208, 23);
            dateTime_DataUrodzenia.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 74);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 3;
            label4.Text = "Data urodzenia";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.LightGray;
            groupBox2.Controls.Add(textBox_NrMieszkania);
            groupBox2.Controls.Add(checkBox_CzyNrMieszkania);
            groupBox2.Controls.Add(textBox_NrBudynku);
            groupBox2.Controls.Add(textBox_KodPocztowyBot);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(textBox_KodPocztowyTop);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(textBox_Miasto);
            groupBox2.Controls.Add(textBox_Ulica);
            groupBox2.Location = new Point(12, 200);
            groupBox2.Margin = new Padding(1);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(1);
            groupBox2.Size = new Size(397, 161);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Dane adresowe";
            // 
            // textBox_NrMieszkania
            // 
            textBox_NrMieszkania.Enabled = false;
            textBox_NrMieszkania.Location = new Point(126, 120);
            textBox_NrMieszkania.Margin = new Padding(2, 1, 2, 1);
            textBox_NrMieszkania.Name = "textBox_NrMieszkania";
            textBox_NrMieszkania.Size = new Size(65, 23);
            textBox_NrMieszkania.TabIndex = 11;
            // 
            // checkBox_CzyNrMieszkania
            // 
            checkBox_CzyNrMieszkania.AutoSize = true;
            checkBox_CzyNrMieszkania.Location = new Point(197, 120);
            checkBox_CzyNrMieszkania.Margin = new Padding(1);
            checkBox_CzyNrMieszkania.Name = "checkBox_CzyNrMieszkania";
            checkBox_CzyNrMieszkania.Size = new Size(44, 19);
            checkBox_CzyNrMieszkania.TabIndex = 10;
            checkBox_CzyNrMieszkania.Text = "Tak";
            checkBox_CzyNrMieszkania.UseVisualStyleBackColor = true;
            checkBox_CzyNrMieszkania.CheckStateChanged += checkBox_CzyNrMieszkania_CheckStateChanged;
            // 
            // textBox_NrBudynku
            // 
            textBox_NrBudynku.Location = new Point(112, 96);
            textBox_NrBudynku.Margin = new Padding(2, 1, 2, 1);
            textBox_NrBudynku.Name = "textBox_NrBudynku";
            textBox_NrBudynku.Size = new Size(79, 23);
            textBox_NrBudynku.TabIndex = 9;
            // 
            // textBox_KodPocztowyBot
            // 
            textBox_KodPocztowyBot.Location = new Point(155, 52);
            textBox_KodPocztowyBot.Margin = new Padding(2, 1, 2, 1);
            textBox_KodPocztowyBot.MaxLength = 3;
            textBox_KodPocztowyBot.Name = "textBox_KodPocztowyBot";
            textBox_KodPocztowyBot.Size = new Size(36, 23);
            textBox_KodPocztowyBot.TabIndex = 8;
            textBox_KodPocztowyBot.KeyPress += textBox_KodPocztowyBot_KeyPress;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(140, 53);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(12, 15);
            label10.TabIndex = 7;
            label10.Text = "-";
            // 
            // textBox_KodPocztowyTop
            // 
            textBox_KodPocztowyTop.Location = new Point(112, 52);
            textBox_KodPocztowyTop.Margin = new Padding(2, 1, 2, 1);
            textBox_KodPocztowyTop.MaxLength = 2;
            textBox_KodPocztowyTop.Name = "textBox_KodPocztowyTop";
            textBox_KodPocztowyTop.Size = new Size(28, 23);
            textBox_KodPocztowyTop.TabIndex = 6;
            textBox_KodPocztowyTop.KeyPress += textBox_KodPocztowyTop_KeyPress;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(9, 52);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(82, 15);
            label9.TabIndex = 5;
            label9.Text = "Kod pocztowy";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(9, 97);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(94, 15);
            label5.TabIndex = 3;
            label5.Text = "Numer budynku";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(9, 29);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(75, 15);
            label6.TabIndex = 0;
            label6.Text = "Miejscowość";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(9, 74);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(33, 15);
            label7.TabIndex = 1;
            label7.Text = "Ulica";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(9, 121);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(105, 15);
            label8.TabIndex = 2;
            label8.Text = "Numer mieszkania";
            // 
            // textBox_Miasto
            // 
            textBox_Miasto.Location = new Point(112, 27);
            textBox_Miasto.Margin = new Padding(2, 1, 2, 1);
            textBox_Miasto.Name = "textBox_Miasto";
            textBox_Miasto.Size = new Size(208, 23);
            textBox_Miasto.TabIndex = 3;
            textBox_Miasto.KeyPress += textBox_Miasto_KeyPress;
            // 
            // textBox_Ulica
            // 
            textBox_Ulica.Location = new Point(112, 73);
            textBox_Ulica.Margin = new Padding(2, 1, 2, 1);
            textBox_Ulica.Name = "textBox_Ulica";
            textBox_Ulica.Size = new Size(208, 23);
            textBox_Ulica.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 14.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(12, 10);
            label11.Margin = new Padding(1, 0, 1, 0);
            label11.Name = "label11";
            label11.Size = new Size(217, 25);
            label11.TabIndex = 11;
            label11.Text = "Dodaj studenta do listy";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 14.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(420, 10);
            label12.Margin = new Padding(1, 0, 1, 0);
            label12.Name = "label12";
            label12.Size = new Size(152, 25);
            label12.TabIndex = 12;
            label12.Text = "Lista studentów";
            // 
            // button_EdytujDane
            // 
            button_EdytujDane.Location = new Point(145, 378);
            button_EdytujDane.Margin = new Padding(2, 1, 2, 1);
            button_EdytujDane.Name = "button_EdytujDane";
            button_EdytujDane.Size = new Size(128, 68);
            button_EdytujDane.TabIndex = 13;
            button_EdytujDane.Text = "Edytuj dane studenta";
            button_EdytujDane.UseVisualStyleBackColor = true;
            button_EdytujDane.Click += button_EdytujDane_Click;
            // 
            // button_UsunDane
            // 
            button_UsunDane.Location = new Point(283, 378);
            button_UsunDane.Margin = new Padding(2, 1, 2, 1);
            button_UsunDane.Name = "button_UsunDane";
            button_UsunDane.Size = new Size(126, 68);
            button_UsunDane.TabIndex = 14;
            button_UsunDane.Text = "Usuń studenta";
            button_UsunDane.UseVisualStyleBackColor = true;
            button_UsunDane.Click += button_UsunDane_Click;
            // 
            // button_ZapiszPlik
            // 
            button_ZapiszPlik.Location = new Point(640, 394);
            button_ZapiszPlik.Margin = new Padding(2, 1, 2, 1);
            button_ZapiszPlik.Name = "button_ZapiszPlik";
            button_ZapiszPlik.Size = new Size(215, 52);
            button_ZapiszPlik.TabIndex = 15;
            button_ZapiszPlik.Text = "Zapisz liste studentów do pliku";
            button_ZapiszPlik.UseVisualStyleBackColor = true;
            button_ZapiszPlik.Click += button_ZapiszPlik_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(863, 457);
            Controls.Add(button_ZapiszPlik);
            Controls.Add(button_UsunDane);
            Controls.Add(button_EdytujDane);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(button_WczytajPlik);
            Controls.Add(button_DodajDane);
            Controls.Add(listBox_Studenci);
            Margin = new Padding(2, 1, 2, 1);
            Name = "Form1";
            Text = "Lista studentow - Mateusz Grabowski";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox_Imie;
        private TextBox textBox_Nazwisko;
        private ComboBox comboBox_RokStudiow;
        private ListBox listBox_Studenci;
        private Button button_DodajDane;
        private Button button_WczytajPlik;
        private GroupBox groupBox1;
        private DateTimePicker dateTime_DataUrodzenia;
        private Label label4;
        private GroupBox groupBox2;
        private Label label9;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBox_Miasto;
        private TextBox textBox_Ulica;
        private TextBox textBox_KodPocztowyTop;
        private TextBox textBox_NrMieszkania;
        private CheckBox checkBox_CzyNrMieszkania;
        private TextBox textBox_NrBudynku;
        private TextBox textBox_KodPocztowyBot;
        private Label label10;
        private Label label11;
        private Label label12;
        private Button button_EdytujDane;
        private Button button_UsunDane;
        private Button button_ZapiszPlik;
    }
}
