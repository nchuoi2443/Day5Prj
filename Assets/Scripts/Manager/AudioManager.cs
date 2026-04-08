using UnityEngine;

public enum BGType
{
	Default
}
public enum SFXType
{
	None,
	Click,
	Win,
	Lose,
}
public class AudioManager : Singleton<AudioManager>
{
	[SerializeField] private AudioConfig _audioConfig;
	[SerializeField] private AudioSource _bgAudioSource;
	[SerializeField] private AudioSource _sfxAudioSource;
	private new void Awake()
	{
		base.Awake();
		_bgAudioSource.volume = PlayerPrefs.GetFloat("BGVolume", 1);
		_sfxAudioSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1);
		PlayBG(BGType.Default);
	}

	public float GetVolumeBG() => _bgAudioSource.volume;
	public float GetVolumeSFX() => _sfxAudioSource.volume;

	public void SetVolumeBG(float volume)
	{
		_bgAudioSource.volume = volume;
		PlayerPrefs.SetFloat("BGVolume", volume);
		PlayerPrefs.Save();
	}
	public void SetVolumeSFX(float volume)
	{
		_sfxAudioSource.volume = volume;
		PlayerPrefs.SetFloat("SFXVolume", volume);
		PlayerPrefs.Save();
	}
	public void PlayBG(BGType bgType)
	{
		var clip = _audioConfig.GetBGClipSettings(bgType);
		if (clip != null)
		{
			_bgAudioSource.clip = clip;
			_bgAudioSource.loop = true;
			_bgAudioSource.Play();
		}
	}
	public void PlaySFX(SFXType sfxType)
	{
		var clip = _audioConfig.GetSFXClipSettings(sfxType);
		if (clip != null)
		{
			_sfxAudioSource.PlayOneShot(clip); 
		}
	}
}
