// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PreviewAsistant : MonoBehaviour // TypeDefIndex: 13786
{

	// Fields
	public string vfxid; // 0x20
	public List<Animator> m_PlayerAnimatorList; // 0x28
	public List<Animator> m_PlayerIdleAnimatorList; // 0x30
	public AnimationClip IdleAnim; // 0x38
	private float ActionTime; // 0x40
	private float RealTime; // 0x44
	private bool StartIdle; // 0x48

	// Methods

	// RVA: 0x6A20920 Offset: 0x6A20920 VA: 0x6A20920
	public void PlayAnimAudioBackGroundEvt(string voice_resourceid) { }

	// RVA: 0x6A20B00 Offset: 0x6A20B00 VA: 0x6A20B00
	public void PlayAnimAudioLoopBackGroundEvt(string voice_resourceid) { }

	// RVA: 0x6A20CE0 Offset: 0x6A20CE0 VA: 0x6A20CE0
	public void PlayAnimOneShotEvt(string voice_resourceid) { }

	// RVA: 0x6A20E88 Offset: 0x6A20E88 VA: 0x6A20E88
	public void ResumeAudioVolume() { }

	// RVA: 0x6A20F7C Offset: 0x6A20F7C VA: 0x6A20F7C
	public void ReduceAudioVolume(float volumerate) { }

	// RVA: 0x6A21094 Offset: 0x6A21094 VA: 0x6A21094
	public void AnimCGFinish() { }

	// RVA: 0x6A2114C Offset: 0x6A2114C VA: 0x6A2114C
	public void WeaponCGFinish() { }

	// RVA: 0x6A2128C Offset: 0x6A2128C VA: 0x6A2128C
	public void WeaponCgStart() { }

	// RVA: 0x6A213CC Offset: 0x6A213CC VA: 0x6A213CC
	public void AnimationOver() { }

	// RVA: 0x6A21484 Offset: 0x6A21484 VA: 0x6A21484
	public void SetAnimRotateEnable() { }

	// RVA: 0x6A214D8 Offset: 0x6A214D8 VA: 0x6A214D8
	public void AutoDestoryCg() { }

	// RVA: 0x6A2152C Offset: 0x6A2152C VA: 0x6A2152C
	public void PlayVfxEffect(string vfxid) { }

	// RVA: 0x6A217AC Offset: 0x6A217AC VA: 0x6A217AC
	private void Awake() { }

	// RVA: 0x6A21888 Offset: 0x6A21888 VA: 0x6A21888
	private void Update() { }

	// RVA: 0x6A21AA0 Offset: 0x6A21AA0 VA: 0x6A21AA0
	public void StartRecordIdle() { }

	// RVA: 0x6A21B00 Offset: 0x6A21B00 VA: 0x6A21B00
	public void OnDisable() { }

	// RVA: 0x6A21B54 Offset: 0x6A21B54 VA: 0x6A21B54
	public void ResetRecord() { }

	// RVA: 0x6A21930 Offset: 0x6A21930 VA: 0x6A21930
	private void UpdatePlayerAnimator() { }

	// RVA: 0x6A21BB0 Offset: 0x6A21BB0 VA: 0x6A21BB0
	public void .ctor() { }
}
