using BooksProjects.Models.Linq;

namespace BooksProjects.Models.Entities;

public class Pet
{
    public int Id { get; set; }
    public string Name { get; set; }
    public float Weight { get; set; }
    public PetType PetType { get; set; }
}

public enum PetType
{
    Dog,
    Cat,
    Fish,
    Bird,
    Rabbit
}