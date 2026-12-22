namespace Specify.Tests.Logging;

/// <summary>
/// The text of a log event as the sink renders it, property values filled in.
/// Pass it to the InMemorySink assertions to match on rendered text instead of on the message template.
/// </summary>
public sealed record RenderedMessage(string Text)
{
    public override string ToString() => Text;
}
