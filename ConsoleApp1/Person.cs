namespace ConsoleApp1;

internal class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public string Gender { get; set; }

    public bool IsAdult()
    {
        return Age >= 18;
    }   

// validate gender
    private void ValidateGender(string gender)
    {
        if (gender != "Male" && gender != "Female")
        {
            throw new ArgumentException("Gender must be either 'Male' or 'Female'.");
        }
    }

    public Person(string name, int age, string gender)
    {
        Name = name;
        Age = age;
        Gender = gender;
    }
}
