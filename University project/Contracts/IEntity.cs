namespace University_project.Contracts;

/// <summary>ობიექტი, რომელსაც უნიკალური Id აქვს (რეპოზიტორიისთვის).</summary>
internal interface IEntity
{
    Guid Id { get; }
}