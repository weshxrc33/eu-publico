// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
public abstract class GAudioEffectBase : GAudioComponentBase // TypeDefIndex: 32676
{

	// Fields
	[Tooltip("Fade in to prevent glitches on activation")]
	[Range(0, 1)]
	public float fadeInTime; // 0x20
	protected float SampleRate; // 0x24
	private double m_FadeStartTime; // 0x28
	protected bool IsFadingIn; // 0x30

	// Methods

	// RVA: 0x56D2F3C Offset: 0x56D2F3C VA: 0x56D2F3C
	private void Awake() { }

	// RVA: 0x56D2FA8 Offset: 0x56D2FA8 VA: 0x56D2FA8
	private void OnEnable() { }

	// RVA: 0x56D26B4 Offset: 0x56D26B4 VA: 0x56D26B4
	protected float GetFadeMultiplier() { }

	//  Slot: 4
	protected abstract void OnAudioFilterRead(float[] data, int channels);

	// RVA: 0x56D276C Offset: 0x56D276C VA: 0x56D276C
	protected void .ctor() { }
}
