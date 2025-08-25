using BooksProjects.Models.Entities;

namespace BooksProjects.Models.Linq;

/*
 * Una clase estatica es una clase que NO se puede instanciar.
 * Solo se manda a llamar
 * Console.log()
 * Consoloe.WriteLine()
 * new Where()
 * Where.FiltraResultadosDeMascotas()
 */
public static class Where
{
    public static List<Student> GetScholarshipCandidates(List<Student> students)
    {
        var studentsFiltered = students
            .Where(s => s.Marks.Average() > 9.5)
            .OrderByDescending(s => s.Marks.Average())
            .ToList();
        return studentsFiltered;
    }
}

