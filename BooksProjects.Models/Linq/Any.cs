using BooksProjects.Models.Entities;

namespace BooksProjects.Models.Linq;

public static class Any
{
    public static bool AreThereAnyBigCats(List<Pet> pets)
    {
        return pets.Any(p => p.PetType == PetType.Cat && p.Weight > 2);
    }
}
