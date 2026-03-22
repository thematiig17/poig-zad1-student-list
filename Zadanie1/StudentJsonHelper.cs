using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Zadanie1
{
    public static class StudentJsonHelper
    {
        public static void ZapiszDoJsona(List<Student> studenci, string sciezka)
        {
            var opcje = new JsonSerializerOptions { WriteIndented = true };
            string json = System.Text.Json.JsonSerializer.Serialize(studenci, opcje);
            System.IO.File.WriteAllText(sciezka, json);
        }
        public static List<Student> OdczytajZJsona(string sciezka)
        {
            string json = System.IO.File.ReadAllText(sciezka);
            try
            {
                List<Student> studenci = System.Text.Json.JsonSerializer.Deserialize<List<Student>>(json);
                MessageBox.Show("Wczytano pomyślnie!");
                return studenci;
            } catch
            {
                MessageBox.Show("Nie można odczytać danych z pliku JSON. Upewnij się, że plik jest poprawny.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Student>();
            }
            
        }
    }
}
