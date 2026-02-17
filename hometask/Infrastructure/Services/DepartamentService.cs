using Domain.Modelse;

namespace Infrastructure.Services;

public class DepartamentService
{
    public List<Departament> departaments = new List<Departament>();
    public List<Departament> GetDepartaments()
    {
        return departaments;
    }
    public void AddDepartaments(Departament departament)
    {
        departaments.Add(departament);
    }
    public int CountDepartaments()
    {
        return departaments.Count;
    }
}
