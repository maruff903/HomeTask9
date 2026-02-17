using System.Buffers;

namespace Domain.Modelse;

public class Departament
{
    public string Name{get;set;}="";
    public string Description{get;set;}="";
    public Employee Manager{get;set;}
}
