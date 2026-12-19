// Dll : Assembly-CSharp.dll
// Namespace: COW.Audio
[RequireComponent]
[AddComponentMenu(TeamIndex = , m_AnimStableTimePass = , DontSave = , BuffSpawnPoint = , m_LerpBeginAnimColor = , TeamIndex = , _DissolveAmountID = , None = , InstanceID = , m_Materials = )]
public class AudioFlangerFilter : GAudioEffectBase // TypeDefIndex: 32671
{

	// Fields
	[Range(0, 1)]
	[Tooltip("Original signal")]
	public float dryMix; // 0x34
	[Range(0, 1)]
	[Tooltip("Flanged signal")]
	public float wetMix; // 0x38
	[Tooltip("Max delay in milliseconds")]
	[Range(0.1, 20)]
	public float maxDelayTimeMs; // 0x3C
	[Range(0.01, 20)]
	[Tooltip("LFO frequency in Hz")]
	public float rate; // 0x40
	private float[] m_DelayBuffer; // 0x48
	private int m_WritePos; // 0x50
	private float m_Phase; // 0x54
	private int m_Channels; // 0x58

	// Methods

	// RVA: 0x56D2164 Offset: 0x56D2164 VA: 0x56D2164
	private void InitDelayBuffer(int channels) { }

	// RVA: 0x56D22BC Offset: 0x56D22BC VA: 0x56D22BC Slot: 4
	protected override void OnAudioFilterRead(float[] data, int channels) { }

	// RVA: 0x56D274C Offset: 0x56D274C VA: 0x56D274C
	public void .ctor() { }
}
