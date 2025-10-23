namespace AIMS;
public class ErrorViewModel
{
    public string RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}


public class ImportError
{
    public string Name { get; set; }
    public string Description { get; set; }
}
