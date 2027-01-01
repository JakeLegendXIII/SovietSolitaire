using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using SovietSolitaire.Engine.Graphics;
using SovietSolitaire.Engine.Input;
using SovietSolitaire.Engine.Library;
using SovietSolitaire.Engine.Sound;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SovietSolitaire.Engine.Entities;

public class EntityManager : IGameEntity
{
	private const int ScreenWidth = 1280;
	private const int ScreenHeight = 800;
	private const int SlotCount = 9;
	private const int SideMargin = 20;
	private const int SlotPadding = 10;
	private const int CardsPerSuit = 10; // First card is blank can be used for back of deck or flipped cards for now
	private const float DealDuration = 0.18f;
	private const float DealSoundTriggerProgress = 0.85f;
	private const int PlayAreaBorderThickness = 6;
	private const int PlayAreaInnerPadding = 6;
	private const int PlayAreaBottomMargin = 8;

	private static readonly Color PlayAreaOuterColor = new Color(88, 88, 88);
	private static readonly Color PlayAreaInnerColor = new Color(136, 136, 136);

	private List<Slot> _slots;
	private List<Card> _cards;
	private Deck _deck;
	private Rectangle _deckBackgroundBounds;
	private Rectangle _playAreaBackgroundBounds;
	private Card[] _dealOrder;
	private int _nextDealIndex;
	private float _dealElapsed;
	private bool _dealSoundPlayed;
	private List<Card> _draggedCards;
	private Card _holdingCard;
	private Slot _dragSource;
	private Point _dragOffset;

	public bool HasWon { get; private set; }

	private bool IsDealing => _nextDealIndex < _dealOrder.Length;

	public EntityManager()
	{
		_slots = new();
		_deck = new();
		InitializeSlots();
		StartDeal();
	}

	private void InitializeSlots()
	{
		int availableWidth = ScreenWidth - (2 * SideMargin);
		int totalPadding = SlotPadding * (SlotCount - 1);
		int cardWidth = (availableWidth - totalPadding) / SlotCount;

		int startX = SideMargin;
		int slotY = (ScreenHeight / 2) - 100;
		int playAreaBottom = ScreenHeight - PlayAreaBottomMargin;

		for (int i = 0; i < SlotCount; i++)
		{
			int slotX = startX + (i * (cardWidth + SlotPadding));
			_slots.Add(new Slot(new Point(slotX, slotY), cardWidth, playAreaBottom));
		}

		InitializePlayAreaBackgrounds();
		CreateCardDeck();
	}

	private void InitializePlayAreaBackgrounds()
	{
		Rectangle deckBounds = _deck.Bounds;
		_deckBackgroundBounds = new Rectangle(
			deckBounds.X - PlayAreaBorderThickness,
			deckBounds.Y - PlayAreaBorderThickness,
			deckBounds.Width + Deck.LineWidth + (PlayAreaBorderThickness * 2),
			deckBounds.Height + Deck.LineWidth + (PlayAreaBorderThickness * 2));

		int totalSlotPadding = PlayAreaBorderThickness + PlayAreaInnerPadding;
		int slotsLeft = _slots[0].Bounds.Left;
		int slotsRight = _slots[^1].Bounds.Right + Slot.LineWidth;
		int slotsTop = _slots[0].Bounds.Top;
		int areaTop = slotsTop - totalSlotPadding;

		_playAreaBackgroundBounds = new Rectangle(
			slotsLeft - totalSlotPadding,
			areaTop,
			(slotsRight - slotsLeft) + (totalSlotPadding * 2),
			ScreenHeight - PlayAreaBottomMargin - areaTop);
	}

	public void Draw(SpriteBatch spriteBatch)
	{
		RectangleSprite.DrawLayeredRectangle(
			spriteBatch,
			_deckBackgroundBounds,
			PlayAreaOuterColor,
			PlayAreaInnerColor,
			PlayAreaBorderThickness);
		RectangleSprite.DrawLayeredRectangle(
			spriteBatch,
			_playAreaBackgroundBounds,
			PlayAreaOuterColor,
			PlayAreaInnerColor,
			PlayAreaBorderThickness);

		_deck.Draw(spriteBatch);
		_holdingCard?.Draw(spriteBatch);
		if (IsDealing && _nextDealIndex + 1 < _dealOrder.Length)
			_dealOrder[_nextDealIndex + 1].Draw(spriteBatch);

		foreach (var slot in _slots)
		{
			slot.Draw(spriteBatch);
		}

		if (IsDealing)
			_dealOrder[_nextDealIndex].Draw(spriteBatch);

		if (_draggedCards is not null)
		{
			foreach (var card in _draggedCards)
			{
				card.Draw(spriteBatch);
			}
		}
	}

