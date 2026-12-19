// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class IceWall : AttackableEntity // TypeDefIndex: 35316
{

	// Fields
	private CBECCNGLGEJ DOOJIEOIBAO; // 0x88
	private LevelIceWall BCALHBPHEHE; // 0x90
	private uint ICIJHFFNOBP; // 0x98
	private int CFCDPFJCMNH; // 0x9C

	// Properties
	public CBECCNGLGEJ CBECCNGLGEJ { get; }
	public LevelIceWall EDKLPGCIJDG { get; }
	public int NBKBEEOKPGM { get; }
	public override bool APDDBBOIFFM { get; }

	// Methods

	// RVA: 0x621946C Offset: 0x621946C VA: 0x621946C
	public CBECCNGLGEJ get_LevelIceWallWrapper() { }

	// RVA: 0x62194CC Offset: 0x62194CC VA: 0x62194CC
	public LevelIceWall get_LevelIceWall() { }

	// RVA: 0x6219524 Offset: 0x6219524 VA: 0x6219524 Slot: 74
	public override uint GetAttackableID() { }

	// RVA: 0x6219584 Offset: 0x6219584 VA: 0x6219584 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x62195E0 Offset: 0x62195E0 VA: 0x62195E0
	public int get_IceWallHP() { }

	// RVA: 0x62196B8 Offset: 0x62196B8 VA: 0x62196B8
	internal void BNADPKBHBPA(LevelIceWall JBBEPFKAKEB, CBECCNGLGEJ IOLHFCFKPAC, bool JKAPLEOHNPM, int GILDJJIMDGB) { }

	// RVA: 0x6219784 Offset: 0x6219784 VA: 0x6219784
	public bool IsIceWallEquipment() { }

	// RVA: 0x621984C Offset: 0x621984C VA: 0x621984C
	public bool IsIceWallEquipmentPenetrationBlocked() { }

	// RVA: 0x6219918 Offset: 0x6219918 VA: 0x6219918
	public bool IsIceWallEquipmentVehicleDamageBlocked() { }

	// RVA: 0x62199E4 Offset: 0x62199E4 VA: 0x62199E4
	public void TakeDamageByVehicle(int PFLFKDEKGKC, HMGPJFPFGNN EBJFCDMDKEM, FIDHDOHBNGM FGIAFHLLFHE, int BDKDICJPFBC) { }

	// RVA: 0x6219B90 Offset: 0x6219B90 VA: 0x6219B90 Slot: 68
	public override void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint HNIHHCIFGIP = 0) { }

	// RVA: 0x621A298 Offset: 0x621A298 VA: 0x621A298 Slot: 77
	public override bool get_IsMovableEntity() { }

	// RVA: 0x621A2F4 Offset: 0x621A2F4 VA: 0x621A2F4
	public void .ctor() { }

	// RVA: 0x621A2FC Offset: 0x621A2FC VA: 0x621A2FC
	public uint <>iFixBaseProxy_GetAttackableID() { }

	// RVA: 0x621A304 Offset: 0x621A304 VA: 0x621A304
	public void <>iFixBaseProxy_TakeDamage(AIKKFGIADLN P0, EMCCNFPLHJJ P1, List<float> P2, uint P3) { }

	// RVA: 0x621A30C Offset: 0x621A30C VA: 0x621A30C
	public bool <>iFixBaseProxy_get_IsMovableEntity() { }
}
