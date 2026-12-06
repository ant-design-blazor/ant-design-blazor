namespace AntDesign
{
    /// <summary>Parameters passed to Calendar semantic class and style callbacks.</summary>
    public sealed class CalendarSemanticContext
    {
        internal CalendarSemanticContext(Calendar props)
        {
            Props = props;
        }

        /// <summary>The current Calendar component parameters.</summary>
        public Calendar Props { get; }
    }
}
