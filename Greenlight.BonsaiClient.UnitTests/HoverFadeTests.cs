using Greenlight.BonsaiClient;

namespace Greenlight.BonsaiClient.UnitTests;

/// <summary>
/// The tree getting out of the mouse's way. The window only reads the cursor and multiplies;
/// what is worth pinning down is that the fade goes all the way, stops there, that the option
/// being off really does mean the tree never moves, and that the cursor lands on the tree where
/// the tree actually is.
/// </summary>
public class HoverFadeTests
{
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(16);

    private static HoverFade FadedOut()
    {
        var fade = new HoverFade();
        fade.Advance(enabled: true, mouseOver: true, HoverFade.Duration);
        return fade;
    }

    [Fact]
    public void Starts_fully_there()
    {
        Assert.Equal(1, new HoverFade().Value);
    }

    [Fact]
    public void Switched_off_the_mouse_changes_nothing()
    {
        var fade = new HoverFade();

        Assert.False(fade.Advance(enabled: false, mouseOver: true, TimeSpan.FromSeconds(5)));
        Assert.Equal(1, fade.Value);
    }

    [Fact]
    public void Mouse_elsewhere_changes_nothing()
    {
        var fade = new HoverFade();

        Assert.False(fade.Advance(enabled: true, mouseOver: false, Frame));
        Assert.Equal(1, fade.Value);
    }

    [Fact]
    public void Fades_gradually_rather_than_all_at_once()
    {
        var fade = new HoverFade();

        Assert.True(fade.Advance(enabled: true, mouseOver: true, Frame));
        Assert.InRange(fade.Value, HoverFade.FadedTo + 0.01, 0.99);
    }

    [Fact]
    public void Reaches_faded_within_its_duration_and_stops_there()
    {
        var fade = new HoverFade();
        for (var t = TimeSpan.Zero; t < HoverFade.Duration + Frame; t += Frame)
            fade.Advance(enabled: true, mouseOver: true, Frame);

        Assert.Equal(HoverFade.FadedTo, fade.Value, precision: 6);
        Assert.False(fade.Advance(enabled: true, mouseOver: true, Frame));
    }

    [Fact]
    public void A_long_frame_finishes_the_fade_without_overshooting()
    {
        var fade = new HoverFade();

        fade.Advance(enabled: true, mouseOver: true, TimeSpan.FromSeconds(30));

        Assert.Equal(HoverFade.FadedTo, fade.Value, precision: 6);
    }

    [Fact]
    public void Comes_back_when_the_mouse_leaves()
    {
        var fade = FadedOut();

        fade.Advance(enabled: true, mouseOver: false, HoverFade.Duration);

        Assert.Equal(1, fade.Value, precision: 6);
    }

    [Fact]
    public void Comes_back_when_the_option_is_switched_off_mid_hover()
    {
        var fade = FadedOut();

        fade.Advance(enabled: false, mouseOver: true, HoverFade.Duration);

        Assert.Equal(1, fade.Value, precision: 6);
    }

    [Fact]
    public void A_backwards_clock_moves_nothing()
    {
        var fade = new HoverFade();

        fade.Advance(enabled: true, mouseOver: true, TimeSpan.FromMilliseconds(-50));

        Assert.Equal(1, fade.Value);
    }

    [Theory]
    [InlineData(1.0, 600, 400, 600, 400)]     // unscaled, overlay at the origin
    [InlineData(1.5, 600, 400, 400, 266.667)] // 150%: physical pixels shrink to logical ones
    [InlineData(2.0, 0, 0, 0, 0)]
    public void A_screen_pixel_lands_on_the_scene_scaled(double scaling, int x, int y, double sceneX, double sceneY)
    {
        var area = new AreaBounds(0, 0, 2560, 1400);

        var point = area.ToScene(x, y, scaling);

        Assert.Equal(sceneX, point.X, precision: 3);
        Assert.Equal(sceneY, point.Y, precision: 3);
    }

    [Fact]
    public void An_overlay_off_the_origin_is_measured_from_its_own_corner()
    {
        // A second monitor to the left puts the virtual screen at negative x.
        var area = new AreaBounds(-1920, 0, 4480, 1440);

        var point = area.ToScene(-1920 + 300, 200, 1.0);

        Assert.Equal(new ScenePoint(300, 200), point);
    }

    [Fact]
    public void A_nonsense_scale_is_treated_as_unscaled()
    {
        var point = new AreaBounds(0, 0, 100, 100).ToScene(50, 40, 0);

        Assert.Equal(new ScenePoint(50, 40), point);
    }

    [Fact]
    public void The_cursor_is_over_the_tree_only_inside_its_box()
    {
        var box = new SceneRect(100, 200, 80, 240);

        Assert.True(box.Contains(new ScenePoint(140, 300)));
        Assert.False(box.Contains(new ScenePoint(99, 300)));
        Assert.False(box.Contains(new ScenePoint(140, 441)));
    }
}
