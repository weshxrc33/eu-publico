// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelDynamicColliderAttackScript : MonoBehaviour, FDAJGPHKDCE // TypeDefIndex: 36357
{

	// Fields
	private LevelDynamicCollider ODPDGKHAACP; // 0x20
	private bool AEPALDBECFK; // 0x28
	[CompilerGenerated]
	private Collider <FNIIINLKLND>k__BackingField; // 0x30

	// Properties
	public Vector3 LHLEJEDBFPB { get; set; }
	public Quaternion BMAMOGIHJAI { get; set; }
	public bool MGGJOOBMILN { get; set; }
	public Collider JJIHKPIGKFK { get; set; }
	public bool DAHBOABJLAI { get; }
	public bool APDDBBOIFFM { get; }

	// Methods

	// RVA: 0x6713B4C Offset: 0x6713B4C VA: 0x6713B4C Slot: 4
	public Vector3 get_Position() { }

	// RVA: 0x6713C5C Offset: 0x6713C5C VA: 0x6713C5C
	public void set_Position(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x6713D78 Offset: 0x6713D78 VA: 0x6713D78 Slot: 5
	public Quaternion get_Rotation() { }

	// RVA: 0x6713E88 Offset: 0x6713E88 VA: 0x6713E88
	public void set_Rotation(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x6713FB0 Offset: 0x6713FB0 VA: 0x6713FB0 Slot: 9
	public bool get_IsDead() { }

	// RVA: 0x6714010 Offset: 0x6714010 VA: 0x6714010
	public void set_IsDead(bool JMBIHKHIHFF) { }

	// RVA: 0x6714168 Offset: 0x6714168 VA: 0x6714168
	public void Create(LevelDynamicCollider APLOHOJKLAG) { }

	// RVA: 0x6714438 Offset: 0x6714438 VA: 0x6714438 Slot: 11
	public Vector3 GetAttackableCenterWS() { }

	// RVA: 0x6714548 Offset: 0x6714548 VA: 0x6714548 Slot: 10
	public float GetAttackableRadius() { }

	// RVA: 0x67145B0 Offset: 0x67145B0 VA: 0x67145B0 Slot: 12
	public Vector3 GetHitDamagePos() { }

	// RVA: 0x67146C0 Offset: 0x67146C0 VA: 0x67146C0 Slot: 15
	public bool NeedAssit() { }

	// RVA: 0x671471C Offset: 0x671471C VA: 0x671471C Slot: 16
	public bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x6714798 Offset: 0x6714798 VA: 0x6714798 Slot: 17
	public bool IsSameTeamWithPlayerID(HMGPJFPFGNN IFAFBFBKMDG) { }

	[CompilerGenerated]
	// RVA: 0x671480C Offset: 0x671480C VA: 0x671480C Slot: 13
	public Collider get_LockedAimingCollider() { }

	[CompilerGenerated]
	// RVA: 0x6714814 Offset: 0x6714814 VA: 0x6714814 Slot: 14
	public void set_LockedAimingCollider(Collider JMBIHKHIHFF) { }

	// RVA: 0x671481C Offset: 0x671481C VA: 0x671481C Slot: 7
	public bool IsVisible() { }

	// RVA: 0x6714948 Offset: 0x6714948 VA: 0x6714948 Slot: 8
	public bool IsStreamerVisible() { }

	// RVA: 0x67149A8 Offset: 0x67149A8 VA: 0x67149A8
	private void Awake() { }

	// RVA: 0x6714A84 Offset: 0x6714A84 VA: 0x6714A84
	private void OnDestroy() { }

	// RVA: 0x671408C Offset: 0x671408C VA: 0x671408C
	protected void AILGPMDCNJA() { }

	// RVA: 0x6714B38 Offset: 0x6714B38 VA: 0x6714B38 Slot: 18
	public bool get_CanBeLockedByAimAssist() { }

	// RVA: 0x6714B98 Offset: 0x6714B98 VA: 0x6714B98 Slot: 19
	public bool get_IsMovableEntity() { }

	// RVA: 0x6714BF8 Offset: 0x6714BF8 VA: 0x6714BF8 Slot: 20
	public bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x6714C6C Offset: 0x6714C6C VA: 0x6714C6C Slot: 21
	public string GetUGCEntityID() { }

	// RVA: 0x6714D64 Offset: 0x6714D64 VA: 0x6714D64 Slot: 24
	public void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint JIFLHHMFAGE = 0) { }

	// RVA: 0x6714FE0 Offset: 0x6714FE0 VA: 0x6714FE0 Slot: 25
	public void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL) { }

	// RVA: 0x6715058 Offset: 0x6715058 VA: 0x6715058 Slot: 22
	public uint GetAttackableID() { }

	// RVA: 0x6715134 Offset: 0x6715134 VA: 0x6715134 Slot: 23
	public JCLCCLCFPOO GetAttackableType() { }

	// RVA: 0x6715190 Offset: 0x6715190 VA: 0x6715190
	public void .ctor() { }

	// RVA: 0x6715198 Offset: 0x6715198 VA: 0x6715198 Slot: 6
	private GameObject COW.GamePlay.IAttackableEntity.get_gameObject() { }
}
