namespace Bloomreach;

internal class InAppMessageAction
{
    // show, action, close or error
    public string? Type { get; set; }
    public string? ErrorMessage { get; set; }
    public string? Message { get; set; }
    public string? ButtonText { get; set; }
    public string? ButtonLink { get; set; }
    public bool? IsUserInteraction { get; set; }
}
