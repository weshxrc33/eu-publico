// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal abstract class AttackableBaseLevelObject : BaseLevelObject, FDAJGPHKDCE // TypeDefIndex: 34183
{

	// Fields
	private bool AEPALDBECFK; // 0x138
	[CompilerGenerated]
	private Collider <FNIIINLKLND>k__BackingField; // 0x140

	// Properties
	public bool MGGJOOBMILN { get; set; }
	public Collider JJIHKPIGKFK { get; set; }
	public virtual bool DAHBOABJLAI { get; }
	public virtual bool APDDBBOIFFM { get; }

	// Methods

	// RVA: 0x5DE68A4 Offset: 0x5DE68A4 VA: 0x5DE68A4 Slot: 94
	public bool get_IsDead() { }

	// RVA: 0x5DE6904 Offset: 0x5DE6904 VA: 0x5DE6904
	public void set_IsDead(bool JMBIHKHIHFF) { }

	// RVA: 0x5DE698C Offset: 0x5DE698C VA: 0x5DE698C Slot: 111
	public virtual Vector3 GetAttackableCenterWS() { }

	// RVA: 0x5DE6A08 Offset: 0x5DE6A08 VA: 0x5DE6A08 Slot: 112
	public virtual float GetAttackableRadius() { }

	// RVA: 0x5DE6A70 Offset: 0x5DE6A70 VA: 0x5DE6A70 Slot: 113
	public virtual Vector3 GetHitDamagePos() { }

	// RVA: 0x5DE6AEC Offset: 0x5DE6AEC VA: 0x5DE6AEC Slot: 114
	public virtual bool NeedAssit() { }

	// RVA: 0x5DE6B48 Offset: 0x5DE6B48 VA: 0x5DE6B48 Slot: 115
	public virtual bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5DE6BC4 Offset: 0x5DE6BC4 VA: 0x5DE6BC4 Slot: 116
	public virtual string GetUGCEntityID() { }

	// RVA: 0x5DE6C28 Offset: 0x5DE6C28 VA: 0x5DE6C28 Slot: 117
	public virtual bool IsSameTeamWithPlayerID(HMGPJFPFGNN IFAFBFBKMDG) { }

	[CompilerGenerated]
	// RVA: 0x5DE6C9C Offset: 0x5DE6C9C VA: 0x5DE6C9C Slot: 98
	public Collider get_LockedAimingCollider() { }

	[CompilerGenerated]
	// RVA: 0x5DE6CA4 Offset: 0x5DE6CA4 VA: 0x5DE6CA4 Slot: 99
	public void set_LockedAimingCollider(Collider JMBIHKHIHFF) { }

	// RVA: 0x5DE6CB0 Offset: 0x5DE6CB0 VA: 0x5DE6CB0 Slot: 118
	public virtual void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint JIFLHHMFAGE = 0) { }

	// RVA: 0x5DE6D44 Offset: 0x5DE6D44 VA: 0x5DE6D44 Slot: 119
	public virtual void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL) { }

	// RVA: 0x5DE6DBC Offset: 0x5DE6DBC VA: 0x5DE6DBC Slot: 120
	public virtual bool IsVisible() { }

	// RVA: 0x5DE6EE8 Offset: 0x5DE6EE8 VA: 0x5DE6EE8 Slot: 121
	public virtual bool IsStreamerVisible() { }

	// RVA: 0x5DE6F48 Offset: 0x5DE6F48 VA: 0x5DE6F48 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x5DE7030 Offset: 0x5DE7030 VA: 0x5DE7030 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x5DE7104 Offset: 0x5DE7104 VA: 0x5DE7104 Slot: 122
	protected virtual void AILGPMDCNJA() { }

	// RVA: 0x5DE71D8 Offset: 0x5DE71D8 VA: 0x5DE71D8 Slot: 123
	public virtual uint GetAttackableID() { }

	// RVA: 0x5DE7234 Offset: 0x5DE7234 VA: 0x5DE7234 Slot: 124
	public virtual JCLCCLCFPOO GetAttackableType() { }

	// RVA: 0x5DE7290 Offset: 0x5DE7290 VA: 0x5DE7290 Slot: 125
	public virtual bool get_CanBeLockedByAimAssist() { }

	// RVA: 0x5DE72F0 Offset: 0x5DE72F0 VA: 0x5DE72F0 Slot: 126
	public virtual bool get_IsMovableEntity() { }

	// RVA: 0x5DE7350 Offset: 0x5DE7350 VA: 0x5DE7350 Slot: 127
	public virtual bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x5DE73C4 Offset: 0x5DE73C4 VA: 0x5DE73C4
	protected void .ctor() { }

	// RVA: 0x5DE73CC Offset: 0x5DE73CC VA: 0x5DE73CC Slot: 91
	private GameObject COW.GamePlay.IAttackableEntity.get_gameObject() { }

	// RVA: 0x5DE7430 Offset: 0x5DE7430 VA: 0x5DE7430
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x5DE7438 Offset: 0x5DE7438 VA: 0x5DE7438
	public void <>iFixBaseProxy_OnOnDestroy() { }
}