	public void Update(GameTime gameTime)
	{
		if (HasWon)
			return;

		_deck.Update(gameTime);
		foreach (var slot in _slots)
		{
			slot.Update(gameTime);
		}

		if (IsDealing)
		{
			UpdateDeal(gameTime);
			UpdateCompletion();
			return;
		}

		UpdateCompletion();
		if (HasWon)
			return;

		UpdateDrag();
		UpdateCompletion();
	}

	private void UpdateCompletion()
	{
		if (IsDealing || _draggedCards is not null)
			return;

		bool royalSetCompleted = false;
		foreach (var slot in _slots)
		{
			if (slot.CompleteRoyalSet())
			{
				royalSetCompleted = true;
			}
		}

		if (royalSetCompleted)
		{
			AudioSettings.PlaySfx(AssetManager.ConfirmationSound2);
		}

		HasWon = _holdingCard is null
			&& _slots.Count(slot => slot.IsRoyalSetComplete) == 4
			&& _slots.Count(slot => slot.IsNumberedSetComplete) == 4
			&& _slots.Count(slot => slot.CardCount == 0) == 1;
	}

	private void StartDeal()
	{
		_dealOrder = _cards.GetRange(1, _cards.Count - 1).ToArray();
		Random.Shared.Shuffle(_dealOrder);
		_nextDealIndex = 0;
		_dealElapsed = 0;
		_dealSoundPlayed = false;

		foreach (var card in _dealOrder)
		{
			card.Bounds = _deck.Bounds;
		}
	}

	private void UpdateDeal(GameTime gameTime)
	{
		_dealElapsed += (float)gameTime.ElapsedGameTime.TotalSeconds;
		while (IsDealing && _dealElapsed >= DealDuration)
		{
			if (!_dealSoundPlayed)
			{
				PlayCardPlaceSound();
			}

			_slots[_nextDealIndex % SlotCount].AddCard(_dealOrder[_nextDealIndex]);
			_nextDealIndex++;
			_dealElapsed -= DealDuration;
			_dealSoundPlayed = false;
		}

		if (!IsDealing)
			return;

		float progress = _dealElapsed / DealDuration;
		if (!_dealSoundPlayed && progress >= DealSoundTriggerProgress)
		{
			PlayCardPlaceSound();
			_dealSoundPlayed = true;
		}

		Rectangle start = _deck.Bounds;
		Rectangle target = _slots[_nextDealIndex % SlotCount].GetNextCardBounds();
		progress = progress * progress * (3 - 2 * progress);
		_dealOrder[_nextDealIndex].Bounds = new Rectangle(
			(int)MathHelper.Lerp(start.X, target.X, progress),
			(int)MathHelper.Lerp(start.Y, target.Y, progress),
			(int)MathHelper.Lerp(start.Width, target.Width, progress),
			(int)MathHelper.Lerp(start.Height, target.Height, progress));
	}

	private void UpdateDrag()
	{
		Point mousePosition = InputManager.GetTransformedMousePosition(0, 0).ToPoint();
		if (_draggedCards is not null)
		{
			if (!InputManager.IsLeftMouseButtonHeld())
			{
				FinishDrag(mousePosition);
				return;
			}

			Point movement = mousePosition - _dragOffset - _draggedCards[0].Bounds.Location;
			foreach (var card in _draggedCards)
			{
				card.Bounds = new Rectangle(card.Bounds.Location + movement, card.Bounds.Size);
			}
			return;
		}

		if (!InputManager.IsMouseInViewport || !InputManager.IsLeftMouseButtonDown())
			return;

		if (_holdingCard is not null && _holdingCard.Bounds.Contains(mousePosition))
		{
			_dragSource = null;
			_draggedCards = new List<Card> { _holdingCard };
			_dragOffset = mousePosition - _holdingCard.Bounds.Location;
			_holdingCard = null;
			return;
		}

		for (int i = _slots.Count - 1; i >= 0; i--)
		{
			Slot slot = _slots[i];
			List<Card> run = slot.TakeRunAt(mousePosition);
			if (run is not null)
			{
				_dragSource = slot;
				_draggedCards = run;
				_dragOffset = mousePosition - _draggedCards[0].Bounds.Location;
				break;
			}
		}
	}

