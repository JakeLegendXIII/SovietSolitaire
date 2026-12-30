using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using SovietSolitaire.Engine.Graphics;
using SovietSolitaire.Engine.Input;
using SovietSolitaire.Engine.Library;
using SovietSolitaire.Engine.Sound;
using System;

namespace SovietSolitaire.Engine.Entities;

public class SettingsDialog : IGameEntity
{
    private const string Title = "Settings";
    private const string SfxLabel = "Sound Effects";
    private const string MusicLabel = "Music";
    private const string DisableSfxLabel = "Disable SFX";
    private const string DisableMusicLabel = "Disable Music";
    private const string CloseLabel = "Close";

    private const int Width = 620;
    private const int Height = 330;
    private const int Padding = 32;
    private const int SliderWidth = 340;
    private const int SliderTrackHeight = 10;
    private const int SliderThumbWidth = 14;
    private const int SliderThumbHeight = 24;
    private const int SliderHitPaddingY = 10;
    private const int CheckboxSize = 22;
    private const int CheckboxLabelGap = 10;
    private const int CheckboxOffsetX = 375;

    private static readonly Color InsetFillColor = new Color(32, 34, 46);
    private static readonly Color AccentBlue = new Color(78, 102, 245);
    private static readonly Color HighlightBlue = new Color(142, 157, 245);
    private static readonly Color DisabledBorderColor = new Color(95, 99, 118);
    private static readonly Color DisabledFillColor = new Color(105, 109, 128);
    private static readonly Color DisabledTextColor = new Color(155, 159, 178);

    private enum DragTarget
    {
        None,
        SfxSlider,
        MusicSlider
    }

    private readonly Texture2D _texture;
    private readonly Texture2D _buttonTexture;
    private readonly SpriteFont _font;
    private readonly Vector2 _titlePosition;
    private readonly Vector2 _sfxLabelPosition;
    private readonly Vector2 _musicLabelPosition;
    private readonly Vector2 _disableSfxLabelPosition;
    private readonly Vector2 _disableMusicLabelPosition;
    private readonly Vector2 _closeLabelPosition;

    private readonly Rectangle _sfxTrackBounds;
    private readonly Rectangle _sfxSliderHitBounds;
    private readonly Rectangle _musicTrackBounds;
    private readonly Rectangle _musicSliderHitBounds;
    private readonly Rectangle _disableSfxBoxBounds;
    private readonly Rectangle _disableSfxHitBounds;
    private readonly Rectangle _disableMusicBoxBounds;
    private readonly Rectangle _disableMusicHitBounds;

    private DragTarget _activeDrag = DragTarget.None;
    private bool _isSfxSliderHovered;
    private bool _isMusicSliderHovered;
    private bool _isDisableSfxHovered;
    private bool _isDisableSfxPressed;
    private bool _isDisableMusicHovered;
    private bool _isDisableMusicPressed;
    private bool _isCloseHovered;
    private bool _isClosePressed;

    public bool IsOpen { get; private set; }
    public Rectangle Bounds { get; }
    public Rectangle CloseButtonBounds { get; }

