// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelSwingSpider : BaseLevelObject // TypeDefIndex: 35881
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
	private Vector3 LHEFGPIAMID; // 0x33C
	private ResourceID OEFAGOIJGEO; // 0x348
	private JNHPMNJDKEN NKPGELBADKN; // 0x350
	private bool DJFFJAKGLDP; // 0x358
	private LevelSwingSpider.PJBKKGFLMDO FEEPACBFBBP; // 0x35C
	private float ODONDOAPKCI; // 0x360
	private float KHICMKJPPKH; // 0x364
	private bool NDGIIPIDCNG; // 0x368
	private Vector3 BCLILCAILEF; // 0x36C
	private bool HBFCNHILNHN; // 0x378
	public float CurSwingAngle; // 0x37C
	public float InitSwingAngle; // 0x380
	public float SwingLength; // 0x384
	public Vector3 RealSwingPivot; // 0x388
	public float AngleVelocity; // 0x394
	public Vector3 Dir2Swing; // 0x398
	public uint SwingMode; // 0x3A4
	public Quaternion SwingRotation; // 0x3A8
	public float TargetRoll; // 0x3B8
	public float RollSpeed; // 0x3BC

	// Properties
	public INLOKDLLJIC GIIPOBKNKEG { get; set; }
	public NMKKGNMIJEJ OKPMMEPGCLD { get; set; }
	public Vector3 NKJJDGNCAMB { get; }
	public Vector3 MHKEDFIDNCP { get; }
	public Vector3 MNINKAMOIGE { get; set; }

	// Methods

	// RVA: 0x65782C4 Offset: 0x65782C4 VA: 0x65782C4
	public void set_GData(INLOKDLLJIC JMBIHKHIHFF) { }

	// RVA: 0x657832C Offset: 0x657832C VA: 0x657832C
	public INLOKDLLJIC get_GData() { }

	// RVA: 0x6578384 Offset: 0x6578384 VA: 0x6578384
	public void set_WParams(NMKKGNMIJEJ JMBIHKHIHFF) { }

	// RVA: 0x657842C Offset: 0x657842C VA: 0x657842C
	public NMKKGNMIJEJ get_WParams() { }

	// RVA: 0x657849C Offset: 0x657849C VA: 0x657849C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6578524 Offset: 0x6578524 VA: 0x6578524
	public Vector3 get_StartPos() { }

	// RVA: 0x6578588 Offset: 0x6578588 VA: 0x6578588
	public Vector3 get_FinalPos() { }

	// RVA: 0x65785EC Offset: 0x65785EC VA: 0x65785EC
	public Vector3 get_JumpGravity() { }

	// RVA: 0x6578650 Offset: 0x6578650 VA: 0x6578650
	public void set_JumpGravity(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x65786E0 Offset: 0x65786E0 VA: 0x65786E0
	private Vector3 HPHNAMFLOCJ() { }

	// RVA: 0x65787B8 Offset: 0x65787B8 VA: 0x65787B8
	private Player GHNLFPALLHI() { }

	// RVA: 0x6578900 Offset: 0x6578900 VA: 0x6578900
	private void Reset() { }

	// RVA: 0x65789B0 Offset: 0x65789B0 VA: 0x65789B0
	public void OnResSpawn(Player EBJFCDMDKEM, JGBKEMHMAJL DKEBKBBOKPJ, ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x6578E54 Offset: 0x6578E54 VA: 0x6578E54
	public void OnResAttached(Vector3 PODBFDOPCIM) { }

	// RVA: 0x6579074 Offset: 0x6579074 VA: 0x6579074
	private void ELPFILENJGG(Player EBJFCDMDKEM) { }

	// RVA: 0x657980C Offset: 0x657980C VA: 0x657980C
	public void OnResDel(byte MKAGLAHMEAL) { }

	// RVA: 0x6579C18 Offset: 0x6579C18 VA: 0x6579C18
	public void OnSyncForReEnter(Player EBJFCDMDKEM, LAPNDOKEDIA DKEBKBBOKPJ, ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x657A210 Offset: 0x657A210 VA: 0x657A210 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x657A284 Offset: 0x657A284 VA: 0x657A284 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6579AC0 Offset: 0x6579AC0 VA: 0x6579AC0
	private void GAOFLCBBFBL() { }

	// RVA: 0x657A35C Offset: 0x657A35C VA: 0x657A35C Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x657A0C0 Offset: 0x657A0C0 VA: 0x657A0C0
	private Vector3 CMKDMBIOCLA(Player GMDLNNBJEIN) { }

	// RVA: 0x657AA30 Offset: 0x657AA30 VA: 0x657AA30
	private void LateUpdate() { }

	// RVA: 0x657ADC8 Offset: 0x657ADC8 VA: 0x657ADC8
	public void OnOwnerGetOff() { }

	// RVA: 0x657ACD4 Offset: 0x657ACD4 VA: 0x657ACD4
	public void HideLine() { }

	// RVA: 0x657A8BC Offset: 0x657A8BC VA: 0x657A8BC
	private void HLOGCPDMIAK(byte MKAGLAHMEAL) { }

	// RVA: 0x657AF04 Offset: 0x657AF04 VA: 0x657AF04
	public Vector3 FixedFinalPos() { }

	// RVA: 0x657AFD8 Offset: 0x657AFD8 VA: 0x657AFD8
	public Vector3 GetSwingForward() { }

	// RVA: 0x657B0F0 Offset: 0x657B0F0 VA: 0x657B0F0
	private float EKFMCFOLKFB(float HECJGGPBDDJ) { }

	// RVA: 0x657B1FC Offset: 0x657B1FC VA: 0x657B1FC
	public Vector3 CalcPlayerTowVelocity() { }

	// RVA: 0x657B6F4 Offset: 0x657B6F4 VA: 0x657B6F4
	public void .ctor() { }

	// RVA: 0x657B8FC Offset: 0x657B8FC VA: 0x657B8FC
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x657B904 Offset: 0x657B904 VA: 0x657B904
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x657B90C Offset: 0x657B90C VA: 0x657B90C
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PJBKKGFLMDO // TypeDefIndex: 35880
{

	// Fields
	public int value__; // 0x0
	public const LevelSwingSpider.PJBKKGFLMDO FLYING = 0;
	public const LevelSwingSpider.PJBKKGFLMDO ATTACHED = 1;
	public const LevelSwingSpider.PJBKKGFLMDO DESTROY = 2;
}
