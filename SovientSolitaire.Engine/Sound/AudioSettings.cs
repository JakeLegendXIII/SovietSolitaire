using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace SovietSolitaire.Engine.Sound;

public static class AudioSettings
{
    public const float DefaultVolume = 0.4f;

    private static float _sfxVolume = DefaultVolume;
    private static float _musicVolume = DefaultVolume;
    private static bool _isSfxDisabled;
    private static bool _isMusicDisabled;

    public static float SfxVolume
    {
        get => _sfxVolume;
        set => _sfxVolume = MathHelper.Clamp(value, 0f, 1f);
    }

    public static float MusicVolume
    {
        get => _musicVolume;
        set
        {
            _musicVolume = MathHelper.Clamp(value, 0f, 1f);
            ApplyMusicSettings();
        }
    }

    public static bool IsSfxDisabled
    {
        get => _isSfxDisabled;
        set => _isSfxDisabled = value;
    }

    public static bool IsMusicDisabled
    {
        get => _isMusicDisabled;
        set
        {
            _isMusicDisabled = value;
            ApplyMusicSettings();
        }
    }

    public static float EffectiveSfxVolume => _isSfxDisabled ? 0f : _sfxVolume;
    public static float EffectiveMusicVolume => _isMusicDisabled ? 0f : _musicVolume;

    public static void ApplyMusicSettings()
    {
        MediaPlayer.Volume = _musicVolume;
        MediaPlayer.IsMuted = _isMusicDisabled;
    }

    public static void PlaySfx(SoundEffect sound, float pitch = 0f, float pan = 0f)
    {
        if (sound is null || _isSfxDisabled || _sfxVolume <= 0f)
            return;

        sound.Play(_sfxVolume, pitch, pan);
    }
}