    public SettingsDialog(Point viewportSize)
    {
        _texture = AssetManager.ConfirmationBanner;
        _buttonTexture = AssetManager.ButtonUI;
        _font = AssetManager.FarawayFont;

        int width = Math.Min(Width, viewportSize.X - Padding * 2);
        int height = Math.Min(Height, viewportSize.Y - Padding * 2);
        Bounds = new Rectangle(
            (viewportSize.X - width) / 2,
            (viewportSize.Y - height) / 2,
            width,
            height);

        int contentLeft = Bounds.Left + Padding;
        Vector2 titleSize = _font.MeasureString(Title);
        _titlePosition = new Vector2(
            MathF.Floor(Bounds.Center.X - titleSize.X / 2),
            Bounds.Top + 26);

        // Sound Effects row
        _sfxLabelPosition = new Vector2(contentLeft, Bounds.Top + 72);
        int sfxCenterY = Bounds.Top + 108;
        _sfxTrackBounds = new Rectangle(
            contentLeft,
            sfxCenterY - SliderTrackHeight / 2,
            SliderWidth,
            SliderTrackHeight);
        _sfxSliderHitBounds = new Rectangle(
            _sfxTrackBounds.X - SliderThumbWidth / 2,
            sfxCenterY - SliderThumbHeight / 2 - SliderHitPaddingY / 2,
            _sfxTrackBounds.Width + SliderThumbWidth,
            SliderThumbHeight + SliderHitPaddingY);

        int checkboxX = contentLeft + CheckboxOffsetX;
        Vector2 disableSfxSize = _font.MeasureString(DisableSfxLabel);
        _disableSfxBoxBounds = new Rectangle(
            checkboxX,
            sfxCenterY - CheckboxSize / 2,
            CheckboxSize,
            CheckboxSize);
        _disableSfxLabelPosition = new Vector2(
            _disableSfxBoxBounds.Right + CheckboxLabelGap,
            MathF.Floor(sfxCenterY - disableSfxSize.Y / 2));
        _disableSfxHitBounds = new Rectangle(
            _disableSfxBoxBounds.X,
            _disableSfxBoxBounds.Y,
            CheckboxSize + CheckboxLabelGap + (int)MathF.Ceiling(disableSfxSize.X),
            CheckboxSize);

        // Music row
        _musicLabelPosition = new Vector2(contentLeft, Bounds.Top + 154);
        int musicCenterY = Bounds.Top + 190;
        _musicTrackBounds = new Rectangle(
            contentLeft,
            musicCenterY - SliderTrackHeight / 2,
            SliderWidth,
            SliderTrackHeight);
        _musicSliderHitBounds = new Rectangle(
            _musicTrackBounds.X - SliderThumbWidth / 2,
            musicCenterY - SliderThumbHeight / 2 - SliderHitPaddingY / 2,
            _musicTrackBounds.Width + SliderThumbWidth,
            SliderThumbHeight + SliderHitPaddingY);

        Vector2 disableMusicSize = _font.MeasureString(DisableMusicLabel);
        _disableMusicBoxBounds = new Rectangle(
            checkboxX,
            musicCenterY - CheckboxSize / 2,
            CheckboxSize,
            CheckboxSize);
        _disableMusicLabelPosition = new Vector2(
            _disableMusicBoxBounds.Right + CheckboxLabelGap,
            MathF.Floor(musicCenterY - disableMusicSize.Y / 2));
        _disableMusicHitBounds = new Rectangle(
            _disableMusicBoxBounds.X,
            _disableMusicBoxBounds.Y,
            CheckboxSize + CheckboxLabelGap + (int)MathF.Ceiling(disableMusicSize.X),
            CheckboxSize);

        // Close button
        CloseButtonBounds = new Rectangle(
            Bounds.Center.X - _buttonTexture.Width / 2,
            Bounds.Bottom - 28 - _buttonTexture.Height,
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
        ResetInputState();
    }

    public void Close()
    {
        IsOpen = false;
        ResetInputState();
    }

    public void Update(GameTime gameTime)
    {
        if (!IsOpen)
            return;

        Point mousePosition = InputManager.GetTransformedMousePosition(0, 0).ToPoint();
        bool inViewport = InputManager.IsMouseInViewport;

        _isSfxSliderHovered = inViewport && _sfxSliderHitBounds.Contains(mousePosition);
        _isMusicSliderHovered = inViewport && _musicSliderHitBounds.Contains(mousePosition);
        _isDisableSfxHovered = inViewport && _disableSfxHitBounds.Contains(mousePosition);
        _isDisableMusicHovered = inViewport && _disableMusicHitBounds.Contains(mousePosition);
        _isCloseHovered = inViewport && CloseButtonBounds.Contains(mousePosition);

        if (InputManager.IsLeftMouseButtonDown())
        {
            if (_isSfxSliderHovered)
            {
                _activeDrag = DragTarget.SfxSlider;
                AudioSettings.SfxVolume = CalculateSliderValue(mousePosition.X, _sfxTrackBounds);
            }
            else if (_isMusicSliderHovered)
            {
                _activeDrag = DragTarget.MusicSlider;
                AudioSettings.MusicVolume = CalculateSliderValue(mousePosition.X, _musicTrackBounds);
            }
            else
            {
                _isDisableSfxPressed = _isDisableSfxHovered;
                _isDisableMusicPressed = _isDisableMusicHovered;
                _isClosePressed = _isCloseHovered;
            }
        }

        if (InputManager.IsLeftMouseButtonHeld())
        {
            if (_activeDrag == DragTarget.SfxSlider)
            {
                AudioSettings.SfxVolume = CalculateSliderValue(mousePosition.X, _sfxTrackBounds);
            }
            else if (_activeDrag == DragTarget.MusicSlider)
            {
                AudioSettings.MusicVolume = CalculateSliderValue(mousePosition.X, _musicTrackBounds);
            }
            return;
        }

        if (_activeDrag == DragTarget.SfxSlider)
        {
            PlaySfxPreview();
        }
        _activeDrag = DragTarget.None;

        if (_isDisableSfxPressed && _isDisableSfxHovered)
        {
            AudioSettings.IsSfxDisabled = !AudioSettings.IsSfxDisabled;
        }
        else if (_isDisableMusicPressed && _isDisableMusicHovered)
        {
            AudioSettings.IsMusicDisabled = !AudioSettings.IsMusicDisabled;
        }
        else if (_isClosePressed && _isCloseHovered)
        {
            Close();
        }

        _isDisableSfxPressed = false;
        _isDisableMusicPressed = false;
        _isClosePressed = false;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (!IsOpen)
            return;

        spriteBatch.Draw(_texture, Bounds, Color.White);
        spriteBatch.DrawString(_font, Title, _titlePosition, Color.White);

        DrawVolumeSection(
            spriteBatch,
            SfxLabel,
            _sfxLabelPosition,
            _sfxTrackBounds,
            AudioSettings.SfxVolume,
            AudioSettings.IsSfxDisabled,
            _isSfxSliderHovered || _activeDrag == DragTarget.SfxSlider);

        DrawCheckbox(
            spriteBatch,
            _disableSfxBoxBounds,
            DisableSfxLabel,
            _disableSfxLabelPosition,
            AudioSettings.IsSfxDisabled,
            _isDisableSfxHovered);

        DrawVolumeSection(
            spriteBatch,
            MusicLabel,
            _musicLabelPosition,
            _musicTrackBounds,
            AudioSettings.MusicVolume,
            AudioSettings.IsMusicDisabled,
            _isMusicSliderHovered || _activeDrag == DragTarget.MusicSlider);

        DrawCheckbox(
            spriteBatch,
            _disableMusicBoxBounds,
            DisableMusicLabel,
            _disableMusicLabelPosition,
            AudioSettings.IsMusicDisabled,
            _isDisableMusicHovered);

        Color closeTint = _isCloseHovered ? (_isClosePressed ? Color.Gray : Color.LightGray) : Color.White;
        spriteBatch.Draw(_buttonTexture, CloseButtonBounds, closeTint);
        spriteBatch.DrawString(_font, CloseLabel, _closeLabelPosition, Color.White);
    }

    private void DrawVolumeSection(
        SpriteBatch spriteBatch,
        string label,
        Vector2 labelPosition,
        Rectangle trackBounds,
        float volume,
        bool isDisabled,
        bool isHighlighted)
    {
        Color textColor = isDisabled ? DisabledTextColor : Color.White;
        spriteBatch.DrawString(_font, label, labelPosition, textColor);

        string percentText = $"{(int)MathF.Round(volume * 100f)}%";
        Vector2 percentSize = _font.MeasureString(percentText);
        Vector2 percentPosition = new Vector2(
            MathF.Floor(trackBounds.Right - percentSize.X),
            labelPosition.Y);
        spriteBatch.DrawString(_font, percentText, percentPosition, textColor);

        RectangleSprite.DrawFilledRectangle(spriteBatch, trackBounds, InsetFillColor);

        int fillWidth = (int)MathF.Round(trackBounds.Width * volume);
        if (fillWidth > 0)
        {
            Rectangle fillBounds = new Rectangle(
                trackBounds.X,
                trackBounds.Y,
                fillWidth,
                trackBounds.Height);
            Color fillColor = isDisabled ? DisabledFillColor : AccentBlue;
            RectangleSprite.DrawFilledRectangle(spriteBatch, fillBounds, fillColor);
        }

        Color trackBorderColor = isDisabled ? DisabledBorderColor : (isHighlighted ? HighlightBlue : AccentBlue);
        RectangleSprite.DrawRectangle(
            spriteBatch,
            new Rectangle(trackBounds.X, trackBounds.Y, trackBounds.Width - 2, trackBounds.Height - 2),
            trackBorderColor,
            2);

        int thumbCenterX = trackBounds.X + fillWidth;
        Rectangle thumbBounds = new Rectangle(
            thumbCenterX - SliderThumbWidth / 2,
            trackBounds.Center.Y - SliderThumbHeight / 2,
            SliderThumbWidth,
            SliderThumbHeight);
        Color thumbFill = isDisabled ? DisabledFillColor : (isHighlighted ? Color.White : HighlightBlue);
        RectangleSprite.DrawFilledRectangle(spriteBatch, thumbBounds, thumbFill);
        RectangleSprite.DrawRectangle(
            spriteBatch,
            new Rectangle(thumbBounds.X, thumbBounds.Y, thumbBounds.Width - 2, thumbBounds.Height - 2),
            InsetFillColor,
            2);
    }

    private void DrawCheckbox(
        SpriteBatch spriteBatch,
        Rectangle boxBounds,
        string label,
        Vector2 labelPosition,
        bool isChecked,
        bool isHovered)
    {
        RectangleSprite.DrawFilledRectangle(spriteBatch, boxBounds, InsetFillColor);
        Color borderColor = isHovered ? Color.White : (isChecked ? HighlightBlue : AccentBlue);
        RectangleSprite.DrawRectangle(
            spriteBatch,
            new Rectangle(boxBounds.X, boxBounds.Y, boxBounds.Width - 2, boxBounds.Height - 2),
            borderColor,
            2);

        if (isChecked)
        {
            Rectangle checkBounds = new Rectangle(
                boxBounds.X + 5,
                boxBounds.Y + 5,
                boxBounds.Width - 10,
                boxBounds.Height - 10);
            RectangleSprite.DrawFilledRectangle(spriteBatch, checkBounds, HighlightBlue);
        }

        spriteBatch.DrawString(_font, label, labelPosition, Color.White);
    }

    private static float CalculateSliderValue(int mouseX, Rectangle trackBounds)
    {
        return MathHelper.Clamp((float)(mouseX - trackBounds.X) / trackBounds.Width, 0f, 1f);
    }

    private static void PlaySfxPreview()
    {
        SoundEffect[] sounds = AssetManager.CardPlaceSounds;
        if (sounds is { Length: > 0 })
        {
            AudioSettings.PlaySfx(sounds[Random.Shared.Next(sounds.Length)]);
        }
    }

    private void ResetInputState()
    {
        _activeDrag = DragTarget.None;
        _isSfxSliderHovered = false;
        _isMusicSliderHovered = false;
        _isDisableSfxHovered = false;
        _isDisableSfxPressed = false;
        _isDisableMusicHovered = false;
        _isDisableMusicPressed = false;
        _isCloseHovered = false;
        _isClosePressed = false;
    }
}
