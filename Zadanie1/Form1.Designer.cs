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
            label1.Location = new Point(23, 78);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(75, 41);
            label1.TabIndex = 0;
            label1.Text = "Imie";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 140);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(144, 41);
            label2.TabIndex = 1;
            label2.Text = "Nazwisko";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 267);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(181, 41);
            label3.TabIndex = 2;
            label3.Text = "Rok studiów";
            label3.Click += label3_Click;
            // 
            // textBox_Imie
            // 
            textBox_Imie.Location = new Point(253, 73);
            textBox_Imie.Margin = new Padding(4);
            textBox_Imie.Name = "textBox_Imie";
            textBox_Imie.Size = new Size(500, 47);
            textBox_Imie.TabIndex = 3;
            textBox_Imie.KeyPress += textBox_Imie_KeyPress;
            // 
            // textBox_Nazwisko
            // 
            textBox_Nazwisko.Location = new Point(253, 137);
            textBox_Nazwisko.Margin = new Padding(4);
            textBox_Nazwisko.Name = "textBox_Nazwisko";
            textBox_Nazwisko.Size = new Size(500, 47);
            textBox_Nazwisko.TabIndex = 4;
            // 
            // comboBox_RokStudiow
            // 
            comboBox_RokStudiow.FormattingEnabled = true;
            comboBox_RokStudiow.Location = new Point(253, 264);
            comboBox_RokStudiow.Margin = new Padding(4);
            comboBox_RokStudiow.Name = "comboBox_RokStudiow";
            comboBox_RokStudiow.Size = new Size(191, 49);
            comboBox_RokStudiow.TabIndex = 5;
            // 
            // listBox_Studenci
            // 
            listBox_Studenci.BackColor = Color.LightGray;
            listBox_Studenci.FormattingEnabled = true;
            listBox_Studenci.Location = new Point(1019, 138);
            listBox_Studenci.Margin = new Padding(4);
            listBox_Studenci.Name = "listBox_Studenci";
            listBox_Studenci.Size = new Size(1059, 906);
            listBox_Studenci.TabIndex = 6;
            listBox_Studenci.SelectedIndexChanged += listBox_Studenci_SelectedIndexChanged;
            // 
            // button_DodajDane
            // 
            button_DodajDane.Location = new Point(28, 1034);
            button_DodajDane.Margin = new Padding(4);
            button_DodajDane.Name = "button_DodajDane";
            button_DodajDane.Size = new Size(299, 186);
            button_DodajDane.TabIndex = 7;
            button_DodajDane.Text = "Dodaj studenta";
            button_DodajDane.UseVisualStyleBackColor = true;
            button_DodajDane.Click += button_wyslij_Click;
            // 
            // button_WczytajPlik
            // 
            button_WczytajPlik.Location = new Point(1019, 1077);
            button_WczytajPlik.Margin = new Padding(4);
            button_WczytajPlik.Name = "button_WczytajPlik";
            button_WczytajPlik.Size = new Size(523, 143);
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
            groupBox1.Location = new Point(28, 136);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(964, 357);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dane podstawowe";
            // 
            // dateTime_DataUrodzenia
            // 
            dateTime_DataUrodzenia.Location = new Point(253, 202);
            dateTime_DataUrodzenia.Name = "dateTime_DataUrodzenia";
            dateTime_DataUrodzenia.Size = new Size(500, 47);
            dateTime_DataUrodzenia.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 202);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(219, 41);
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
            groupBox2.Location = new Point(28, 546);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(964, 440);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            groupBox2.Text = "Dane adresowe";
            // 
            // textBox_NrMieszkania
            // 
            textBox_NrMieszkania.Enabled = false;
            textBox_NrMieszkania.Location = new Point(306, 327);
            textBox_NrMieszkania.Margin = new Padding(4);
            textBox_NrMieszkania.Name = "textBox_NrMieszkania";
            textBox_NrMieszkania.Size = new Size(152, 47);
            textBox_NrMieszkania.TabIndex = 11;
            // 
            // checkBox_CzyNrMieszkania
            // 
            checkBox_CzyNrMieszkania.AutoSize = true;
            checkBox_CzyNrMieszkania.Location = new Point(478, 329);
            checkBox_CzyNrMieszkania.Name = "checkBox_CzyNrMieszkania";
            checkBox_CzyNrMieszkania.Size = new Size(99, 45);
            checkBox_CzyNrMieszkania.TabIndex = 10;
            checkBox_CzyNrMieszkania.Text = "Tak";
            checkBox_CzyNrMieszkania.UseVisualStyleBackColor = true;
            checkBox_CzyNrMieszkania.CheckStateChanged += checkBox_CzyNrMieszkania_CheckStateChanged;
            // 
            // textBox_NrBudynku
            // 
            textBox_NrBudynku.Location = new Point(272, 263);
            textBox_NrBudynku.Margin = new Padding(4);
            textBox_NrBudynku.Name = "textBox_NrBudynku";
            textBox_NrBudynku.Size = new Size(186, 47);
            textBox_NrBudynku.TabIndex = 9;
            // 
            // textBox_KodPocztowyBot
            // 
            textBox_KodPocztowyBot.Location = new Point(376, 142);
            textBox_KodPocztowyBot.Margin = new Padding(4);
            textBox_KodPocztowyBot.Name = "textBox_KodPocztowyBot";
            textBox_KodPocztowyBot.Size = new Size(82, 47);
            textBox_KodPocztowyBot.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(341, 145);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(30, 41);
            label10.TabIndex = 7;
            label10.Text = "-";
            // 
            // textBox_KodPocztowyTop
            // 
            textBox_KodPocztowyTop.Location = new Point(272, 142);
            textBox_KodPocztowyTop.Margin = new Padding(4);
            textBox_KodPocztowyTop.Name = "textBox_KodPocztowyTop";
            textBox_KodPocztowyTop.Size = new Size(62, 47);
            textBox_KodPocztowyTop.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(23, 142);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(207, 41);
            label9.TabIndex = 5;
            label9.Text = "Kod pocztowy";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 266);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(234, 41);
            label5.TabIndex = 3;
            label5.Text = "Numer budynku";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 78);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(187, 41);
            label6.TabIndex = 0;
            label6.Text = "Miejscowość";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(23, 203);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(82, 41);
            label7.TabIndex = 1;
            label7.Text = "Ulica";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(23, 331);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(262, 41);
            label8.TabIndex = 2;
            label8.Text = "Numer mieszkania";
            // 
            // textBox_Miasto
            // 
            textBox_Miasto.Location = new Point(272, 73);
            textBox_Miasto.Margin = new Padding(4);
            textBox_Miasto.Name = "textBox_Miasto";
            textBox_Miasto.Size = new Size(500, 47);
            textBox_Miasto.TabIndex = 3;
            // 
            // textBox_Ulica
            // 
            textBox_Ulica.Location = new Point(272, 200);
            textBox_Ulica.Margin = new Padding(4);
            textBox_Ulica.Name = "textBox_Ulica";
            textBox_Ulica.Size = new Size(500, 47);
            textBox_Ulica.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 14.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(28, 28);
            label11.Name = "label11";
            label11.Size = new Size(537, 62);
            label11.TabIndex = 11;
            label11.Text = "Dodaj studenta do listy";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 14.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(1019, 28);
            label12.Name = "label12";
            label12.Size = new Size(374, 62);
            label12.TabIndex = 12;
            label12.Text = "Lista studentów";
            // 
            // button_EdytujDane
            // 
            button_EdytujDane.Location = new Point(351, 1034);
            button_EdytujDane.Margin = new Padding(4);
            button_EdytujDane.Name = "button_EdytujDane";
            button_EdytujDane.Size = new Size(310, 186);
            button_EdytujDane.TabIndex = 13;
            button_EdytujDane.Text = "Edytuj dane studenta";
            button_EdytujDane.UseVisualStyleBackColor = true;
            button_EdytujDane.Click += button_EdytujDane_Click;
            // 
            // button_UsunDane
            // 
            button_UsunDane.Location = new Point(687, 1034);
            button_UsunDane.Margin = new Padding(4);
            button_UsunDane.Name = "button_UsunDane";
            button_UsunDane.Size = new Size(305, 186);
            button_UsunDane.TabIndex = 14;
            button_UsunDane.Text = "Usuń studenta";
            button_UsunDane.UseVisualStyleBackColor = true;
            // 
            // button_ZapiszPlik
            // 
            button_ZapiszPlik.Location = new Point(1555, 1077);
            button_ZapiszPlik.Margin = new Padding(4);
            button_ZapiszPlik.Name = "button_ZapiszPlik";
            button_ZapiszPlik.Size = new Size(523, 143);
            button_ZapiszPlik.TabIndex = 15;
            button_ZapiszPlik.Text = "Zapisz liste studentów do pliku";
            button_ZapiszPlik.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(2095, 1248);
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
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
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
