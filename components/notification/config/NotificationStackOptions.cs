namespace AntDesign
{
    /// <summary>Stack behavior for globally displayed notifications.</summary>
    public sealed class NotificationStackOptions
    {
        /// <summary>Number of visible notices before the stack collapses. Defaults to 3.</summary>
        public int? Threshold { get; set; }
    }
}
