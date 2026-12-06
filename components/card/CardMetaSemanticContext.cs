namespace AntDesign
{
    /// <summary>Parameters passed to Card.Meta semantic class and style callbacks.</summary>
    public sealed class CardMetaSemanticContext
    {
        internal CardMetaSemanticContext(CardMeta component)
        {
            Props = component;
        }

        /// <summary>The current Card.Meta parameters.</summary>
        public CardMeta Props { get; }
    }
}
