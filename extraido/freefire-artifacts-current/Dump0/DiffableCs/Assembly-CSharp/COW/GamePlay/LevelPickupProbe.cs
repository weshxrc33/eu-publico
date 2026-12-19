// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelPickupProbe : LevelObjectWithRootsAndTrigger, FDAJGPHKDCE // TypeDefIndex: 35776
{

	// Fields
	private const float OJHLNODFHJI = 0.035;
	private uint MGNBAOGAKAF; // 0x150
	private uint DMJOPHHCKCB; // 0x154
	private float HEKKGDMGGDF; // 0x158
	private HMGPJFPFGNN MIFNKOCPOPK; // 0x160
	private GameObject GNDFFCPPGIA; // 0x178
	private ResourceID PKENAAJNFJO; // 0x180
	private ResourceID KNKHFHBLNFF; // 0x184
	private VisualInstanceHolder EFNKCIPABBJ; // 0x188
	private bool CPBNJPBFJJP; // 0x190
	[CompilerGenerated]
	private Collider <FNIIINLKLND>k__BackingField; // 0x198

	// Properties
	public uint KDHGIGCDAJA { get; }
	public uint DHKCCJGEEME { get; }
	public HMGPJFPFGNN HFIIACJHPDJ { get; }
	public bool JKBINKPACFN { get; }
	protected override Transform JKBJKAJFIOM { get; }
	public bool MGGJOOBMILN { get; }
	public Collider JJIHKPIGKFK { get; set; }
	public bool DAHBOABJLAI { get; }
	public bool APDDBBOIFFM { get; }

	// Methods

	// RVA: 0x6504990 Offset: 0x6504990 VA: 0x6504990
	public uint get_CurrentHealth() { }

	// RVA: 0x65049F0 Offset: 0x65049F0 VA: 0x65049F0
	public uint get_MaxHealth() { }

	// RVA: 0x6504A50 Offset: 0x6504A50 VA: 0x6504A50
	public HMGPJFPFGNN get_Creator() { }

	// RVA: 0x6504AC4 Offset: 0x6504AC4 VA: 0x6504AC4
	public bool get_IsLocalPickupExhausted() { }

	// RVA: 0x6504B24 Offset: 0x6504B24 VA: 0x6504B24 Slot: 54
	protected override Transform NNMKLHOHPGF() { }

	// RVA: 0x6504B84 Offset: 0x6504B84 VA: 0x6504B84 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6504C0C Offset: 0x6504C0C VA: 0x6504C0C Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6504C6C Offset: 0x6504C6C VA: 0x6504C6C Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6504DB8 Offset: 0x6504DB8 VA: 0x6504DB8
	public void SetMeResourceID(ResourceID MLJDBBLAPNN) { }

	// RVA: 0x6504E18 Offset: 0x6504E18 VA: 0x6504E18
	public void SetLocalPickupExhausted(bool IJNNNAOMMFJ) { }

	// RVA: 0x6504E78 Offset: 0x6504E78 VA: 0x6504E78
	public bool IsInteractionAllowed() { }

	// RVA: 0x6505078 Offset: 0x6505078 VA: 0x6505078
	public bool IsLocalPlayerWithinPanelCloseDistance() { }

	// RVA: 0x6505208 Offset: 0x6505208 VA: 0x6505208
	public bool IsCreatedByLocalPlayer() { }

	// RVA: 0x65053A8 Offset: 0x65053A8 VA: 0x65053A8
	public void OnAdded() { }

	// RVA: 0x6505480 Offset: 0x6505480 VA: 0x6505480 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6505638 Offset: 0x6505638 VA: 0x6505638 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x650648C Offset: 0x650648C VA: 0x650648C Slot: 17
	public override void ReUse() { }

	// RVA: 0x6506558 Offset: 0x6506558 VA: 0x6506558 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x65068B4 Offset: 0x65068B4 VA: 0x65068B4 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6505E54 Offset: 0x6505E54 VA: 0x6505E54
	private void GGIDGNEGEFG() { }

	// RVA: 0x65069F4 Offset: 0x65069F4 VA: 0x65069F4 Slot: 92
	public bool IsVisible() { }

	// RVA: 0x6506A5C Offset: 0x6506A5C VA: 0x6506A5C Slot: 93
	public bool IsStreamerVisible() { }

	// RVA: 0x6505018 Offset: 0x6505018 VA: 0x6505018 Slot: 94
	public bool get_IsDead() { }

	// RVA: 0x6506AC8 Offset: 0x6506AC8 VA: 0x6506AC8 Slot: 95
	public float GetAttackableRadius() { }

	// RVA: 0x6506B30 Offset: 0x6506B30 VA: 0x6506B30 Slot: 96
	public Vector3 GetAttackableCenterWS() { }

	// RVA: 0x6506BAC Offset: 0x6506BAC VA: 0x6506BAC Slot: 97
	public Vector3 GetHitDamagePos() { }

	[CompilerGenerated]
	// RVA: 0x6506C28 Offset: 0x6506C28 VA: 0x6506C28 Slot: 98
	public Collider get_LockedAimingCollider() { }

	[CompilerGenerated]
	// RVA: 0x6506C30 Offset: 0x6506C30 VA: 0x6506C30 Slot: 99
	public void set_LockedAimingCollider(Collider JMBIHKHIHFF) { }

	// RVA: 0x6506C3C Offset: 0x6506C3C VA: 0x6506C3C Slot: 100
	public bool NeedAssit() { }

	// RVA: 0x6506C98 Offset: 0x6506C98 VA: 0x6506C98 Slot: 101
	public bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x6506D10 Offset: 0x6506D10 VA: 0x6506D10 Slot: 102
	public bool IsSameTeamWithPlayerID(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x6506228 Offset: 0x6506228 VA: 0x6506228
	private void GHHADMJOMOC() { }

	// RVA: 0x6506EB8 Offset: 0x6506EB8 VA: 0x6506EB8 Slot: 103
	public bool get_CanBeLockedByAimAssist() { }

	// RVA: 0x6506F14 Offset: 0x6506F14 VA: 0x6506F14 Slot: 104
	public bool get_IsMovableEntity() { }

	// RVA: 0x6506F70 Offset: 0x6506F70 VA: 0x6506F70 Slot: 105
	public bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x6506FE0 Offset: 0x6506FE0 VA: 0x6506FE0 Slot: 106
	public string GetUGCEntityID() { }

	// RVA: 0x6507044 Offset: 0x6507044 VA: 0x6507044 Slot: 107
	public uint GetAttackableID() { }

	// RVA: 0x65070A8 Offset: 0x65070A8 VA: 0x65070A8 Slot: 108
	public JCLCCLCFPOO GetAttackableType() { }

	// RVA: 0x6507104 Offset: 0x6507104 VA: 0x6507104 Slot: 109
	public void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint JIFLHHMFAGE = 0) { }

	// RVA: 0x65073A0 Offset: 0x65073A0 VA: 0x65073A0 Slot: 110
	public void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL) { }

	// RVA: 0x65074E8 Offset: 0x65074E8 VA: 0x65074E8
	public void .ctor() { }

	// RVA: 0x650759C Offset: 0x650759C VA: 0x650759C Slot: 91
	private GameObject COW.GamePlay.IAttackableEntity.get_gameObject() { }

	[CompilerGenerated]
	// RVA: 0x6507600 Offset: 0x6507600 VA: 0x6507600
	private void KPALMICOFAO(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6507608 Offset: 0x6507608 VA: 0x6507608
	public Transform <>iFixBaseProxy_NNMKLHOHPGF() { }

	// RVA: 0x6507610 Offset: 0x6507610 VA: 0x6507610
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x6507618 Offset: 0x6507618 VA: 0x6507618
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6507620 Offset: 0x6507620 VA: 0x6507620
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6507628 Offset: 0x6507628 VA: 0x6507628
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6507630 Offset: 0x6507630 VA: 0x6507630
	public void <>iFixBaseProxy_ReUse() { }

	// RVA: 0x6507638 Offset: 0x6507638 VA: 0x6507638
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6507640 Offset: 0x6507640 VA: 0x6507640
	public bool <>iFixBaseProxy_Recycle() { }
}
