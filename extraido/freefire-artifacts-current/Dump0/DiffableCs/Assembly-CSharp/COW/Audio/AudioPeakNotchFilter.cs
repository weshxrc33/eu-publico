// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
[RequireComponent]
[AddComponentMenu(TeamIndex = , m_AnimStableTimePass = , DontSave = , BuffSpawnPoint = , m_LerpBeginAnimColor = , TeamIndex = , _DissolveAmountID = , RelatedShaderName2 = , m_VFXUniqueID = , )]
public class AudioPeakNotchFilter : GAudioEffectBase // TypeDefIndex: 32672
{

	// Fields
	[Range(-12, 12)]
	public float gainOrCutDecibel; // 0x34
	[Range(20, 20000)]
	public float centerFrequency; // 0x38
	[Range(0.1, 3)]
	public float bandwidthInOctaves; // 0x3C
	private float a0; // 0x40
	private float a1; // 0x44
	private float a2; // 0x48
	private float b1; // 0x4C
	private float b2; // 0x50
	private float z1; // 0x54
	private float z2; // 0x58

	// Methods

	// RVA: 0x56D2780 Offset: 0x56D2780 VA: 0x56D2780 Slot: 4
	protected override void OnAudioFilterRead(float[] data, int channels) { }

	// RVA: 0x56D29E0 Offset: 0x56D29E0 VA: 0x56D29E0
	private void UpdateCoefficients(float freq, float Q, float gainDb) { }

	// RVA: 0x56D2AE8 Offset: 0x56D2AE8 VA: 0x56D2AE8
	public void .ctor() { }
}
