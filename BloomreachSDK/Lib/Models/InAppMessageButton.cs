namespace Bloomreach
{
    public class InAppMessageButton
    {
        public InAppMessageButton(string? text, string? url)
        {
            Text = text;
            Url = url;
        }

        public string? Text { get; }
        public string? Url { get; }
    }
}
