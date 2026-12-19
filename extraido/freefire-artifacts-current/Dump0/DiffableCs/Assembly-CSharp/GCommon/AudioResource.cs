// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AudioResource : ObjectPoolCallbackBase // TypeDefIndex: 38645
{

	// Fields
	public ResourceID AudioID; // 0x14
	public AudioSource Audio; // 0x18
	public bool IsNeedUnloadAudioData; // 0x20
	public float TargetVolume; // 0x24

	// Properties
	public AudioClip AudioClip { get; }
	public string ClipName { get; }
	public float Duration { get; }

	// Methods

	// RVA: 0x7105034 Offset: 0x7105034 VA: 0x7105034
	public AudioClip get_AudioClip() { }

	// RVA: 0x71050E8 Offset: 0x71050E8 VA: 0x71050E8
	public string get_ClipName() { }

	// RVA: 0x7105250 Offset: 0x7105250 VA: 0x7105250
	public float get_Duration() { }

	// RVA: 0x7105358 Offset: 0x7105358 VA: 0x7105358
	private void Collect() { }

	// RVA: 0x71054C0 Offset: 0x71054C0 VA: 0x71054C0 Slot: 8
	public override void OnCollected() { }

	// RVA: 0x7105640 Offset: 0x7105640 VA: 0x7105640
	private void UnloadAudioData() { }

	// RVA: 0x7105814 Offset: 0x7105814 VA: 0x7105814
	public void Play(float fadeTime = 0, Action onFadeEnd) { }

	// RVA: 0x71059C0 Offset: 0x71059C0 VA: 0x71059C0
	public void Stop(float fadeTime = 0, Action onFadeEnd) { }

	// RVA: 0x7105BEC Offset: 0x7105BEC VA: 0x7105BEC
	public void Pause(float fadeTime = 0, Action onPaused) { }

	// RVA: 0x7105D98 Offset: 0x7105D98 VA: 0x7105D98
	public void Resume(float fadeTime = 0) { }

	// RVA: 0x7105F28 Offset: 0x7105F28 VA: 0x7105F28
	public void SetVolume(float volume, float fadeTime) { }

	// RVA: 0x71060C0 Offset: 0x71060C0 VA: 0x71060C0
	public void Seek(int sampleIndex) { }

	// RVA: 0x71061A4 Offset: 0x71061A4 VA: 0x71061A4
	public void .ctor() { }
}
