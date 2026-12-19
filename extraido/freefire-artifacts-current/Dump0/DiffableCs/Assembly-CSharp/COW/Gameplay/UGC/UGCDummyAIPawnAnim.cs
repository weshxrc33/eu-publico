// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCDummyAIPawnAnim : NetworkAIPawnAnimBaseComponent // TypeDefIndex: 32895
{

	// Fields
	private Animation mAnimation; // 0x38

	// Properties
	public override Animation Animation { get; }

	// Methods

	// RVA: 0x5796B14 Offset: 0x5796B14 VA: 0x5796B14 Slot: 5
	public override Animation get_Animation() { }

	// RVA: 0x5796B74 Offset: 0x5796B74 VA: 0x5796B74 Slot: 4
	public override void Init(NetworkAIPawn owner, Animation animCopy, Animator animator) { }

	// RVA: 0x5796D34 Offset: 0x5796D34 VA: 0x5796D34 Slot: 16
	public override void UpdateAnimSpeed(float s) { }

	// RVA: 0x5796DA4 Offset: 0x5796DA4 VA: 0x5796DA4 Slot: 7
	public override void PlayAttack() { }

	// RVA: 0x5796E00 Offset: 0x5796E00 VA: 0x5796E00 Slot: 8
	public override void PlayHitfly() { }

	// RVA: 0x5796E5C Offset: 0x5796E5C VA: 0x5796E5C Slot: 9
	public override void StopHitfly(bool isDead) { }

	// RVA: 0x5796EC0 Offset: 0x5796EC0 VA: 0x5796EC0 Slot: 10
	public override void Dead(bool isHeadShot, bool isByVehicle) { }

	// RVA: 0x5796F38 Offset: 0x5796F38 VA: 0x5796F38 Slot: 13
	public override void SetSpeed(float speed) { }

	// RVA: 0x5796FA8 Offset: 0x5796FA8 VA: 0x5796FA8 Slot: 14
	public override bool PlaySkillAnim(HFNHHJILEMM skillType, HNKALMBMGOK phaseType, float phaseDuration, float loopAnimSpeed, bool isRandomAnimInList) { }

	// RVA: 0x5797048 Offset: 0x5797048 VA: 0x5797048 Slot: 11
	public override void ChangeToKnockdownBev(bool isInit) { }

	// RVA: 0x57970AC Offset: 0x57970AC VA: 0x57970AC Slot: 12
	public override void EnableKnockdownRefCollider(bool enable) { }

	// RVA: 0x5797110 Offset: 0x5797110 VA: 0x5797110
	public void .ctor() { }

	// RVA: 0x5797118 Offset: 0x5797118 VA: 0x5797118
	public Animation <>iFixBaseProxy_get_Animation() { }

	// RVA: 0x5797120 Offset: 0x5797120 VA: 0x5797120
	public void <>iFixBaseProxy_UpdateAnimSpeed(float P0) { }

	// RVA: 0x5797128 Offset: 0x5797128 VA: 0x5797128
	public void <>iFixBaseProxy_PlayAttack() { }

	// RVA: 0x5797130 Offset: 0x5797130 VA: 0x5797130
	public void <>iFixBaseProxy_PlayHitfly() { }

	// RVA: 0x5797138 Offset: 0x5797138 VA: 0x5797138
	public void <>iFixBaseProxy_StopHitfly(bool P0) { }
}
