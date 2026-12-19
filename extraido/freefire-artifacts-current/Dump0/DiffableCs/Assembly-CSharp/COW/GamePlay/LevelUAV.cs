// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelUAV : AttackableEntity, IEventContext // TypeDefIndex: 35941
{

	// Fields
	protected uint AILBGIAMODD; // 0x88
	protected LevelUAV.FNIOKOCMLBN IDAGHNBHDMD; // 0x90
	public uint UAV_ID; // 0x98
	public string m_ModelResID; // 0xA0
	private uint APPGCCBBEIG; // 0xA8
	public GameObject m_ModelObject; // 0xB0
	public Animation m_Animation; // 0xB8
	private bool OOLHMCGPDMH; // 0xC0
	public HMGPJFPFGNN m_OwnerID; // 0xC8
	public uint m_UAVItemID; // 0xE0
	public GameObject VFXRoot; // 0xE8
	public const string IdleAnimName = "Idle";
	public const string FlyAnimName = "Fly_F";
	public const string ANIM_SPEED_PARAM = "Speed";
	public EFPPNBLNFOB m_IconStyle; // 0xF0
	public float m_Radius; // 0xF4
	private bool JPIALFKNKBF; // 0xF8
	public KJAOJHPDDDP m_VisualType; // 0xFC
	private const float MJOHBBMDHIC = 18;
	private float MAEAJJEPFGP; // 0x100
	public Vector3 m_TargetDirection; // 0x104
	private string LNCOGHDLPCG; // 0x110
	private uint BKEEGFAEKCM; // 0x118
	private uint NKKLDDMIHAJ; // 0x11C
	private uint NGIBEPOGINF; // 0x120
	private uint HMHACBJBEGF; // 0x124
	private uint MMBFCFPHCDC; // 0x128
	private GameObject MJPMLDMLMLD; // 0x130
	private ResourceID AEEIJFCEJBB; // 0x138
	private ResourceID IBBDCDKPOGB; // 0x13C
	private uint FABGAPJHPKI; // 0x140
	private const float BNLENBEPFDL = 2.5;
	private const float FHIJPNPCGFN = 2.5;
	private bool EHJFMEOIOPK; // 0x144
	private uint PKNKGMGCIBG; // 0x148
	private float GIGLOKPGNGO; // 0x14C
	private GameObject LNNJELAMDFG; // 0x150
	private VisualInstanceHolder FEPGAKBJGLE; // 0x158
	private uint OCNGNHLCDFA; // 0x160

	// Properties
	public KJAOJHPDDDP IIHFLLHCLAH { get; }

	// Methods

	// RVA: 0x65BDD78 Offset: 0x65BDD78 VA: 0x65BDD78
	public void ResetLastValidTickCount() { }

	// RVA: 0x65BDDD8 Offset: 0x65BDDD8 VA: 0x65BDDD8
	public KJAOJHPDDDP get_VisualType() { }

	// RVA: 0x65BDE38 Offset: 0x65BDE38 VA: 0x65BDE38
	public void Init(uint NLGPNKFLPLE, uint ABNKBCKCHLD = 0, uint CHKNJEHEIIM = 0, byte NELJGJNKACE = 0, float MDDFLHGBIDI = 0, uint BIFOPFKNOMF = 0, uint BBHIPEEDCKG = 0, uint KPILCAJCCPL = 0, uint MKOLKMHOIFN = 0) { }

	// RVA: 0x65BEE80 Offset: 0x65BEE80 VA: 0x65BEE80
	public static bool IsTreasuryUAV(KJAOJHPDDDP MKOLKMHOIFN) { }

	// RVA: 0x65BEEE0 Offset: 0x65BEEE0 VA: 0x65BEEE0
	private void FEDOGHCBMLI(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x65BF048 Offset: 0x65BF048 VA: 0x65BF048
	private void CJAELGMPOBJ(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x65BE32C Offset: 0x65BE32C VA: 0x65BE32C
	private void BCHIFAHIAMB(KJAOJHPDDDP MKOLKMHOIFN) { }

	// RVA: 0x65BF318 Offset: 0x65BF318 VA: 0x65BF318
	private void KOIBAFMOKOI(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x65BF5B0 Offset: 0x65BF5B0 VA: 0x65BF5B0
	public void PushSyncState(Vector3 DDJNJHKNOED, uint OPDKCEKJAFJ) { }

	// RVA: 0x65BF7B0 Offset: 0x65BF7B0 VA: 0x65BF7B0
	public void OnHealUavSyncState(Vector3 DDJNJHKNOED, uint OPDKCEKJAFJ) { }

	// RVA: 0x65BFCD0 Offset: 0x65BFCD0 VA: 0x65BFCD0
	public void SyncInvincibleState(bool PIDKOOEAEHD) { }

	// RVA: 0x65BFDA8 Offset: 0x65BFDA8 VA: 0x65BFDA8 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x65C067C Offset: 0x65C067C VA: 0x65C067C
	public bool IsIceWallBuffUAV() { }

	// RVA: 0x65C06E8 Offset: 0x65C06E8 VA: 0x65C06E8
	public bool IsHealUAV() { }

	// RVA: 0x65C0758 Offset: 0x65C0758 VA: 0x65C0758
	public bool CanShowHudUAVHP() { }

	// RVA: 0x65C0B74 Offset: 0x65C0B74 VA: 0x65C0B74 Slot: 68
	public override void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint HNIHHCIFGIP = 0) { }

	// RVA: 0x65C10A4 Offset: 0x65C10A4 VA: 0x65C10A4
	public void Dead(int ILOHHNDEANG) { }

	// RVA: 0x65C1B78 Offset: 0x65C1B78 VA: 0x65C1B78 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x65C1E24 Offset: 0x65C1E24 VA: 0x65C1E24 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x65BF288 Offset: 0x65BF288 VA: 0x65BF288
	public LBPEOMENHNA GetUavDATA() { }

	// RVA: 0x65C0578 Offset: 0x65C0578 VA: 0x65C0578
	public void UpdateAnim(float KJFCIJHFHHM) { }

	// RVA: 0x65C19AC Offset: 0x65C19AC VA: 0x65C19AC
	private void DFBOKKJIHNL() { }

	// RVA: 0x65C1EA4 Offset: 0x65C1EA4 VA: 0x65C1EA4
	private void COCNHIENPAH(GameObject APDNDLCPIGF) { }

	// RVA: 0x65C2008 Offset: 0x65C2008 VA: 0x65C2008 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x65C2120 Offset: 0x65C2120 VA: 0x65C2120 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x65C0A4C Offset: 0x65C0A4C VA: 0x65C0A4C
	public float GerCurfillAmount() { }

	// RVA: 0x65C0498 Offset: 0x65C0498 VA: 0x65C0498
	public void ShowHudUAVHP() { }

	// RVA: 0x65BFB54 Offset: 0x65BFB54 VA: 0x65BFB54
	private void GHGLHABMLBE(Vector3 DDJNJHKNOED) { }

	// RVA: 0x65C2180 Offset: 0x65C2180 VA: 0x65C2180
	public void .ctor() { }

	// RVA: 0x65C232C Offset: 0x65C232C VA: 0x65C232C
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x65C2334 Offset: 0x65C2334 VA: 0x65C2334
	public void <>iFixBaseProxy_TakeDamage(AIKKFGIADLN P0, EMCCNFPLHJJ P1, List<float> P2, uint P3) { }

	// RVA: 0x65C233C Offset: 0x65C233C VA: 0x65C233C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x65C2344 Offset: 0x65C2344 VA: 0x65C2344
	public void <>iFixBaseProxy_RecycleForInGameReload() { }

	// RVA: 0x65C234C Offset: 0x65C234C VA: 0x65C234C
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 35940
{

	// Fields
	public Vector3 NKJJDGNCAMB; // 0x24
	public Vector3 ANAIGJIFOAK; // 0x30
	public Quaternion NAOHCOCPGBI; // 0x3C
	public Quaternion EENNOFPPBCF; // 0x4C

	// Methods

	// RVA: 0x65C2324 Offset: 0x65C2324 VA: 0x65C2324
	public void .ctor() { }
}
