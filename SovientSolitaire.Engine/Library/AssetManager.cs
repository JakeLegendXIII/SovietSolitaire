using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace SovietSolitaire.Engine.Library;

public static class AssetManager
{
	public static SpriteFont ArmadaFont { get; private set; }
	public static SpriteFont FarawayFont { get; private set; }
	public static Texture2D ClubCards { get; private set; }
	public static Texture2D DiamondCards { get; private set; }
	public static Texture2D HeartCards { get; private set; }
	public static Texture2D SpadeCards { get; private set; }
	public static Texture2D ButtonUI { get; private set; }
	public static Texture2D ConfirmationBanner { get; private set; }
	public static Texture2D TableClothBackgroundPanel { get; private set; }
	public static SoundEffect[] CardPlaceSounds { get; private set; }
	public static SoundEffect ConfirmationSound { get; private set; }
	public static SoundEffect ConfirmationSound2 { get; private set; }
	public static SoundEffect Win {  get; private set; }
	public static SoundEffectInstance ChordJam2 { get; private set; }

	public static void Load(ContentManager content)
	{
		ArmadaFont = content.Load<SpriteFont>("Fonts/ArmadaBold16");		
		FarawayFont = content.Load<SpriteFont>("Fonts/Faraway16");
		ClubCards = content.Load<Texture2D>("Sprites/Club_Cards");
		DiamondCards = content.Load<Texture2D>("Sprites/Diamond_Cards");
		HeartCards = content.Load<Texture2D>("Sprites/Heart_Cards");
		SpadeCards = content.Load<Texture2D>("Sprites/Spade_Cards");
		ButtonUI = content.Load<Texture2D>("UI/MenuButton");
		ConfirmationBanner = content.Load<Texture2D>("UI/ConfirmationBanner");
		TableClothBackgroundPanel = content.Load<Texture2D>("Sprites/TableClothBackground");
		CardPlaceSounds =
		[
			content.Load<SoundEffect>("SFX/card-place-1"),
			content.Load<SoundEffect>("SFX/card-place-2"),
			content.Load<SoundEffect>("SFX/card-place-3"),
			content.Load<SoundEffect>("SFX/card-place-4")
		];
		ConfirmationSound = content.Load<SoundEffect>("SFX/confirmation_003");
        ConfirmationSound2 = content.Load<SoundEffect>("SFX/confirmation_001");
		Win = content.Load<SoundEffect>("SFX/powerUp12");
        ChordJam2 = content.Load<SoundEffect>("Music/ChordsJam2").CreateInstance();
	}
}
