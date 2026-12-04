using Haskap.DddBase.Domain;

namespace ValueObjectInheritanceTestConsoleApp.Domain;

public abstract class Document : ValueObject
{
    public Guid Id { get; init; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        return Enumerable.Empty<object>();
    }
}
