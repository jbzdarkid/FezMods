using FezGame.Components;
using Microsoft.Xna.Framework;
using MonoMod.RuntimeDetour;

namespace PixelSpeech;

// HAT creates this component using its public Game constructor.
public sealed class ModComponent : GameComponent
{
    private Hook _speechBubbleFontHook;

    public ModComponent(Game game) : base(game)
    {
    }

    public override void Initialize()
    {
        base.Initialize();
        _speechBubbleFontHook = new Hook(typeof(SpeechBubble).GetProperty(nameof(SpeechBubble.Font)).GetGetMethod(), SpeechBubbleGetFont);
    }

    protected override void Dispose(bool disposing)
    {
        _speechBubbleFontHook?.Dispose();
        base.Dispose(disposing);
    }

    // Zuish speech passes the untranslated (English) text to the bubble, so drawing it with the pixel font makes it readable.
    private static SpeechFont SpeechBubbleGetFont(Func<SpeechBubble, SpeechFont> orig, SpeechBubble self)
    {
        return SpeechFont.Pixel;
    }
}
