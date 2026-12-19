// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelEscortMatchBoss : BaseLevelObject // TypeDefIndex: 35511
{

	// Fields
	public EscortMatchBoss m_EscortMatchBoss; // 0x138
	public GameObject m_MovingEffect; // 0x140
	private uint CKKNCPBFOLP; // 0x148
	private uint OFMNCILHICF; // 0x14C
	private Vector3 NEAHIADCNIK; // 0x150
	public GameObject m_ShiledObj; // 0x160
	public GameObject m_RechargeEffect; // 0x168
	public GameObject m_BrokenEffect; // 0x170
	public GameObject m_NormalEffect; // 0x178
	public GameObject m_HitEffect; // 0x180
	public GameObject m_AttackRingEffect; // 0x188
	public GameObject m_DefendRingEffect; // 0x190
	public TweenScale m_ShiledMoveColliderTw; // 0x198
	private BoxCollider AHJMHFHOHEN; // 0x1A0
	private BoxCollider HIOCGJOGNEF; // 0x1A8
	private Vector3 MFGOJGJMEFF; // 0x1B0
	private BoxCollider JEOMCIDDHEG; // 0x1C0
	protected uint AILBGIAMODD; // 0x1C8
	private LevelEscortMatchBoss.FNIOKOCMLBN IDAGHNBHDMD; // 0x1D0
	private HLCABOFHEKP FGBIKCMGDJC; // 0x1D8
	private float JEEMKGFMKEN; // 0x1DC
	private GameObject BJMBMIMFJMB; // 0x1E0
	private bool LGNJDLLHJJD; // 0x1E8
	private Animator OOCGEBHFMHE; // 0x1F0
	private HLCABOFHEKP IPFEGDKPONE; // 0x1F8
	protected GameObject OPFJEEDNPBA; // 0x200
	protected AudioResource HDJBEMMNHBC; // 0x208

	// Properties
	public uint JKHNCENDPJH { get; }
	public uint KMPPAGOJMMJ { get; }
	public uint FEBHMEEIKDP { get; }
	public HLCABOFHEKP IPIBPJJCDCF { get; }
	public float KKBJIDADDDJ { get; }
	public float BPJHLIDFFLB { get; }

	// Methods

	// RVA: 0x63AFD2C Offset: 0x63AFD2C VA: 0x63AFD2C Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x63B00A0 Offset: 0x63B00A0 VA: 0x63B00A0 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x63B0E18 Offset: 0x63B0E18 VA: 0x63B0E18
	public void OnCurrRoundChanged() { }

	// RVA: 0x63B0FE0 Offset: 0x63B0FE0 VA: 0x63B0FE0
	public void UpdateRingEffect() { }

	// RVA: 0x63B11CC Offset: 0x63B11CC VA: 0x63B11CC
	private void CBPCMMJDNGG() { }

	// RVA: 0x63B12E4 Offset: 0x63B12E4 VA: 0x63B12E4
	public Vector3 GetTopPosition() { }

	// RVA: 0x63B09B8 Offset: 0x63B09B8 VA: 0x63B09B8
	private void LJCJDDFLPCC(Vector3 DDJNJHKNOED, uint OPDKCEKJAFJ) { }

	// RVA: 0x63B14D4 Offset: 0x63B14D4 VA: 0x63B14D4 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x63B1AF8 Offset: 0x63B1AF8 VA: 0x63B1AF8
	public uint get_UpperHP() { }

	// RVA: 0x63B1C10 Offset: 0x63B1C10 VA: 0x63B1C10
	public uint get_LowerHP() { }

	// RVA: 0x63B1D28 Offset: 0x63B1D28 VA: 0x63B1D28
	public uint get_RepairingCount() { }

	// RVA: 0x63B13C4 Offset: 0x63B13C4 VA: 0x63B13C4
	public HLCABOFHEKP get_CurrentStateIndex() { }

	// RVA: 0x63B1E40 Offset: 0x63B1E40 VA: 0x63B1E40
	public bool NeedCure() { }

	// RVA: 0x63B1EA4 Offset: 0x63B1EA4 VA: 0x63B1EA4
	public bool IsMoving() { }

	// RVA: 0x63B1F20 Offset: 0x63B1F20 VA: 0x63B1F20
	public float get_HPRate() { }

	// RVA: 0x63B1FD8 Offset: 0x63B1FD8 VA: 0x63B1FD8
	public float get_HPAddRate() { }

	// RVA: 0x63B20AC Offset: 0x63B20AC VA: 0x63B20AC
	protected void KMHNBJJEMBK(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x63B2570 Offset: 0x63B2570 VA: 0x63B2570
	protected void MOPJKOPPNAN(LFINFIDJJAH IEDFHDOBJAM) { }

	// RVA: 0x63B26A0 Offset: 0x63B26A0 VA: 0x63B26A0
	protected void DBGKHBOCDGL(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x63B284C Offset: 0x63B284C VA: 0x63B284C Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x63B28AC Offset: 0x63B28AC VA: 0x63B28AC
	protected void DAMGIMPBMJC(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x63B2F88 Offset: 0x63B2F88 VA: 0x63B2F88
	public void OnSyncStateIndex(uint LEBJGMGKIAC) { }

	// RVA: 0x63B1938 Offset: 0x63B1938 VA: 0x63B1938
	private void KFDBOOCPKKG() { }

	// RVA: 0x63B35E8 Offset: 0x63B35E8 VA: 0x63B35E8
	protected void PDGEBMICELL(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x63B36DC Offset: 0x63B36DC VA: 0x63B36DC Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x63B3764 Offset: 0x63B3764 VA: 0x63B3764 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x63B37C8 Offset: 0x63B37C8 VA: 0x63B37C8 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x63B382C Offset: 0x63B382C VA: 0x63B382C Slot: 18
	public override bool Recycle() { }

	// RVA: 0x63B3934 Offset: 0x63B3934 VA: 0x63B3934
	public void ShowHitEffect(Vector3 LGBGNCDABPC) { }

	// RVA: 0x63B3A94 Offset: 0x63B3A94 VA: 0x63B3A94 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x63B3BE4 Offset: 0x63B3BE4 VA: 0x63B3BE4
	public void .ctor() { }

	// RVA: 0x63B3C64 Offset: 0x63B3C64 VA: 0x63B3C64
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x63B3C6C Offset: 0x63B3C6C VA: 0x63B3C6C
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x63B3C74 Offset: 0x63B3C74 VA: 0x63B3C74
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x63B3C7C Offset: 0x63B3C7C VA: 0x63B3C7C
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x63B3C84 Offset: 0x63B3C84 VA: 0x63B3C84
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x63B3C8C Offset: 0x63B3C8C VA: 0x63B3C8C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x63B3C94 Offset: 0x63B3C94 VA: 0x63B3C94
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x63B3C9C Offset: 0x63B3C9C VA: 0x63B3C9C
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 35510
{

	// Fields
	public Vector3 NKJJDGNCAMB; // 0x24
	public Vector3 ANAIGJIFOAK; // 0x30
	public Quaternion NAOHCOCPGBI; // 0x3C
	public Quaternion EENNOFPPBCF; // 0x4C

	// Methods

	// RVA: 0x63B3C5C Offset: 0x63B3C5C VA: 0x63B3C5C
	public void .ctor() { }
}
