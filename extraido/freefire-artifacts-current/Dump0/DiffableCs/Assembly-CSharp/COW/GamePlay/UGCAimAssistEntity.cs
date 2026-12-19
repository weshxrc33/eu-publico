// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class UGCAimAssistEntity : MonoBehaviour, FDAJGPHKDCE // TypeDefIndex: 37762
{

	// Fields
	private UGCAimAssistEntityRepItem PKCIJDONAIC; // 0x20
	private Transform KFMALCDPMCB; // 0x28
	private bool AEPALDBECFK; // 0x30
	[CompilerGenerated]
	private Collider <FNIIINLKLND>k__BackingField; // 0x38

	// Properties
	public Vector3 LHLEJEDBFPB { get; set; }
	public Quaternion BMAMOGIHJAI { get; set; }
	public bool MGGJOOBMILN { get; set; }
	public Collider JJIHKPIGKFK { get; set; }
	public virtual bool DAHBOABJLAI { get; }
	public virtual bool APDDBBOIFFM { get; }

	// Methods

	// RVA: 0x6D4F0A4 Offset: 0x6D4F0A4 VA: 0x6D4F0A4 Slot: 4
	public Vector3 get_Position() { }

	// RVA: 0x6D4F1B4 Offset: 0x6D4F1B4 VA: 0x6D4F1B4
	public void set_Position(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6D4F2D0 Offset: 0x6D4F2D0 VA: 0x6D4F2D0 Slot: 5
	public Quaternion get_Rotation() { }

	// RVA: 0x6D4F3E0 Offset: 0x6D4F3E0 VA: 0x6D4F3E0
	public void set_Rotation(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x6D4F508 Offset: 0x6D4F508 VA: 0x6D4F508 Slot: 9
	public bool get_IsDead() { }

	// RVA: 0x6D4F568 Offset: 0x6D4F568 VA: 0x6D4F568
	public void set_IsDead(bool JMBIHKHIHFF) { }

	// RVA: 0x6D4F5F8 Offset: 0x6D4F5F8 VA: 0x6D4F5F8 Slot: 26
	public virtual Vector3 GetAttackableCenterWS() { }

	// RVA: 0x6D4F6F0 Offset: 0x6D4F6F0 VA: 0x6D4F6F0 Slot: 27
	public virtual float GetAttackableRadius() { }

	// RVA: 0x6D4F758 Offset: 0x6D4F758 VA: 0x6D4F758 Slot: 28
	public virtual Vector3 GetHitDamagePos() { }

	// RVA: 0x6D4F7C0 Offset: 0x6D4F7C0 VA: 0x6D4F7C0 Slot: 29
	public virtual bool NeedAssit() { }

	// RVA: 0x6D4F820 Offset: 0x6D4F820 VA: 0x6D4F820 Slot: 30
	public virtual bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x6D4F89C Offset: 0x6D4F89C VA: 0x6D4F89C Slot: 31
	public virtual bool IsSameTeamWithPlayerID(HMGPJFPFGNN IFAFBFBKMDG) { }

	[CompilerGenerated]
	// RVA: 0x6D4F924 Offset: 0x6D4F924 VA: 0x6D4F924 Slot: 13
	public Collider get_LockedAimingCollider() { }

	[CompilerGenerated]
	// RVA: 0x6D4F92C Offset: 0x6D4F92C VA: 0x6D4F92C Slot: 14
	public void set_LockedAimingCollider(Collider JMBIHKHIHFF) { }

	// RVA: 0x6D4F934 Offset: 0x6D4F934 VA: 0x6D4F934 Slot: 32
	public virtual bool IsVisible() { }

	// RVA: 0x6D4FA60 Offset: 0x6D4FA60 VA: 0x6D4FA60 Slot: 33
	public virtual bool IsStreamerVisible() { }

	// RVA: 0x6D4FAC0 Offset: 0x6D4FAC0 VA: 0x6D4FAC0
	public void AddExtraScript() { }

	[IDTag(0)]
	// RVA: 0x6D4FD70 Offset: 0x6D4FD70 VA: 0x6D4FD70
	public void CreateUGC(BaseLevelObject APLOHOJKLAG) { }

	[IDTag(1)]
	// RVA: 0x6D4FF40 Offset: 0x6D4FF40 VA: 0x6D4FF40
	public void CreateUGC(PBJNFPCLIJA APLOHOJKLAG) { }

	// RVA: 0x6D5013C Offset: 0x6D5013C VA: 0x6D5013C
	private void Awake() { }

	// RVA: 0x6D50220 Offset: 0x6D50220 VA: 0x6D50220
	private void OnDestroy() { }

	// RVA: 0x6D502E8 Offset: 0x6D502E8 VA: 0x6D502E8 Slot: 34
	protected virtual void AILGPMDCNJA() { }

	// RVA: 0x6D503C4 Offset: 0x6D503C4 VA: 0x6D503C4 Slot: 35
	public virtual bool get_CanBeLockedByAimAssist() { }

	// RVA: 0x6D50424 Offset: 0x6D50424 VA: 0x6D50424 Slot: 36
	public virtual bool get_IsMovableEntity() { }

	// RVA: 0x6D50484 Offset: 0x6D50484 VA: 0x6D50484 Slot: 37
	public virtual bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x6D50524 Offset: 0x6D50524 VA: 0x6D50524 Slot: 38
	public virtual string GetUGCEntityID() { }

	// RVA: 0x6D505CC Offset: 0x6D505CC VA: 0x6D505CC Slot: 39
	public virtual void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint JIFLHHMFAGE = 0) { }

	// RVA: 0x6D50660 Offset: 0x6D50660 VA: 0x6D50660 Slot: 40
	public virtual void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL) { }

	// RVA: 0x6D506D8 Offset: 0x6D506D8 VA: 0x6D506D8 Slot: 41
	public virtual uint GetAttackableID() { }

	// RVA: 0x6D50734 Offset: 0x6D50734 VA: 0x6D50734 Slot: 42
	public virtual JCLCCLCFPOO GetAttackableType() { }

	// RVA: 0x6D50790 Offset: 0x6D50790 VA: 0x6D50790
	public void .ctor() { }

	// RVA: 0x6D50798 Offset: 0x6D50798 VA: 0x6D50798 Slot: 6
	private GameObject COW.GamePlay.IAttackableEntity.get_gameObject() { }
}
