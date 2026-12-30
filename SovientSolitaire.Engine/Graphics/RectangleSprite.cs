using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SovietSolitaire.Engine.Graphics;

public static class RectangleSprite
{
	static Texture2D _pointTexture;

	private static Texture2D GetPointTexture(SpriteBatch spriteBatch)
	{
		if (_pointTexture == null)
		{
			_pointTexture = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
			_pointTexture.SetData(new Color[] { Color.White });
		}

		return _pointTexture;
	}

	public static void DrawRectangle(SpriteBatch spriteBatch, Rectangle rectangle, Color color, int lineWidth)
	{
		Texture2D pointTexture = GetPointTexture(spriteBatch);

		spriteBatch.Draw(pointTexture, new Rectangle(rectangle.X, rectangle.Y, lineWidth, rectangle.Height + lineWidth), color);
		spriteBatch.Draw(pointTexture, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width + lineWidth, lineWidth), color);
		spriteBatch.Draw(pointTexture, new Rectangle(rectangle.X + rectangle.Width, rectangle.Y, lineWidth, rectangle.Height + lineWidth), color);
		spriteBatch.Draw(pointTexture, new Rectangle(rectangle.X, rectangle.Y + rectangle.Height, rectangle.Width + lineWidth, lineWidth), color);
	}

	public static void DrawFilledRectangle(SpriteBatch spriteBatch, Rectangle rectangle, Color color)
	{
		Texture2D pointTexture = GetPointTexture(spriteBatch);
		spriteBatch.Draw(pointTexture, rectangle, color);
	}

	public static void DrawLayeredRectangle(
		SpriteBatch spriteBatch,
		Rectangle outerRectangle,
		Color outerColor,
		Color innerColor,
		int borderThickness)
	{
		DrawFilledRectangle(spriteBatch, outerRectangle, outerColor);

		Rectangle innerRectangle = new Rectangle(
			outerRectangle.X + borderThickness,
			outerRectangle.Y + borderThickness,
			outerRectangle.Width - (borderThickness * 2),
			outerRectangle.Height - (borderThickness * 2));

		if (innerRectangle.Width > 0 && innerRectangle.Height > 0)
		{
			DrawFilledRectangle(spriteBatch, innerRectangle, innerColor);
		}
	}
}
