namespace AntDesign
{
    /// <summary>Selection date and source reported by Calendar.</summary>
    public sealed class CalendarSelectInfo
    {
        internal CalendarSelectInfo(System.DateTime date, CalendarSelectSource source)
        {
            Date = date;
            Source = source.ToString().ToLowerInvariant();
        }

        /// <summary>The selected date.</summary>
        public System.DateTime Date { get; }

        /// <summary>The source of the selection: date, month, year, or customize.</summary>
        public string Source { get; }
    }

    internal enum CalendarSelectSource
    {
        Date,
        Month,
        Year,
        Customize,
    }
}
