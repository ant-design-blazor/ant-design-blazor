namespace AntDesign
{
    /// <summary>Context passed to Collapse semantic class and style callbacks.</summary>
    public sealed class CollapseSemanticContext
    {
        internal CollapseSemanticContext(Collapse props)
        {
            Props = props;
        }

        /// <summary>The current Collapse component parameters.</summary>
        public Collapse Props { get; }
    }
}
