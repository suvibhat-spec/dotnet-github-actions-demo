namespace HelloApp;

public class Greeter
{
    public string Greet(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Hello, World!";

        return $"Hello, {name}!";
    }
}
