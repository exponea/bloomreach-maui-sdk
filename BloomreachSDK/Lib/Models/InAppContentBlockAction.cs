using System;
namespace Bloomreach
{
    public struct InAppContentBlockAction
    {
        public InAppContentBlockActionType Type { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
    }
}

