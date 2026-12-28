namespace Specify.Tests.Logging
{
    public sealed record RenderedMessage(string Text)
    {
        public override string ToString() => Text;
    }
}
