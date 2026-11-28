namespace Greenlight.BonsaiClient;

/// <summary>
/// How far faded the tree is while the mouse is over it: 1 is fully there, <see cref="FadedTo"/>
/// is all but gone. Eased in a straight line both ways, so it is out of the way before the
/// pointer has finished arriving and back the moment it leaves.
/// </summary>
/// <remarks>
/// Kept apart from the window so the arithmetic is testable without one. The same numbers as
/// SystemStrip's fade, so the desk furniture all gets out of the way alike.
/// </remarks>
public sealed class HoverFade
{
    /// <summary>How see-through the tree goes while the mouse is over it.</summary>
    public const double FadedTo = 0.08;

    /// <summary>How long the fade takes, either way.</summary>
    public static readonly TimeSpan Duration = TimeSpan.FromSeconds(0.18);

    /// <summary>The current multiplier for the tree's opacity, between <see cref="FadedTo"/> and 1.</summary>
    public double Value { get; private set; } = 1;

    /// <summary>
    /// Move toward faded when the mouse is over the tree and fading is switched on, and toward
    /// fully there otherwise. Returns whether <see cref="Value"/> changed, so the caller only
    /// touches the canvas when there is something to show.
    /// </summary>
    public bool Advance(bool enabled, bool mouseOver, TimeSpan elapsed)
    {
        var target = enabled && mouseOver ? FadedTo : 1;
        if (Math.Abs(Value - target) < 0.0001) return false;

        // Clamped: a frame that arrives late, or the first after the PC wakes, should finish
        // the fade rather than overshoot it.
        var step = Math.Max(0, elapsed.TotalSeconds) / Duration.TotalSeconds * (1 - FadedTo);
        Value = Value < target ? Math.Min(target, Value + step) : Math.Max(target, Value - step);
        return true;
    }
}
