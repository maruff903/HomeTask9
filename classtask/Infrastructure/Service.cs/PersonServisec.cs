using Domain.Models;

namespace Infrastructure.Service.cs;

public class PersonServisec
{
    List<User> people = new();

    public void CreateGroup(User user)
    {
        people.Add(user);
    }

    public void GetGroups()
    {
        foreach (var item in people)
        {
            System.Console.WriteLine(item.Id + " " + item.Name + " " + item.Description);
        }
        
    }
    public void Update(int oldId,int newId)
    {
        User user = new();
        foreach (var item in people)
        {
            if(item.Id == oldId)
            {
                user = item;
            }
        }
        user.Id = newId;
        
    }
    public void Delete(string name)
    {
          User user1 = new();
        foreach(var user in people)
        {
            if(user.Name == name)
            {
                user1 = user;
            }
        }
        people.Remove(user1);
        
    }

}
