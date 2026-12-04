namespace ValueObjectInheritanceTestConsoleApp.Domain;

public class Passport : Document
{
    public string SerialNumber { get; private set; }

    private Passport()
    {

    }

    public Passport(string serialNumber)
    {
        SerialNumber = serialNumber;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return SerialNumber;
    }
}
