// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal abstract class LevelObjectSpawnedAttackable : LevelObjectSpawned, FDAJGPHKDCE // TypeDefIndex: 35747
{

	// Fields
	[CompilerGenerated]
	private bool <ODIOLAELEAL>k__BackingField; // 0x170
	[CompilerGenerated]
	private Collider <FNIIINLKLND>k__BackingField; // 0x178

	// Properties
	public abstract int CELICJLLOMK { get; }
	public bool MGGJOOBMILN { get; set; }
	public Collider JJIHKPIGKFK { get; set; }
	public virtual bool DAHBOABJLAI { get; }
	public virtual bool APDDBBOIFFM { get; }

	// Methods

	//  Slot: 117
	public abstract int get_MaxHp();

	// RVA: 0x64E8A10 Offset: 0x64E8A10 VA: 0x64E8A10 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x64E8AF8 Offset: 0x64E8AF8 VA: 0x64E8AF8 Slot: 89
	protected override void HCDJEGDFLOK() { }

	// RVA: 0x64E8BA8 Offset: 0x64E8BA8 VA: 0x64E8BA8 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x64E8C14 Offset: 0x64E8C14 VA: 0x64E8C14
	protected void BKKFOFEPAIF() { }

	[CompilerGenerated]
	// RVA: 0x64E8D00 Offset: 0x64E8D00 VA: 0x64E8D00 Slot: 100
	public bool get_IsDead() { }

	[CompilerGenerated]
	// RVA: 0x64E8D08 Offset: 0x64E8D08 VA: 0x64E8D08
	private void ENKNAEGBELH(bool JMBIHKHIHFF) { }

	// RVA: 0x64E8D10 Offset: 0x64E8D10 VA: 0x64E8D10 Slot: 118
	public virtual uint GetAttackableID() { }

	// RVA: 0x64E8D6C Offset: 0x64E8D6C VA: 0x64E8D6C Slot: 119
	public virtual JCLCCLCFPOO GetAttackableType() { }

	// RVA: 0x64E8DC8 Offset: 0x64E8DC8 VA: 0x64E8DC8 Slot: 120
	public virtual float GetAttackableRadius() { }

	// RVA: 0x64E8E28 Offset: 0x64E8E28 VA: 0x64E8E28 Slot: 121
	public virtual Vector3 GetAttackableCenterWS() { }

	// RVA: 0x64E8EA4 Offset: 0x64E8EA4 VA: 0x64E8EA4 Slot: 122
	public virtual Vector3 GetHitDamagePos() { }

	// RVA: 0x64E8F20 Offset: 0x64E8F20 VA: 0x64E8F20 Slot: 123
	public virtual bool CanAssistByUGC(float LLAJHDGCGFD) { }

	[CompilerGenerated]
	// RVA: 0x64E8F94 Offset: 0x64E8F94 VA: 0x64E8F94 Slot: 104
	public Collider get_LockedAimingCollider() { }

	[CompilerGenerated]
	// RVA: 0x64E8F9C Offset: 0x64E8F9C VA: 0x64E8F9C Slot: 105
	public void set_LockedAimingCollider(Collider JMBIHKHIHFF) { }

	// RVA: 0x64E8FA8 Offset: 0x64E8FA8 VA: 0x64E8FA8 Slot: 124
	public virtual bool NeedAssit() { }

	// RVA: 0x64E9004 Offset: 0x64E9004 VA: 0x64E9004 Slot: 125
	public virtual bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x64E9080 Offset: 0x64E9080 VA: 0x64E9080 Slot: 126
	public virtual string GetUGCEntityID() { }

	// RVA: 0x64E90E4 Offset: 0x64E90E4 VA: 0x64E90E4 Slot: 127
	public virtual bool IsSameTeamWithPlayerID(HMGPJFPFGNN IFAFBFBKMDG) { }

	// RVA: 0x64E9238 Offset: 0x64E9238 VA: 0x64E9238
	protected AJMLNEGEPNC ENKCHEGHBDO() { }

	// RVA: 0x64E9320 Offset: 0x64E9320 VA: 0x64E9320 Slot: 128
	public virtual void TakeDamageByVehicle(int PFLFKDEKGKC, HMGPJFPFGNN EBJFCDMDKEM, FIDHDOHBNGM FGIAFHLLFHE, int BDKDICJPFBC) { }

	// RVA: 0x64E9494 Offset: 0x64E9494 VA: 0x64E9494 Slot: 129
	public virtual void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint HNIHHCIFGIP = 0) { }

	// RVA: 0x64E9664 Offset: 0x64E9664 VA: 0x64E9664 Slot: 130
	public virtual void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL) { }

	// RVA: 0x64E96DC Offset: 0x64E96DC VA: 0x64E96DC Slot: 131
	public virtual bool get_CanBeLockedByAimAssist() { }

	// RVA: 0x64E973C Offset: 0x64E973C VA: 0x64E973C Slot: 132
	public virtual bool get_IsMovableEntity() { }

	// RVA: 0x64E9798 Offset: 0x64E9798 VA: 0x64E9798 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x64E98A0 Offset: 0x64E98A0 VA: 0x64E98A0
	protected void .ctor() { }

	// RVA: 0x64E98A4 Offset: 0x64E98A4 VA: 0x64E98A4 Slot: 97
	private GameObject COW.GamePlay.IAttackableEntity.get_gameObject() { }

	// RVA: 0x64E9908 Offset: 0x64E9908 VA: 0x64E9908
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x64E9910 Offset: 0x64E9910 VA: 0x64E9910
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x64E9918 Offset: 0x64E9918 VA: 0x64E9918
	public void <>iFixBaseProxy_HCDJEGDFLOK() { }

	// RVA: 0x64E997C Offset: 0x64E997C VA: 0x64E997C
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}
