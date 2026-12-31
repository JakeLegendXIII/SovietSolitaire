using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SovietSolitaire.Engine.Input;
using SovietSolitaire.Engine.Library;
using System;

namespace SovietSolitaire.Engine.Entities;

public class CreditsDialog : IGameEntity
{
    private const string Title = "Credits";
    private const string CloseLabel = "Close";
    private const int Width = 600;
    private const int Padding = 28;
    private const int TitleGap = 24;
    private const int LineGap = 12;
    private const int ButtonGap = 24;

    private static readonly string[] CreditLines =
    [
        "Programmer: Jake Kirkbride",
        "Music: Jake Kirkbride",
        "Artwork: Jake Kirkbride",
        "Royal Crown Reference Art: Kenney Assets",
        "Sound Effects: Kenney Assets",
        "Font: ChevyRay's Pixel Font Megapack"
    ];

    private readonly Texture2D _texture;
    private readonly Texture2D _buttonTexture;
    private readonly SpriteFont _font;
    private readonly Vector2 _titlePosition;
    private readonly Vector2[] _linePositions;
    private readonly Vector2 _closeLabelPosition;
    private bool _isHovered;
    private bool _isPressed;

    public bool IsOpen { get; private set; }
    public Rectangle Bounds { get; }
    public Rectangle CloseButtonBounds { get; }

    public CreditsDialog(Point viewportSize)
    {
        _texture = AssetManager.ConfirmationBanner;
        _buttonTexture = AssetManager.ButtonUI;
        _font = AssetManager.FarawayFont;

        int width = Math.Min(Width, viewportSize.X - Padding * 2);
        Vector2 titleSize = _font.MeasureString(Title);
        Vector2[] lineSizes = new Vector2[CreditLines.Length];
        float linesHeight = 0f;
        for (int i = 0; i < CreditLines.Length; i++)
        {
            lineSizes[i] = _font.MeasureString(CreditLines[i]);
            linesHeight += lineSizes[i].Y;
            if (i < CreditLines.Length - 1)
                linesHeight += LineGap;
        }

        int height = (int)MathF.Ceiling(
            Padding * 2 + titleSize.Y + TitleGap + linesHeight + ButtonGap + _buttonTexture.Height);

        Bounds = new Rectangle(
            (viewportSize.X - width) / 2,
            (viewportSize.Y - height) / 2,
            width,
            height);

        _titlePosition = new Vector2(
            MathF.Floor(Bounds.Center.X - titleSize.X / 2),
            Bounds.Top + Padding);

        _linePositions = new Vector2[CreditLines.Length];
        float currentY = _titlePosition.Y + titleSize.Y + TitleGap;
        for (int i = 0; i < CreditLines.Length; i++)
        {
            _linePositions[i] = new Vector2(
                MathF.Floor(Bounds.Center.X - lineSizes[i].X / 2),
                MathF.Floor(currentY));
            currentY += lineSizes[i].Y + LineGap;
        }

        CloseButtonBounds = new Rectangle(
            Bounds.Center.X - _buttonTexture.Width / 2,
            Bounds.Bottom - Padding - _buttonTexture.Height,
            _buttonTexture.Width,
            _buttonTexture.Height);
        Vector2 closeSize = _font.MeasureString(CloseLabel);
        _closeLabelPosition = new Vector2(
            MathF.Floor(CloseButtonBounds.Center.X - closeSize.X / 2),
            MathF.Floor(CloseButtonBounds.Center.Y - closeSize.Y / 2));
    }

    public void Show()
    {
        IsOpen = true;
        _isHovered = false;
        _isPressed = false;
    }

    public void Close()
    {
        IsOpen = false;
        _isHovered = false;
        _isPressed = false;
    }

    public void Update(GameTime gameTime)
    {
        if (!IsOpen)
            return;

        Point mousePosition = InputManager.GetTransformedMousePosition(0, 0).ToPoint();
        _isHovered = InputManager.IsMouseInViewport && CloseButtonBounds.Contains(mousePosition);

        if (InputManager.IsLeftMouseButtonDown())
            _isPressed = _isHovered;

        if (!InputManager.IsLeftMouseButtonHeld())
        {
            bool clicked = _isPressed && _isHovered;
            _isPressed = false;
            if (clicked)
                Close();
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (!IsOpen)
            return;

        spriteBatch.Draw(_texture, Bounds, Color.White);
        spriteBatch.DrawString(_font, Title, _titlePosition, Color.White);
        for (int i = 0; i < CreditLines.Length; i++)
        {
            spriteBatch.DrawString(_font, CreditLines[i], _linePositions[i], Color.White);
        }

        Color tint = _isHovered ? (_isPressed ? Color.Gray : Color.LightGray) : Color.White;
        spriteBatch.Draw(_buttonTexture, CloseButtonBounds, tint);
        spriteBatch.DrawString(_font, CloseLabel, _closeLabelPosition, Color.White);
    }
}
