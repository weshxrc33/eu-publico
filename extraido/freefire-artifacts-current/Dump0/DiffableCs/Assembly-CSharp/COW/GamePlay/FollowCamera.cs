// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class FollowCamera : CameraControllerBase, JNDLHPJNKNL<UGCCameraConfigRepItem> // TypeDefIndex: 34305
{

	// Fields
	private readonly ILHJBPAAKBK PMKFLAJOMLB; // 0x70
	public static readonly float C_OFFSET_RIGHT; // 0x0
	public static readonly float C_OFFSET_RIGHT_PASSENGER; // 0x4
	public static readonly float C_OFFSET_RIGHT_CAMERAMODE; // 0x8
	public static readonly float C_OFFSET_UP; // 0xC
	public static readonly float C_OFFSET_FOV; // 0x10
	public static readonly float C_OFFSET_FOV_SKILLSHIELD; // 0x14
	public static readonly float C_OFFSET_UP_PASSENGER; // 0x18
	public static readonly float C_OFFSET_UP_CAMERAMODE; // 0x1C
	public static readonly float C_FOV_NORMAL; // 0x20
	public static readonly float C_FOV_UGC_1P_MOD; // 0x24
	[HideInInspector]
	public float RightOffset; // 0x78
	[HideInInspector]
	public float UpOffset; // 0x7C
	[HideInInspector]
	public float BackOffset; // 0x80
	[HideInInspector]
	public float FOVOffset; // 0x84
	private static readonly float EAPMLKKMPMP; // 0x28
	public static readonly float OFFSET_FOR_NORMAL; // 0x2C
	private static readonly float CCFNOILABLP; // 0x30
	private static readonly float LGKBEAIGINH; // 0x34
	private static readonly float OPANEKHOJIL; // 0x38
	private static readonly float ILGCHGMIEGO; // 0x3C
	private static readonly float CIKAKDMEIGI; // 0x40
	private static readonly float MJLACCEIDBB; // 0x44
	private static readonly float OANPBNPOEAA; // 0x48
	private static readonly float GFHCLOFJPCL; // 0x4C
	private static readonly float NOLCKENDHKL; // 0x50
	private static readonly float GKIOKDEAKKB; // 0x54
	public static float OFFSET_FOR_STROP; // 0x58
	public static readonly float C_OFFSET_UP_SKILLL_SHIELD; // 0x5C
	public static readonly float C_OFFSET_BACK_SKILLL_SHIELD; // 0x60
	public static readonly float BackOffsetInRoom; // 0x64
	public static readonly float BackOffsetCannon; // 0x68
	[HideInInspector]
	public float RightOffsetInRoom; // 0x88
	private static readonly float KBPJKHIFNNK; // 0x6C
	[HideInInspector]
	public float UpOffsetInCreep; // 0x8C
	public float UpOffsetSurf; // 0x90
	public float UpOffsetCatapult; // 0x94
	public float UpOffsetOnChair; // 0x98
	public float UpOffsetOnSeesaw; // 0x9C
	public static readonly float UpOffsetCannon; // 0x70
	public float m_RightOffset; // 0xA0
	public float m_UpOffset; // 0xA4
	private float BMMPPFKNHDA; // 0xA8
	protected float KGLAJAFCEHG; // 0xAC
	public bool IsOnHead; // 0xB0
	[HideInInspector]
	public bool NeedUpdate; // 0xB1
	public float CameraCollisionOffsetRight; // 0xB4
	public float CameraCollisionOffsetBack; // 0xB8
	private float BHGAKFCNAKH; // 0xBC
	protected bool JDHLKCAFFPH; // 0xC0
	protected JNHPMNJDKEN FDAMCOJIIDP; // 0xC8
	private float LKKGCACNGPC; // 0xD0
	private bool AGNKPFMBNMN; // 0xD4
	private bool NJLJNHMGGLB; // 0xD5
	private float MEKFALDMNEF; // 0xD8
	protected FollowCamera.EFLGHMFCFLI DMOCLNMLNFF; // 0xDC
	protected FollowCamera.EFLGHMFCFLI IPICEDBCJGN; // 0xE0
	private HelicopterCameraPassengerPara FBNOILHGKFI; // 0xE8
	private HelicopterCameraParameter PAGNJFKMFCK; // 0xF0
	protected Vector3 LAAFGBNHALF; // 0xF8
	protected Vector3 LDIEOEOLHGE; // 0x104
	private bool DJMDCCKNMFM; // 0x110
	protected Vector3 FGCHDANKAHH; // 0x114
	protected Vector3 HDLOAGBGPCJ; // 0x120
	protected INFAMJJMHMD HKBGBGIOIAD; // 0x130
	private bool PDEOIBJIPCC; // 0x138
	private float DPBMPAPAPFB; // 0x13C
	private float NJKLFGIILBI; // 0x140
	private float OGBOMCIFPEA; // 0x144
	private float FANBIPBLJNB; // 0x148
	private float HGBJNHJFOLD; // 0x14C
	private Quaternion IEPLJFHCHFB; // 0x150
	private float JJKBLCGJJHM; // 0x160
	private float BAONKILJFMB; // 0x164
	private bool CPGKBIAMEFE; // 0x168
	private DHCHONNLGDL PDKDDPNFOBF; // 0x16C
	private EANGAMCMHAB KINCGIBCOJG; // 0x170
	private float GFFCNACAPPA; // 0x174
	private float BDKGKGNMCDB; // 0x178
	private float LIHBMNDFJLN; // 0x17C
	private float AADOHLDMNMM; // 0x180
	private float INMPEDOFDEA; // 0x184
	private float EKANEKEMNFB; // 0x188
	private float LODBBOMBBFB; // 0x18C
	private float CIKCACCGIPL; // 0x190
	private float EDNIINGAPNP; // 0x194
	private float PLBLIKFPDOH; // 0x198

	// Properties
	protected virtual float PECIFPKIGCD { get; }
	public virtual float JAKDNCOOIPM { get; }
	protected Player FDGLHJHGFEC { get; }
	public Vector3 KMNAGJCNFJK { get; }
	public bool LGNDELHJGJG { get; }
	public bool HJPPKCPMBJL { get; }
	public override Vector3 PCACJOCEEAD { get; }
	public override Quaternion LBHGBPOHHHA { get; }

	// Methods

	// RVA: 0x5E130F4 Offset: 0x5E130F4 VA: 0x5E130F4
	private void Start() { }

	// RVA: 0x5E13734 Offset: 0x5E13734 VA: 0x5E13734
	private bool DLEOCNEMLNL(Player EBJFCDMDKEM) { }

	// RVA: 0x5E13268 Offset: 0x5E13268 VA: 0x5E13268
	public void SetOffestRightAndBack() { }

	// RVA: 0x5E13A24 Offset: 0x5E13A24 VA: 0x5E13A24
	public void SetOffestFOV() { }

	// RVA: 0x5E13B88 Offset: 0x5E13B88 VA: 0x5E13B88 Slot: 15
	protected virtual float EFFEJLMMPCG() { }

	// RVA: 0x5E13BE0 Offset: 0x5E13BE0 VA: 0x5E13BE0 Slot: 16
	public virtual float get_OffsetForNormal() { }

	// RVA: 0x5E14234 Offset: 0x5E14234 VA: 0x5E14234
	private float KGCFHGCDBJO() { }

	// RVA: 0x5E13884 Offset: 0x5E13884 VA: 0x5E13884
	protected Player PCAPGAHKCOE() { }

	// RVA: 0x5E143A4 Offset: 0x5E143A4 VA: 0x5E143A4 Slot: 17
	public virtual float GetFovNormal() { }

	// RVA: 0x5E14450 Offset: 0x5E14450 VA: 0x5E14450
	private bool KGKOPMKJDJC() { }

	// RVA: 0x5E144F0 Offset: 0x5E144F0 VA: 0x5E144F0
	private bool AEBCPEJDMDA(Player EBJFCDMDKEM) { }

	// RVA: 0x5E145F8 Offset: 0x5E145F8 VA: 0x5E145F8
	private bool FABAPHNBJMO(Player EBJFCDMDKEM) { }

	// RVA: 0x5E146F0 Offset: 0x5E146F0 VA: 0x5E146F0 Slot: 18
	public virtual float GetCapSuleOffsetZ() { }

	// RVA: 0x5E14748 Offset: 0x5E14748 VA: 0x5E14748
	private bool FDNKLEKNJBO(Player EBJFCDMDKEM, bool LMGIBCMPMAP) { }

	// RVA: 0x5E149AC Offset: 0x5E149AC VA: 0x5E149AC Slot: 19
	protected virtual float LCJICMLCLHL(Player EBJFCDMDKEM) { }

	// RVA: 0x5E15198 Offset: 0x5E15198 VA: 0x5E15198 Slot: 20
	protected virtual float BGDNHMLEMFE(Player EBJFCDMDKEM, Vector3 FAPKNIHHJEK, Vector3 BBPIPPENHKJ) { }

	// RVA: 0x5E15798 Offset: 0x5E15798 VA: 0x5E15798 Slot: 21
	protected virtual float EGHHIJCDEFL(Player EBJFCDMDKEM) { }

	// RVA: 0x5E15C24 Offset: 0x5E15C24 VA: 0x5E15C24
	private float NGLMCIDGNKD(Vector3 OCNLEDJNJAE, Vector3 FJEJAPEOIEB, float FDCDDBCEDBC, float NAMAFABPPJH, string NNDKOJIPJAE) { }

	// RVA: 0x5E15DCC Offset: 0x5E15DCC VA: 0x5E15DCC
	private bool GMABEICHEIE(JNHPMNJDKEN DKEBKBBOKPJ, string IIGHFMDEFAE) { }

	// RVA: 0x5E15EF8 Offset: 0x5E15EF8 VA: 0x5E15EF8
	protected float LFKNCJGKLCO(Vector3 OCNLEDJNJAE, Vector3 FJEJAPEOIEB, bool NDEDCMJDDEL, float JKMPLGMDIAN, string NNDKOJIPJAE) { }

	// RVA: 0x5E16670 Offset: 0x5E16670 VA: 0x5E16670
	private Quaternion KNAPOJABJDJ(Quaternion OKFHHGGJNCH) { }

	// RVA: 0x5E16B0C Offset: 0x5E16B0C VA: 0x5E16B0C
	public void ForceUpdate() { }

	// RVA: 0x5E16B74 Offset: 0x5E16B74 VA: 0x5E16B74
	private JOOIOMGCLOO FOHICBGIPEF(Player EBJFCDMDKEM) { }

	// RVA: 0x5E16D34 Offset: 0x5E16D34 VA: 0x5E16D34 Slot: 5
	protected override void AHNNIEDBOLA() { }

	// RVA: 0x5E0FC60 Offset: 0x5E0FC60 VA: 0x5E0FC60 Slot: 4
	protected override void CJNDODJLACC() { }

	// RVA: 0x5E1726C Offset: 0x5E1726C VA: 0x5E1726C
	protected Player PFCOICPPNPC() { }

	// RVA: 0x5E17760 Offset: 0x5E17760 VA: 0x5E17760 Slot: 22
	protected virtual Quaternion HPIIFECFEJL() { }

	// RVA: 0x5E17850 Offset: 0x5E17850 VA: 0x5E17850
	private Quaternion GAHJLNOMDGJ(bool IHDEGEJPEOE = false) { }

	// RVA: 0x5E17474 Offset: 0x5E17474 VA: 0x5E17474
	protected Quaternion KBEBMJEJHJA() { }

	// RVA: 0x5E17DA0 Offset: 0x5E17DA0 VA: 0x5E17DA0
	protected Vector3 OPOECEGJIGB(Player EBJFCDMDKEM, bool IHDEGEJPEOE = false) { }

	// RVA: 0x5E18FA0 Offset: 0x5E18FA0 VA: 0x5E18FA0
	private void JNIHFNCPNDJ(Player EBJFCDMDKEM, Vector3 FJEJAPEOIEB, bool DJAKJKHAAJG) { }

	// RVA: 0x5E1754C Offset: 0x5E1754C VA: 0x5E1754C
	public Vector3 GetTransPos() { }

	// RVA: 0x5E191B0 Offset: 0x5E191B0 VA: 0x5E191B0
	public Vector3 GetTransCameraFollowPos() { }

	// RVA: 0x5E19220 Offset: 0x5E19220 VA: 0x5E19220
	public Vector3 get_CurrentRefPosition() { }

	// RVA: 0x5E19284 Offset: 0x5E19284 VA: 0x5E19284 Slot: 6
	protected override void BPJINHEBAIB() { }

	// RVA: 0x5E0F484 Offset: 0x5E0F484 VA: 0x5E0F484 Slot: 7
	public override void OnCameraChanged() { }

	// RVA: 0x5E1952C Offset: 0x5E1952C VA: 0x5E1952C
	public void UpdateCurrentHelicopterPassengerParam(int HIOLLEBEBOD) { }

	// RVA: 0x5E1976C Offset: 0x5E1976C VA: 0x5E1976C
	public HelicopterCameraPassengerPara GetCurHelicopterPassengerParam() { }

	// RVA: 0x5E197CC Offset: 0x5E197CC VA: 0x5E197CC
	public bool get_IsZooming() { }

	// RVA: 0x5E19834 Offset: 0x5E19834 VA: 0x5E19834
	public void SetZoomDest(float HJBOJPKAGEA, float NPBJILOJNCK = 0) { }

	// RVA: 0x5E19938 Offset: 0x5E19938 VA: 0x5E19938
	public void SetZoomDestDefault(float KJFCIJHFHHM = 0) { }

	// RVA: 0x5E19A40 Offset: 0x5E19A40 VA: 0x5E19A40
	public void ForceSetFovToLerpDestination() { }

	// RVA: 0x5E19AA8 Offset: 0x5E19AA8 VA: 0x5E19AA8
	public void ForceSetOffsetToLerpDestination() { }

	// RVA: 0x5E1764C Offset: 0x5E1764C VA: 0x5E1764C
	protected void EEPEEIINKEN() { }

	// RVA: 0x5E14F60 Offset: 0x5E14F60 VA: 0x5E14F60
	private float ELPOHNHBMOJ(float MHPDBCJOKKK, float NKMJMKOAOJJ) { }

	// RVA: 0x5E18CAC Offset: 0x5E18CAC VA: 0x5E18CAC
	private float NLCHOFGFPAF(Vector3 EKNHGIHKAMF, Vector3 FJEJAPEOIEB, float JCIJCNNEDPC, float NAMAFABPPJH, string NNDKOJIPJAE) { }

	// RVA: 0x5E19FB8 Offset: 0x5E19FB8 VA: 0x5E19FB8
	public float GetDistanceToTarget() { }

	// RVA: 0x5E1A178 Offset: 0x5E1A178 VA: 0x5E1A178
	public float GetMaxDistanceToTarget() { }

	// RVA: 0x5E1A230 Offset: 0x5E1A230 VA: 0x5E1A230
	public void BeginLerpBackOffset(float MCEEIKEFJBG, float NBHNNBHNKGI = -1) { }

	// RVA: 0x5E1A3A4 Offset: 0x5E1A3A4 VA: 0x5E1A3A4
	public bool get_IsLerpingBackRightUp() { }

	// RVA: 0x5E1A43C Offset: 0x5E1A43C VA: 0x5E1A43C
	public void BeginLerpBackRightUpOffset(float MCEEIKEFJBG) { }

	// RVA: 0x5E1A6B8 Offset: 0x5E1A6B8 VA: 0x5E1A6B8
	public void InitBackOffsetFromWorldPosition(Vector3 IMPBHPKMHCL) { }

	// RVA: 0x5E1A8B0 Offset: 0x5E1A8B0 VA: 0x5E1A8B0
	public void InitOffsetOnLerpBegin() { }

	// RVA: 0x5E1A918 Offset: 0x5E1A918 VA: 0x5E1A918
	public bool IsOffsetLerpBackProtecting(float ICHJHAMCKIJ) { }

	// RVA: 0x5E1A9C4 Offset: 0x5E1A9C4 VA: 0x5E1A9C4
	public void SnapToFollowTarget() { }

	// RVA: 0x5E1ADE4 Offset: 0x5E1ADE4 VA: 0x5E1ADE4 Slot: 9
	public override Vector3 get_TransTargetPos() { }

	// RVA: 0x5E1AE58 Offset: 0x5E1AE58 VA: 0x5E1AE58 Slot: 23
	protected virtual Vector3 MBKELFPGJLD() { }

	// RVA: 0x5E1B08C Offset: 0x5E1B08C VA: 0x5E1B08C Slot: 10
	public override Quaternion get_TransTargetRot() { }

	// RVA: 0x5E17C58 Offset: 0x5E17C58 VA: 0x5E17C58
	private Quaternion MEJPOFAOLML() { }

	// RVA: 0x5E1B0EC Offset: 0x5E1B0EC VA: 0x5E1B0EC Slot: 24
	public virtual void RefreshState(UGCCameraConfigRepItem OKAMKMBEJOI) { }

	// RVA: 0x5E1B3C8 Offset: 0x5E1B3C8 VA: 0x5E1B3C8
	public void RefreshUGCTransition(UGCCameraConfigRepItem OKAMKMBEJOI) { }

	// RVA: 0x5E1B4EC Offset: 0x5E1B4EC VA: 0x5E1B4EC Slot: 13
	public void InitManually(CBNBAFLENJK IEPBGEAKOAF, float NPBJILOJNCK, float LBNFEMJNMDO, float ALAKLLHBBME, float NNMBFBKILKN, Vector3 HHFFAAOGFMO, GEKOLGOFKED KHBKGEFCBAG, PDIGEEPAIFN HGCEAMJPLJG, JOOIOMGCLOO JNLEFPKCEOC) { }

	// RVA: 0x5E1B5E8 Offset: 0x5E1B5E8 VA: 0x5E1B5E8 Slot: 14
	public void UninitManually() { }

	// RVA: 0x5E1B644 Offset: 0x5E1B644 VA: 0x5E1B644
	public void ClearTrans() { }

	// RVA: 0x5E1B6B0 Offset: 0x5E1B6B0 VA: 0x5E1B6B0
	public void StartZoomoutAnimation(DHCHONNLGDL MKAGLAHMEAL, float NMKHAHEDCNE, float DLLIMFMKHBO, float OGGPGOMDIIB, float MEPLENKDMBP = 5, float GDFKMJGPCME = 0) { }

	// RVA: 0x5E194A4 Offset: 0x5E194A4 VA: 0x5E194A4
	public void StopZoomOutCameraAnimation(DHCHONNLGDL MKAGLAHMEAL, bool IACANODHMHE = false) { }

	// RVA: 0x5E19EB4 Offset: 0x5E19EB4 VA: 0x5E19EB4
	private void CLCOKGHKPHA(ref float FBDNDLKLFKL, ref float DLPKPPMCMKM) { }

	// RVA: 0x5E1B794 Offset: 0x5E1B794 VA: 0x5E1B794
	public void BeginReturnFromZoomOut(DHCHONNLGDL MKAGLAHMEAL, float OGGPGOMDIIB) { }

	// RVA: 0x5E18A28 Offset: 0x5E18A28 VA: 0x5E18A28
	private void EFHHDGJINOJ(ref float BLCIEHGAINJ, ref float MFDEIIPENAO) { }

	// RVA: 0x5E0FA40 Offset: 0x5E0FA40 VA: 0x5E0FA40
	public void .ctor() { }

	// RVA: 0x5E1B838 Offset: 0x5E1B838 VA: 0x5E1B838
	private static void .cctor() { }

	// RVA: 0x5E1B8D0 Offset: 0x5E1B8D0 VA: 0x5E1B8D0
	public void <>iFixBaseProxy_OnCameraChanged() { }

	// RVA: 0x5E1B8D8 Offset: 0x5E1B8D8 VA: 0x5E1B8D8
	public void <>iFixBaseProxy_AHNNIEDBOLA() { }

	// RVA: 0x5E1B8E0 Offset: 0x5E1B8E0 VA: 0x5E1B8E0
	public void <>iFixBaseProxy_CJNDODJLACC() { }

	// RVA: 0x5E1B8E8 Offset: 0x5E1B8E8 VA: 0x5E1B8E8
	public void <>iFixBaseProxy_BPJINHEBAIB() { }

	// RVA: 0x5E1B8F0 Offset: 0x5E1B8F0 VA: 0x5E1B8F0
	public Vector3 <>iFixBaseProxy_get_TransTargetPos() { }

	// RVA: 0x5E1B8F8 Offset: 0x5E1B8F8 VA: 0x5E1B8F8
	public Quaternion <>iFixBaseProxy_get_TransTargetRot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum EFLGHMFCFLI // TypeDefIndex: 34304
{

	// Fields
	public int value__; // 0x0
	public const FollowCamera.EFLGHMFCFLI NORMAL = 0;
	public const FollowCamera.EFLGHMFCFLI SNIPER = 1;
	public const FollowCamera.EFLGHMFCFLI INROOM = 2;
}
