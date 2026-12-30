using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SovietSolitaire.Engine.Input;
using SovietSolitaire.Engine.Library;
using System;

namespace SovietSolitaire.Engine.Entities;

public class SettingsButton : IGameEntity
{
    private const string Label = "Settings";

    private readonly Texture2D _texture;
    private readonly SpriteFont _font;
    private readonly Vector2 _textPosition;
    private bool _isHovered;
    private bool _isPressed;

    public Rectangle Bounds { get; }

    public SettingsButton(Point position)
    {
        _texture = AssetManager.ButtonUI;
        _font = AssetManager.ArmadaFont;
        Bounds = new Rectangle(position.X, position.Y, _texture.Width, _texture.Height);
        Vector2 textSize = _font.MeasureString(Label);
        _textPosition = new Vector2(
            MathF.Floor(Bounds.Center.X - textSize.X / 2),
            MathF.Floor(Bounds.Center.Y - textSize.Y / 2));
    }

    public void Update(GameTime gameTime) { }

    public bool Update()
    {
        Point mousePosition = InputManager.GetTransformedMousePosition(0, 0).ToPoint();
        _isHovered = InputManager.IsMouseInViewport && Bounds.Contains(mousePosition);

        if (InputManager.IsLeftMouseButtonDown())
            _isPressed = _isHovered;

        if (!InputManager.IsLeftMouseButtonHeld())
        {
            bool clicked = _isPressed && _isHovered;
            _isPressed = false;
            return clicked;
        }

        return false;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        Color tint = _isHovered ? (_isPressed ? Color.Gray : Color.LightGray) : Color.White;
        spriteBatch.Draw(_texture, Bounds, tint);
        spriteBatch.DrawString(_font, Label, _textPosition, Color.White);
    }
}
