// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelGrapplingHook : BaseLevelObject // TypeDefIndex: 35551
{

	// Fields
	public Transform LineSocket; // 0x138
	public LineRenderer Line; // 0x140
	private INLOKDLLJIC IKKBHMEDBCN; // 0x148
	private NMKKGNMIJEJ LBDPMDNIAOP; // 0x150
	private HMGPJFPFGNN PGLOOJMHHIP; // 0x300
	private Vector3 DCFHNCMLJLL; // 0x318
	private Vector3 ABKGJBINHHF; // 0x324
	private Vector3 DABIHMCIPIP; // 0x330
	private bool AKGNBMLCBDE; // 0x33C
	private Vector3 LHEFGPIAMID; // 0x340
	private ResourceID OEFAGOIJGEO; // 0x34C
	private JNHPMNJDKEN NKPGELBADKN; // 0x350
	private bool DJFFJAKGLDP; // 0x358
	private LevelGrapplingHook.PJBKKGFLMDO FEEPACBFBBP; // 0x35C
	private float ODONDOAPKCI; // 0x360
	private float KHICMKJPPKH; // 0x364
	private bool NDGIIPIDCNG; // 0x368
	private Vector3 BCLILCAILEF; // 0x36C
	private bool HBFCNHILNHN; // 0x378

	// Properties
	public INLOKDLLJIC GIIPOBKNKEG { get; set; }
	public NMKKGNMIJEJ OKPMMEPGCLD { get; set; }
	public Vector3 NKJJDGNCAMB { get; }
	public Vector3 MHKEDFIDNCP { get; }
	public Vector3 MNINKAMOIGE { get; set; }

	// Methods

	// RVA: 0x63D303C Offset: 0x63D303C VA: 0x63D303C
	public void set_GData(INLOKDLLJIC JMBIHKHIHFF) { }

	// RVA: 0x63D30A4 Offset: 0x63D30A4 VA: 0x63D30A4
	public INLOKDLLJIC get_GData() { }

	// RVA: 0x63D30FC Offset: 0x63D30FC VA: 0x63D30FC
	public void set_WParams(NMKKGNMIJEJ JMBIHKHIHFF) { }

	// RVA: 0x63D31A4 Offset: 0x63D31A4 VA: 0x63D31A4
	public NMKKGNMIJEJ get_WParams() { }

	// RVA: 0x63D3214 Offset: 0x63D3214 VA: 0x63D3214 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x63D329C Offset: 0x63D329C VA: 0x63D329C
	public Vector3 get_StartPos() { }

	// RVA: 0x63D3300 Offset: 0x63D3300 VA: 0x63D3300
	public Vector3 get_FinalPos() { }

	// RVA: 0x63D336C Offset: 0x63D336C VA: 0x63D336C
	public Vector3 get_JumpGravity() { }

	// RVA: 0x63D33D0 Offset: 0x63D33D0 VA: 0x63D33D0
	public void set_JumpGravity(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x63D3460 Offset: 0x63D3460 VA: 0x63D3460
	private Vector3 HPHNAMFLOCJ() { }

	// RVA: 0x63D3538 Offset: 0x63D3538 VA: 0x63D3538
	private Player GHNLFPALLHI() { }

	// RVA: 0x63D3680 Offset: 0x63D3680 VA: 0x63D3680
	public Vector3 GetHookDir() { }

	// RVA: 0x63D376C Offset: 0x63D376C VA: 0x63D376C
	private void Reset() { }

	// RVA: 0x63D3818 Offset: 0x63D3818 VA: 0x63D3818
	public void OnResSpawn(Player EBJFCDMDKEM, Vector3 KBCGOIADFAF, Vector3 ENGPMANLEAP, bool PLDDPIPACGN, Vector3 LGBGNCDABPC, ResourceID IJNPKCNDFGJ, uint OPDKCEKJAFJ) { }

	// RVA: 0x63D3E20 Offset: 0x63D3E20 VA: 0x63D3E20
	public void OnResHooked(Vector3 PODBFDOPCIM) { }

	// RVA: 0x63D3F6C Offset: 0x63D3F6C VA: 0x63D3F6C
	public void OnResDel(byte MKAGLAHMEAL) { }

	// RVA: 0x63D4284 Offset: 0x63D4284 VA: 0x63D4284
	public void OnSyncForReEnter(Player EBJFCDMDKEM, Vector3 KBCGOIADFAF, Vector3 GHBJAHDPAIM, Vector3 ENGPMANLEAP, ResourceID IJNPKCNDFGJ, uint BDKDICJPFBC, bool CEBHIMAENIP, Vector3 BGMLNCHPGAC, Vector3 OOLCBPKCKIE) { }

	// RVA: 0x63D48C4 Offset: 0x63D48C4 VA: 0x63D48C4
	public void OnOwnerDead() { }

	// RVA: 0x63D491C Offset: 0x63D491C VA: 0x63D491C Slot: 18
	public override bool Recycle() { }

	// RVA: 0x63D49F4 Offset: 0x63D49F4 VA: 0x63D49F4 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x63D412C Offset: 0x63D412C VA: 0x63D412C
	private void GAOFLCBBFBL() { }

	// RVA: 0x63D4A68 Offset: 0x63D4A68 VA: 0x63D4A68 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x63D473C Offset: 0x63D473C VA: 0x63D473C
	private Vector3 CMKDMBIOCLA(Player GMDLNNBJEIN) { }

	// RVA: 0x63D5280 Offset: 0x63D5280 VA: 0x63D5280
	private void LateUpdate() { }

	// RVA: 0x63D550C Offset: 0x63D550C VA: 0x63D550C
	public void OnOwnerGetOff() { }

	// RVA: 0x63D5590 Offset: 0x63D5590 VA: 0x63D5590
	public void HideLine() { }

	// RVA: 0x63D510C Offset: 0x63D510C VA: 0x63D510C
	private void HLOGCPDMIAK(byte MKAGLAHMEAL) { }

	// RVA: 0x63D567C Offset: 0x63D567C VA: 0x63D567C
	public Vector3 FixedFinalPos() { }

	// RVA: 0x63D5750 Offset: 0x63D5750 VA: 0x63D5750
	private float EKFMCFOLKFB(float HECJGGPBDDJ) { }

	// RVA: 0x63D5980 Offset: 0x63D5980 VA: 0x63D5980
	public Vector3 CalcPlayerInitVelocity() { }

	// RVA: 0x63D5DF0 Offset: 0x63D5DF0 VA: 0x63D5DF0
	public void .ctor() { }

	// RVA: 0x63D5FF8 Offset: 0x63D5FF8 VA: 0x63D5FF8
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x63D6000 Offset: 0x63D6000 VA: 0x63D6000
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x63D6008 Offset: 0x63D6008 VA: 0x63D6008
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PJBKKGFLMDO // TypeDefIndex: 35550
{

	// Fields
	public int value__; // 0x0
	public const LevelGrapplingHook.PJBKKGFLMDO FLYING = 0;
	public const LevelGrapplingHook.PJBKKGFLMDO HOOKED = 1;
	public const LevelGrapplingHook.PJBKKGFLMDO DESTROY = 2;
}
