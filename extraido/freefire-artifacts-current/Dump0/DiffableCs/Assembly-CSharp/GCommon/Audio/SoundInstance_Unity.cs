// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class SoundInstance_Unity : SoundInstance // TypeDefIndex: 39539
{

	// Fields
	public ResourceID AudioSourceID; // 0x40
	public AudioSource AudioSource; // 0x48
	public AudioMixerGroup VirtualVoiceCachedBus; // 0x50
	public float TargetVolume; // 0x58
	private bool m_PlayStarted; // 0x5C
	private float m_FadeOutStartTime; // 0x60
	private float m_FadeOutDuration; // 0x64
	private float m_VolumeBeforeFadeOut; // 0x68

	// Properties
	public override GameObject Emitter { get; }
	public override bool IsPlaying { get; }
	public bool IsLooping { get; }
	public bool IsFadingOut { get; }

	// Methods

	// RVA: 0x732CB8C Offset: 0x732CB8C VA: 0x732CB8C Slot: 5
	public override GameObject get_Emitter() { }

	// RVA: 0x732CC40 Offset: 0x732CC40 VA: 0x732CC40 Slot: 4
	public override bool get_IsPlaying() { }

	// RVA: 0x732CD68 Offset: 0x732CD68 VA: 0x732CD68
	public bool get_IsLooping() { }

	// RVA: 0x732CE18 Offset: 0x732CE18 VA: 0x732CE18
	public bool get_IsFadingOut() { }

	// RVA: 0x732CE48 Offset: 0x732CE48 VA: 0x732CE48
	public void UpdateVolume(float newVolume) { }

	// RVA: 0x7324618 Offset: 0x7324618 VA: 0x7324618
	public void ApplySoundEffectVolume(float soundEffectVolume) { }

	// RVA: 0x732CFEC Offset: 0x732CFEC VA: 0x732CFEC
	public void UpdatePitch(float newPitch) { }

	// RVA: 0x732D068 Offset: 0x732D068 VA: 0x732D068
	internal void UpdateFade() { }

	// RVA: 0x732D1EC Offset: 0x732D1EC VA: 0x732D1EC Slot: 7
	public override void SeekByTime(float time) { }

	// RVA: 0x732D370 Offset: 0x732D370 VA: 0x732D370 Slot: 8
	public override void SeekByPercent(float percent) { }

	// RVA: 0x732D560 Offset: 0x732D560 VA: 0x732D560 Slot: 9
	public override void Pause(bool paused) { }

	// RVA: 0x732D6E4 Offset: 0x732D6E4 VA: 0x732D6E4 Slot: 10
	public override void Break() { }

	// RVA: 0x732D798 Offset: 0x732D798 VA: 0x732D798 Slot: 11
	public override void Stop(float fadeOutTime = 0) { }

	// RVA: 0x732D170 Offset: 0x732D170 VA: 0x732D170
	private void StopAudioSource() { }

	// RVA: 0x732D8BC Offset: 0x732D8BC VA: 0x732D8BC
	private void UnloadAudioData(AudioClip clip) { }

	// RVA: 0x732DA14 Offset: 0x732DA14 VA: 0x732DA14 Slot: 12
	public override void OnEndedOrStopped() { }

	// RVA: 0x732DB40 Offset: 0x732DB40 VA: 0x732DB40 Slot: 13
	public override void Reset() { }

	// RVA: 0x732DE3C Offset: 0x732DE3C VA: 0x732DE3C
	public void .ctor() { }
}
