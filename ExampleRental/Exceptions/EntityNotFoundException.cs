namespace ExampleRental.Exceptions;

public class EntityNotFoundException : Exception
{
    private static string ComposeMessage(string? message, string? entityName, string? searchCriteria) =>
        $"Entity {entityName} not found. {message}";

    public EntityNotFoundException(string? message, string? entityName, string? searchCriteria) : base(
        ComposeMessage(message, entityName, searchCriteria))
    {
        EntityName = entityName;
        SearchCriteria = searchCriteria;
    }
    
    public string? EntityName { get; set; }
    public string? SearchCriteria { get; set; }
}