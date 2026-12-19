// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal abstract class AttackableEntity : COWReplicationEntity, FDAJGPHKDCE // TypeDefIndex: 34185
{

	// Fields
	private bool AEPALDBECFK; // 0x7C
	[CompilerGenerated]
	private Collider <FNIIINLKLND>k__BackingField; // 0x80

	// Properties
	public bool MGGJOOBMILN { get; set; }
	public Collider JJIHKPIGKFK { get; set; }
	public virtual bool DAHBOABJLAI { get; }
	public virtual bool APDDBBOIFFM { get; }

	// Methods

	// RVA: 0x5DE7440 Offset: 0x5DE7440 VA: 0x5DE7440 Slot: 45
	public bool get_IsDead() { }

	// RVA: 0x5DE7498 Offset: 0x5DE7498 VA: 0x5DE7498
	public void set_IsDead(bool JMBIHKHIHFF) { }

	// RVA: 0x5DE7520 Offset: 0x5DE7520 VA: 0x5DE7520 Slot: 62
	public virtual Vector3 GetAttackableCenterWS() { }

	// RVA: 0x5DE7594 Offset: 0x5DE7594 VA: 0x5DE7594 Slot: 63
	public virtual float GetAttackableRadius() { }

	// RVA: 0x5DE75FC Offset: 0x5DE75FC VA: 0x5DE75FC Slot: 64
	public virtual Vector3 GetHitDamagePos() { }

	// RVA: 0x5DE7678 Offset: 0x5DE7678 VA: 0x5DE7678 Slot: 65
	public virtual bool NeedAssit() { }

	// RVA: 0x5DE76D4 Offset: 0x5DE76D4 VA: 0x5DE76D4 Slot: 66
	public virtual bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5DE7748 Offset: 0x5DE7748 VA: 0x5DE7748 Slot: 67
	public virtual bool IsSameTeamWithPlayerID(HMGPJFPFGNN IFAFBFBKMDG) { }

	[CompilerGenerated]
	// RVA: 0x5DE77B4 Offset: 0x5DE77B4 VA: 0x5DE77B4 Slot: 49
	public Collider get_LockedAimingCollider() { }

	[CompilerGenerated]
	// RVA: 0x5DE77BC Offset: 0x5DE77BC VA: 0x5DE77BC Slot: 50
	public void set_LockedAimingCollider(Collider JMBIHKHIHFF) { }

	// RVA: 0x5DE77C4 Offset: 0x5DE77C4 VA: 0x5DE77C4 Slot: 68
	public virtual void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint JIFLHHMFAGE = 0) { }

	// RVA: 0x5DE7858 Offset: 0x5DE7858 VA: 0x5DE7858 Slot: 69
	public virtual void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL) { }

	// RVA: 0x5DE78D0 Offset: 0x5DE78D0 VA: 0x5DE78D0 Slot: 70
	public virtual bool IsVisible() { }

	// RVA: 0x5DE79F4 Offset: 0x5DE79F4 VA: 0x5DE79F4 Slot: 71
	public virtual bool IsStreamerVisible() { }

	// RVA: 0x5DE7A4C Offset: 0x5DE7A4C VA: 0x5DE7A4C Slot: 20
	protected override void OnStart() { }

	// RVA: 0x5DE7B34 Offset: 0x5DE7B34 VA: 0x5DE7B34 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x5DE7C08 Offset: 0x5DE7C08 VA: 0x5DE7C08 Slot: 72
	protected virtual void OnDead() { }

	// RVA: 0x5DE7CDC Offset: 0x5DE7CDC VA: 0x5DE7CDC Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x5DE7D9C Offset: 0x5DE7D9C VA: 0x5DE7D9C Slot: 73
	public virtual string GetUGCEntityID() { }

	// RVA: 0x5DE7F00 Offset: 0x5DE7F00 VA: 0x5DE7F00 Slot: 74
	public virtual uint GetAttackableID() { }

	// RVA: 0x5DE7F54 Offset: 0x5DE7F54 VA: 0x5DE7F54 Slot: 75
	public virtual JCLCCLCFPOO GetAttackableType() { }

	// RVA: 0x5DE7FB0 Offset: 0x5DE7FB0 VA: 0x5DE7FB0 Slot: 76
	public virtual bool get_CanBeLockedByAimAssist() { }

	// RVA: 0x5DE8010 Offset: 0x5DE8010 VA: 0x5DE8010 Slot: 77
	public virtual bool get_IsMovableEntity() { }

	// RVA: 0x5DE8070 Offset: 0x5DE8070 VA: 0x5DE8070 Slot: 78
	public virtual bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x5DE80E4 Offset: 0x5DE80E4 VA: 0x5DE80E4
	protected void .ctor() { }

	// RVA: 0x5DE80F4 Offset: 0x5DE80F4 VA: 0x5DE80F4 Slot: 42
	private GameObject COW.GamePlay.IAttackableEntity.get_gameObject() { }

	// RVA: 0x5DE8158 Offset: 0x5DE8158 VA: 0x5DE8158
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x5DE8160 Offset: 0x5DE8160 VA: 0x5DE8160
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x5DE8168 Offset: 0x5DE8168 VA: 0x5DE8168
	public void <>iFixBaseProxy_OnStart() { }
}
