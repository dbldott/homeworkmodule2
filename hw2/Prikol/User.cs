namespace hw2.Prikol;

public class User
{
    public string Name { get; }
    public string Email { get; }
    public string Address { get; }

    public User(string name, string email, string address)
    {
        Name = name;
        Email = email;
        Address = address;
    }
}