	private void FinishDrag(Point mousePosition)
	{
		Slot destination = _dragSource;
		bool moveToHoldingSlot = false;

		if (InputManager.IsActive)
		{
			Rectangle draggedCardBounds = new Rectangle(
				mousePosition - _dragOffset,
				_draggedCards[0].Bounds.Size);

			int bestOverlapArea = 0;

			if (_holdingCard is null && _draggedCards.Count == 1)
			{
				int holdingOverlap = GetIntersectionArea(draggedCardBounds, _deck.Bounds);
				if (holdingOverlap > bestOverlapArea)
				{
					bestOverlapArea = holdingOverlap;
					moveToHoldingSlot = true;
					destination = null;
				}
			}

			foreach (var slot in _slots)
			{
				if (slot.IsRoyalSetComplete)
					continue;

				if (slot != _dragSource && !_draggedCards[0].CanPlaceOn(slot.BottomCard))
					continue;

				int overlapArea = GetIntersectionArea(draggedCardBounds, slot.DropBounds);
				if (overlapArea > bestOverlapArea)
				{
					bestOverlapArea = overlapArea;
					destination = slot;
					moveToHoldingSlot = false;
				}
			}
		}

		bool moveCompleted;
		if (moveToHoldingSlot || destination is null)
		{
			moveCompleted = _dragSource is not null;
			_holdingCard = _draggedCards[0];
			Rectangle slotBounds = _deck.Bounds;
			Point cardSize = _holdingCard.Bounds.Size;
			_holdingCard.Bounds = new Rectangle(
				slotBounds.X + (slotBounds.Width - cardSize.X) / 2,
				slotBounds.Y + (slotBounds.Height - cardSize.Y) / 2,
				cardSize.X, cardSize.Y);
		}
		else
		{
			moveCompleted = destination != _dragSource;
			foreach (var card in _draggedCards)
			{
				destination.AddCard(card);
			}
		}

		if (moveCompleted)
		{
			PlayCardPlaceSound();
		}

		_draggedCards = null;
		_dragSource = null;
	}

	private static int GetIntersectionArea(Rectangle a, Rectangle b)
	{
		Rectangle intersection = Rectangle.Intersect(a, b);
		return intersection.Width * intersection.Height;
	}

	private static void PlayCardPlaceSound()
	{
		SoundEffect[] sounds = AssetManager.CardPlaceSounds;
		if (sounds is { Length: > 0 })
		{
			AudioSettings.PlaySfx(sounds[Random.Shared.Next(sounds.Length)]);
		}
	}

	private void CreateCardDeck()
	{
		(string Suit, Texture2D Texture)[] suits =
		[
			("Hearts", AssetManager.HeartCards),
			("Diamonds", AssetManager.DiamondCards),
			("Spades", AssetManager.SpadeCards),
			("Clubs", AssetManager.ClubCards)
		];
		string[] values = ["6", "7", "8", "9", "10", "Ace", "Jack", "Queen", "King"];
		Texture2D blankTexture = AssetManager.ClubCards
			?? throw new InvalidOperationException(
				"Load card assets before creating the deck.");
		int blankCardWidth = blankTexture.Width / CardsPerSuit;

		_cards = new List<Card>(1 + (suits.Length * values.Length))
		{
			new Card(
				string.Empty,
				"Blank",
				blankTexture,
				new Rectangle(0, 0, blankCardWidth, blankTexture.Height))
		};

		for (int valueIndex = 0; valueIndex < values.Length; valueIndex++)
		{
			foreach ((string suit, Texture2D texture) in suits)
			{
				int cardWidth = texture.Width / CardsPerSuit;
				Rectangle sourceRectangle = new Rectangle(
					(valueIndex + 1) * cardWidth,
					0,
					cardWidth,
					texture.Height);

				_cards.Add(new Card(suit, values[valueIndex], texture, sourceRectangle));
			}
		}
	}
}
