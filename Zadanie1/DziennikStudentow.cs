using System;
using System.Collections.Generic;
using System.Text;

namespace Zadanie1
{
    public class DziennikStudentow
    {
        List<Student> listaStudentow { get; set; }

        public DziennikStudentow()
        {
            listaStudentow = new List<Student>();
        }
        public Student getStudent(int id)
        {
            return listaStudentow[id];
        }
        public void addStudent(Student student)
        {
            listaStudentow.Add(student);
        }
        public int getStudenciCount()
        {
            return listaStudentow.Count;
        }
    }
}
