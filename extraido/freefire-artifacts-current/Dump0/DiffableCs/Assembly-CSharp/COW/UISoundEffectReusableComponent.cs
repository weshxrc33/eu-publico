// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UISoundEffectReusableComponent : MonoBehaviour // TypeDefIndex: 27845
{

	// Fields
	public string AnimationSound; // 0x20
	public string SoundOnOpen; // 0x28
	public string SoundOnEnable; // 0x30
	public string SoundOnClose; // 0x38
	public bool OpenAtEnableAndCloseAtDisable; // 0x40
	public EAudioMixerSnapshotType SnapshotOnOpen; // 0x44
	public bool CustomSoundForEnable; // 0x48
	public EUIAudioSubBusType CustomBusName; // 0x4C
	private bool m_IsNeedInit; // 0x50
	private bool m_IsOnEnable; // 0x51
	private bool m_IsOnEnableExcuted; // 0x52

	// Methods

	// RVA: 0x4FB08B4 Offset: 0x4FB08B4 VA: 0x4FB08B4
	private void PlaySoundOnOpen() { }

	// RVA: 0x4FB0A10 Offset: 0x4FB0A10 VA: 0x4FB0A10
	private void PlaySoundOnClose() { }

	// RVA: 0x4FB0B6C Offset: 0x4FB0B6C VA: 0x4FB0B6C
	private void Start() { }

	// RVA: 0x4FB0BE0 Offset: 0x4FB0BE0 VA: 0x4FB0BE0
	private void Update() { }

	// RVA: 0x4FB0F04 Offset: 0x4FB0F04 VA: 0x4FB0F04
	private void OnEnable() { }

	// RVA: 0x4FB0C9C Offset: 0x4FB0C9C VA: 0x4FB0C9C
	private void HandOnEnable() { }

	// RVA: 0x4FB0FD8 Offset: 0x4FB0FD8 VA: 0x4FB0FD8
	public void PlayAnimationSound() { }

	// RVA: 0x4FB1134 Offset: 0x4FB1134 VA: 0x4FB1134
	private void OnDisable() { }

	// RVA: 0x4FB11FC Offset: 0x4FB11FC VA: 0x4FB11FC
	private void OnDestroy() { }

	// RVA: 0x4FB1270 Offset: 0x4FB1270 VA: 0x4FB1270
	public void .ctor() { }
}
