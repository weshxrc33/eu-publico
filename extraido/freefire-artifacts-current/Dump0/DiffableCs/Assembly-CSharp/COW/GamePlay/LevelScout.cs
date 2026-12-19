// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelScout : BaseLevelObject // TypeDefIndex: 35837
{

	// Fields
	private const float OHENBCPBPAG = 0.25;
	public Transform ColRoot; // 0x138
	private GameObject PJGADIODANL; // 0x140
	private ResourceID JIPHELOHIGP; // 0x148
	private ModelScout BACAOLJPCMO; // 0x150
	public bool EnableIndependentLeftInput; // 0x158
	private float APEACHFKFAG; // 0x15C
	private float MLOPOMILAMP; // 0x160
	private OCALEEBHCFC ADAINPMFBAO; // 0x168
	private float GJBLBBNALDK; // 0x170
	private float BEGOKAGHIFD; // 0x174
	private float AEBMGOPAMEI; // 0x178
	private float DBBMBIFJKBM; // 0x17C
	private float ENGGGCJDPNE; // 0x180
	private float DEGFIJDNFHO; // 0x184
	private Vector3 DMCIMHICILO; // 0x188
	private Vector3 EAFDACGOAJD; // 0x194
	private float BEGNACNCFJL; // 0x1A0
	private bool KBMLKLAPHFO; // 0x1A4
	private float HECHBPGOFOA; // 0x1A8
	private Vector3 OBOOPFAJJLM; // 0x1AC
	private uint LFPBCHGDIGB; // 0x1B8
	private string IJPEFHCMEAH; // 0x1C0
	private string DHOOJCHOPKI; // 0x1C8
	private uint CLPJGEHJFGP; // 0x1D0
	private uint BMMHJBGOPJH; // 0x1D4
	private string MDMBOMNNGLH; // 0x1D8
	private string KIMHIMBFLMP; // 0x1E0
	private string KLBIPLKHGLF; // 0x1E8
	private string GHOHMIPDPBN; // 0x1F0
	private string GCECEENBAAB; // 0x1F8
	private HMGPJFPFGNN LOLDBHMOLFL; // 0x200
	private const uint COBMJCCPCMK = 3;
	private float IDANPJKAPCJ; // 0x218
	private float LGDHEABFLMF; // 0x21C
	private float LDNJHHKCMPC; // 0x220
	private Vector3 ACCPGGGAELL; // 0x224
	private bool FIFDEFBOLDL; // 0x230
	private bool MPIIIBMPLEE; // 0x231
	private uint BBLANANJIAG; // 0x234
	private Vector3 GJLGGLOALIN; // 0x238
	private uint AILBGIAMODD; // 0x244
	private static LevelScout.JBBIJOLGDOA LMMIJEBMEFH; // 0x0
	private LevelScout.FNIOKOCMLBN IDAGHNBHDMD; // 0x248
	private CharacterController MGHJPCPAODA; // 0x250
	private byte MMNIOMLAOCA; // 0x258
	private bool AMBMNCOGOHA; // 0x259
	private uint BKBPPBBGLHF; // 0x25C
	private LevelMovePlatform ANCFFNKFOOD; // 0x260
	private readonly List<Collider> DFNHKMPKEMM; // 0x268
	private Vector3 OILNPCGNIEO; // 0x270
	private Quaternion CDPLMLLOOFB; // 0x27C
	private Quaternion NLCAFGHIOAK; // 0x28C

	// Properties
	public float AKDKIFAGKNI { get; }
	public float DFKKJJDLMAM { get; }
	public bool GJHAOCAKEJL { get; }
	public byte HOMDKDLNNKD { get; }
	public HMGPJFPFGNN EKHJCNJNHAC { get; }
	public bool NMKEAOCBKJO { get; }
	private bool EKPJIEEGEGG { get; }
	private bool NHLIKAJNFEI { get; }

	// Methods

	// RVA: 0x654A874 Offset: 0x654A874 VA: 0x654A874
	public float get_SteeringSensitivityLeft() { }

	// RVA: 0x654A8D4 Offset: 0x654A8D4 VA: 0x654A8D4
	public float get_SteeringSensitivityRight() { }

	// RVA: 0x654A934 Offset: 0x654A934 VA: 0x654A934
	public bool get_HasGravity() { }

	// RVA: 0x654AA20 Offset: 0x654AA20 VA: 0x654AA20
	public byte get_SubType() { }

	// RVA: 0x654AA80 Offset: 0x654AA80 VA: 0x654AA80
	public HMGPJFPFGNN get_OwnerID() { }

	// RVA: 0x654AAEC Offset: 0x654AAEC VA: 0x654AAEC
	public bool get_EnemyInRange() { }

	// RVA: 0x654AB4C Offset: 0x654AB4C VA: 0x654AB4C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x654ABD4 Offset: 0x654ABD4 VA: 0x654ABD4 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x654AE84 Offset: 0x654AE84 VA: 0x654AE84 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x654AEE4 Offset: 0x654AEE4 VA: 0x654AEE4 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x654B230 Offset: 0x654B230 VA: 0x654B230
	private void FGBMADLBHDD(LANLNOMADGE HKFDKOHDDEG) { }

	// RVA: 0x654CCCC Offset: 0x654CCCC VA: 0x654CCCC
	public void BindScout() { }

	// RVA: 0x654CF50 Offset: 0x654CF50 VA: 0x654CF50
	public void UnBindScout() { }

	// RVA: 0x654BF4C Offset: 0x654BF4C VA: 0x654BF4C
	private void IOIODEJHOFG(BBBMFGPAHNI LPKAPIJDKBH) { }

	// RVA: 0x654D228 Offset: 0x654D228 VA: 0x654D228 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x654C334 Offset: 0x654C334 VA: 0x654C334
	private void FLJNLCEJLPP(FECPAPGHMBB HKFDKOHDDEG, uint OPDKCEKJAFJ) { }

	// RVA: 0x654C4D8 Offset: 0x654C4D8 VA: 0x654C4D8
	private void ICONPCNACMN(FECPAPGHMBB HKFDKOHDDEG, uint OCDECJBMPGO) { }

	// RVA: 0x654DA14 Offset: 0x654DA14 VA: 0x654DA14 Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x654E184 Offset: 0x654E184 VA: 0x654E184 Slot: 66
	protected override bool IHLJJJILIDE() { }

	// RVA: 0x654E1EC Offset: 0x654E1EC VA: 0x654E1EC Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x654E838 Offset: 0x654E838 VA: 0x654E838 Slot: 67
	public override void UpdateAimRotation() { }

	// RVA: 0x654EBEC Offset: 0x654EBEC VA: 0x654EBEC
	public void UpdateMove(float JGPEBEGNBGC, float JFNNEFJACOK, Vector3 ENGPMANLEAP, Vector3 ACFDFABHNBL, PPIFGOJDFNE NHLOCNKDAJN, bool HFIMIIIPGAO) { }

	// RVA: 0x654F598 Offset: 0x654F598 VA: 0x654F598
	private void DJAIAAGKEMI(uint KLBIJPLNJMD) { }

	// RVA: 0x654FA44 Offset: 0x654FA44 VA: 0x654FA44
	private void KMKKLCCLJKK(Vector3 OIKPMIBBHDF, Vector3 ACFDFABHNBL) { }

	// RVA: 0x654F75C Offset: 0x654F75C VA: 0x654F75C
	private void LBFLOAEGFKA(ref Vector3 IPGGFNPPJNF) { }

	// RVA: 0x654F204 Offset: 0x654F204 VA: 0x654F204
	private void ICBHMBEJPCM(PPIFGOJDFNE NHLOCNKDAJN) { }

	// RVA: 0x654F35C Offset: 0x654F35C VA: 0x654F35C
	public void UpdateCameraOffset() { }

	// RVA: 0x654E458 Offset: 0x654E458 VA: 0x654E458
	private bool JOIGLBOBJDE() { }

	// RVA: 0x6550014 Offset: 0x6550014 VA: 0x6550014
	private float NDGLIPNBICG() { }

	// RVA: 0x6550090 Offset: 0x6550090 VA: 0x6550090
	public Vector3 GetCameraOffset() { }

	// RVA: 0x65500FC Offset: 0x65500FC VA: 0x65500FC
	public float GetCameraFOV() { }

	// RVA: 0x65501B0 Offset: 0x65501B0 VA: 0x65501B0
	public Vector3 GetCameraEulerAngle() { }

	// RVA: 0x655021C Offset: 0x655021C VA: 0x655021C
	public string GetMapIconName() { }

	// RVA: 0x654FDF0 Offset: 0x654FDF0 VA: 0x654FDF0
	private void APEBIAABAKE() { }

	// RVA: 0x654E074 Offset: 0x654E074 VA: 0x654E074
	public DHICFLBLEIG GetState() { }

	// RVA: 0x654D114 Offset: 0x654D114 VA: 0x654D114
	public byte GetForceFieldHitCnt() { }

	// RVA: 0x655037C Offset: 0x655037C VA: 0x655037C
	private void KGJLOKKKJCL(byte EPFIBCFCEIM, byte MIGJDKNOKIF) { }

	// RVA: 0x6550488 Offset: 0x6550488 VA: 0x6550488
	private void NMAOJIFFCHK(uint LACODHIAJGG, uint DOIIBHPLFBA) { }

	// RVA: 0x6550678 Offset: 0x6550678 VA: 0x6550678
	public uint GetCurHP() { }

	// RVA: 0x655078C Offset: 0x655078C VA: 0x655078C
	public uint GetMaxHP() { }

	// RVA: 0x65507EC Offset: 0x65507EC VA: 0x65507EC Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x654DE0C Offset: 0x654DE0C VA: 0x654DE0C
	private ResourceID PALJEPIBAIC() { }

	// RVA: 0x6550CDC Offset: 0x6550CDC VA: 0x6550CDC
	private bool OFDHPDCFOFA() { }

	// RVA: 0x655027C Offset: 0x655027C VA: 0x655027C
	private bool PHGPDOIHKPG() { }

	// RVA: 0x654D6F0 Offset: 0x654D6F0 VA: 0x654D6F0
	private void CEMFPFNNPEF() { }

	// RVA: 0x654D880 Offset: 0x654D880 VA: 0x654D880
	private void AFOJKIABHGK(FECPAPGHMBB HKFDKOHDDEG) { }

	// RVA: 0x6550A38 Offset: 0x6550A38 VA: 0x6550A38
	private bool KOAJMMMKCOH() { }

	// RVA: 0x6551074 Offset: 0x6551074 VA: 0x6551074
	private void OnTriggerEnter(Collider IOKLCGOOKLO) { }

	// RVA: 0x6551384 Offset: 0x6551384 VA: 0x6551384
	private void OnTriggerStay(Collider IOKLCGOOKLO) { }

	// RVA: 0x65510E0 Offset: 0x65510E0 VA: 0x65510E0
	private void HNPCOFOGOKL(Collider IOKLCGOOKLO) { }

	// RVA: 0x65513F0 Offset: 0x65513F0 VA: 0x65513F0
	private void OnTriggerExit(Collider IOKLCGOOKLO) { }

	// RVA: 0x6551598 Offset: 0x6551598 VA: 0x6551598
	private void GLFDBIGBAJN() { }

	// RVA: 0x6551964 Offset: 0x6551964 VA: 0x6551964
	public void PrepareMoveOnPlatform() { }

	// RVA: 0x6551AEC Offset: 0x6551AEC VA: 0x6551AEC
	private void HIILFDGIGBK() { }

	// RVA: 0x6551D60 Offset: 0x6551D60 VA: 0x6551D60
	private void NGJJCMONIDO() { }

	// RVA: 0x654FC58 Offset: 0x654FC58 VA: 0x654FC58
	private void OGLBIJOMABN() { }

	// RVA: 0x654C8AC Offset: 0x654C8AC VA: 0x654C8AC
	private void NNDAKIMLNMA(uint EOPKEGHFIOD, Vector3 DDJNJHKNOED, Quaternion PKBAEGBAOEG) { }

	// RVA: 0x6552024 Offset: 0x6552024 VA: 0x6552024
	private void FPCLEEOEIMM() { }

	// RVA: 0x6552160 Offset: 0x6552160 VA: 0x6552160
	private void BEEEFCDGMFF(uint EOPKEGHFIOD, Vector3 DDJNJHKNOED, Quaternion PKBAEGBAOEG) { }

	// RVA: 0x654CA6C Offset: 0x654CA6C VA: 0x654CA6C
	private void PAHMGAFIPFD(uint EOPKEGHFIOD, LevelMovePlatform BIIOBHGCFCJ, Vector3 BBCGLIMFBBM, Quaternion MDIMKDJGGDP) { }

	// RVA: 0x6550D3C Offset: 0x6550D3C VA: 0x6550D3C
	private bool IONFJBMHFNM() { }

	// RVA: 0x6552414 Offset: 0x6552414 VA: 0x6552414
	public void .ctor() { }

	// RVA: 0x6552680 Offset: 0x6552680 VA: 0x6552680
	private static void .cctor() { }

	// RVA: 0x6552708 Offset: 0x6552708 VA: 0x6552708
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6552710 Offset: 0x6552710 VA: 0x6552710
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x6552718 Offset: 0x6552718 VA: 0x6552718
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6552720 Offset: 0x6552720 VA: 0x6552720
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6552728 Offset: 0x6552728 VA: 0x6552728
	public void <>iFixBaseProxy_OnModelShowed() { }

	// RVA: 0x6552730 Offset: 0x6552730 VA: 0x6552730
	public bool <>iFixBaseProxy_IHLJJJILIDE() { }

	// RVA: 0x6552738 Offset: 0x6552738 VA: 0x6552738
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x6552740 Offset: 0x6552740 VA: 0x6552740
	public void <>iFixBaseProxy_UpdateAimRotation() { }

	// RVA: 0x6552748 Offset: 0x6552748 VA: 0x6552748
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DLELIGPICPB // TypeDefIndex: 35833
{

	// Fields
	public Vector3 HGIAMANHDKA; // 0x10
	public Vector3 BHOMMIMDNHN; // 0x1C
	public PPIFGOJDFNE BJLOEEINDGK; // 0x28
	public bool NIDLPPBKGFJ; // 0x2C

	// Methods

	// RVA: 0x6552750 Offset: 0x6552750 VA: 0x6552750
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class JBBIJOLGDOA : GEvent // TypeDefIndex: 35834
{

	// Fields
	public uint DHJPFGDCCMJ; // 0x10
	public string JDACPMIOGGI; // 0x18
	public float JHPDJHAJHBP; // 0x20
	public float DLIJKMDIEKF; // 0x24

	// Methods

	// RVA: 0x654CEAC Offset: 0x654CEAC VA: 0x654CEAC
	public void ABHCFALJGHO(uint IHBAFMDIGGA, string FIDFAKJDFDK, float HKAPBPDPCMH, float ABJMEEJAPDC) { }

	// RVA: 0x6552700 Offset: 0x6552700 VA: 0x6552700
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 35835
{

	// Fields
	public Vector3 ANAIGJIFOAK; // 0x24
	public Vector3 NKJJDGNCAMB; // 0x30
	public Quaternion EENNOFPPBCF; // 0x3C
	public Quaternion NAOHCOCPGBI; // 0x4C
	public uint EDBPLHOCICE; // 0x5C
	public Vector3 DLDCKELNFOG; // 0x60
	public Quaternion PEFEJLHJJLP; // 0x6C
	public LevelMovePlatform ALBJFEEMKJB; // 0x80

	// Methods

	// RVA: 0x654CA64 Offset: 0x654CA64 VA: 0x654CA64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum KKGDPGDLKNP // TypeDefIndex: 35836
{

	// Fields
	public int value__; // 0x0
	public const LevelScout.KKGDPGDLKNP Create = 0;
	public const LevelScout.KKGDPGDLKNP Remove = 1;
	public const LevelScout.KKGDPGDLKNP Update = 2;
	public const LevelScout.KKGDPGDLKNP ForceSync = 3;
}
