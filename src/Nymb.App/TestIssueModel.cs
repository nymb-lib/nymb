namespace Nymb.App;

public enum Status
{
    Active,
    Inactive
}

public class TestIssueModel
{
    public string Id { get; set; }
    public string Name { get; set; }
    public Status Status { get; set; }
    public string Description { get; set; }
}
