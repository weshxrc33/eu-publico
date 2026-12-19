// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UISoundEffectComponent : MonoBehaviour // TypeDefIndex: 27844
{

	// Fields
	public string AnimationSound; // 0x20
	public string SoundOnStart; // 0x28
	public string SoundOnEnable; // 0x30
	public string SoundOnClose; // 0x38
	public EAudioMixerSnapshotType SnapshotOnOpen; // 0x40
	public bool CustomSoundForEnable; // 0x44
	public EUIAudioSubBusType CustomBusName; // 0x48
	[FormerlySerializedAs("BypassAudioMixerOnEnable")]
	public bool SkipAudioMixer; // 0x4C
	private bool m_IsNeedInit; // 0x4D
	private bool m_IsOnEnable; // 0x4E
	private bool m_IsOnEnableExcuted; // 0x4F

	// Methods

	// RVA: 0x4FAFF5C Offset: 0x4FAFF5C VA: 0x4FAFF5C
	private void Start() { }

	// RVA: 0x4FB00B8 Offset: 0x4FB00B8 VA: 0x4FB00B8
	private void Update() { }

	// RVA: 0x4FB03DC Offset: 0x4FB03DC VA: 0x4FB03DC
	private void OnEnable() { }

	// RVA: 0x4FB0174 Offset: 0x4FB0174 VA: 0x4FB0174
	private void HandOnEnable() { }

	// RVA: 0x4FB049C Offset: 0x4FB049C VA: 0x4FB049C
	public void PlayAnimationSound() { }

	// RVA: 0x4FB05F8 Offset: 0x4FB05F8 VA: 0x4FB05F8
	private void OnDisable() { }

	// RVA: 0x4FB06AC Offset: 0x4FB06AC VA: 0x4FB06AC
	private void OnDestroy() { }

	// RVA: 0x4FB0808 Offset: 0x4FB0808 VA: 0x4FB0808
	public void .ctor() { }
}
