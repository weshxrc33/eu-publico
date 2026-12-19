// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[AddComponentMenu("")]
public class SceneEditPaintTool : MonoBehaviour // TypeDefIndex: 37521
{

	// Fields
	private Camera AEOODFGEHMI; // 0x20
	private UISceneEditGameScene DHCPCNBONJN; // 0x28
	private SceneEditAgent CBDCGCPFKHE; // 0x30
	private UIHudNewSceneEditItemPanelController DOMNDDMHMFM; // 0x38
	private static readonly string FFIHDCKMCOL; // 0x0
	public Color LassoPolyColor; // 0x40
	public Color GridLineColor; // 0x50
	public Color GridPointColor; // 0x60
	public Color LineColor; // 0x70
	private const int HJMPNHFGEPH = 10;
	private bool HBDHCOOAMCA; // 0x80
	private PEGBAEBPJGB KHHMKINIDBD; // 0x88
	private JPIBAHAECEH EOKGGDFHNJN; // 0x90
	private SceneEditPaintTool.OFHBIOACJEO DNPNMAELLBH; // 0x98
	private SceneEditPaintTool.MHJGMGPCDFF BNLLDDADKKF; // 0x9C
	private SceneEditPaintTool.MHNPHGGICNJ JFGFGDMDFGC; // 0xA0
	private SceneEditPaintTool.AIBBFHHBKNI PDIOFBLPKJF; // 0xA4
	private SceneEditPaintTool.NILNBLPIIBF MMFDIICONHO; // 0xA8
	private SceneEditPaintTool.NIIEMMLAGBB DKGDNNKBLCP; // 0xAC
	public float INTERVAL_MAX; // 0xB0
	private float KHDDONNJPIC; // 0xB4
	private float CENHDKAPOGL; // 0xB8
	private int PGCDMPOLAJB; // 0xBC
	private int CGKOMIPIIFH; // 0xC0
	private List<int> CJHKMDDBBJG; // 0xC8
	private int EHIBPHOEKGA; // 0xD0
	public SceneEditPaintTool.JIHPGEOENLD mCurPreviewIndex; // 0xD4
	private SceneEditObjectBase DAOEGNFCOIB; // 0xD8
	private SceneEditObjectBase JDNNNKOHKJP; // 0xE0
	private UIHudSceneEditPaintPanelController FAAHKHJNPML; // 0xE8
	private Vector3 FOCPMCNLCGG; // 0xF0
	private int MGFEHACBENF; // 0xFC
	private List<Vector3> PMOLOHJOHKD; // 0x100
	private List<Vector2> DBCONFKDDDJ; // 0x108
	private readonly List<Vector3> HPJOJBEJJMB; // 0x110
	private readonly List<Vector3> IDKPCCBFFNI; // 0x118
	private readonly List<Vector3> KKMHIHFAIMP; // 0x120
	public bool AutoAdjustInterval; // 0x128
	private Dictionary<int, Bounds> NFCDBHCHAED; // 0x130
	public bool mRefresh; // 0x138
	private List<Vector3> NIMJGCCFLMK; // 0x140
	private List<Vector2> FDCEBFCKJAI; // 0x148
	private Plane BGHKGENHFNM; // 0x150
	private bool HHJMGCDLFJI; // 0x160
	private bool HFBEFEHHLDD; // 0x161
	private Vector3 LBKLCKLGFOH; // 0x164
	private bool ALCNPJCJHCH; // 0x170
	private Vector3 KDOAMABNPJH; // 0x174
	private float PKIMDDOMMGL; // 0x180
	private bool DCEGMFKKNKP; // 0x184
	private float OMBCKEHOOMK; // 0x188
	private bool NIPBEJABIEN; // 0x18C
	private List<DBFNJIHFFON> PMHHHKBJMME; // 0x190
	private bool OANBCDJCFAO; // 0x198
	private uint JKKKHJEOJLA; // 0x19C
	private uint JMLIPECNDPM; // 0x1A0

	// Properties
	private Camera HDHKFAEKIMK { get; }
	private UISceneEditGameScene BADFMHKFBLL { get; }
	private SceneEditAgent CLJIGKPCAPA { get; }
	private UIHudNewSceneEditItemPanelController LAGGAMMNOCJ { get; }
	public bool OHAECFDMPIO { get; set; }
	private PEGBAEBPJGB MOEPLHNBNGM { get; }
	private JPIBAHAECEH NKMELEIHCKE { get; }
	public SceneEditPaintTool.OFHBIOACJEO BBMAJDFFBPG { get; set; }
	public SceneEditPaintTool.MHJGMGPCDFF GMBFMAMAPKF { get; set; }
	public SceneEditPaintTool.MHNPHGGICNJ HNAOFOHDOMC { get; set; }
	public SceneEditPaintTool.AIBBFHHBKNI HLFKHLOILDG { get; set; }
	public SceneEditPaintTool.NILNBLPIIBF OLOJFLJFGIB { get; set; }
	public SceneEditPaintTool.NIIEMMLAGBB IIELNCOJKOK { get; set; }
	public float OGDJAJFIGMD { get; set; }
	public float IAHAOBBLAFJ { get; set; }
	private float PLDDHICPAIK { get; }
	public List<int> KMEEHACBMCI { get; }
	public int LBPANDOEHIL { get; set; }
	public SceneEditPaintTool.JIHPGEOENLD GPHGIMNDFAP { get; set; }
	private UIHudSceneEditPaintPanelController HDFKCKMLHEM { get; }
	private List<Vector3> FFCMHONAFDM { get; }
	private List<Vector2> LNEDIAABAIP { get; }
	public bool PKDCNGAGCPO { get; set; }
	public bool AMOIPIFGKHJ { get; set; }

	// Methods

	// RVA: 0x6C28620 Offset: 0x6C28620 VA: 0x6C28620
	private Camera LBNGJDOKPBL() { }

	// RVA: 0x6C2873C Offset: 0x6C2873C VA: 0x6C2873C
	private UISceneEditGameScene PFKMCCGAFBM() { }

	// RVA: 0x6C288C4 Offset: 0x6C288C4 VA: 0x6C288C4
	private SceneEditAgent LGBKDJBKHCK() { }

	// RVA: 0x6C289D4 Offset: 0x6C289D4 VA: 0x6C289D4
	private UIHudNewSceneEditItemPanelController GKDBIICLEKP() { }

	// RVA: 0x6C28B28 Offset: 0x6C28B28 VA: 0x6C28B28
	public bool get_IsPainting() { }

	// RVA: 0x6C28B88 Offset: 0x6C28B88 VA: 0x6C28B88
	public void set_IsPainting(bool JMBIHKHIHFF) { }

	// RVA: 0x6C2913C Offset: 0x6C2913C VA: 0x6C2913C
	private PEGBAEBPJGB HINKFHAFFHP() { }

	// RVA: 0x6C292C0 Offset: 0x6C292C0 VA: 0x6C292C0
	private JPIBAHAECEH LHANABNMNOM() { }

	// RVA: 0x6C29450 Offset: 0x6C29450 VA: 0x6C29450
	public SceneEditPaintTool.OFHBIOACJEO get_CurPaintStyle() { }

	// RVA: 0x6C294B0 Offset: 0x6C294B0 VA: 0x6C294B0
	public void set_CurPaintStyle(SceneEditPaintTool.OFHBIOACJEO JMBIHKHIHFF) { }

	// RVA: 0x6C2964C Offset: 0x6C2964C VA: 0x6C2964C
	public SceneEditPaintTool.MHJGMGPCDFF get_CurCloudPaintMode() { }

	// RVA: 0x6C296AC Offset: 0x6C296AC VA: 0x6C296AC
	public void set_CurCloudPaintMode(SceneEditPaintTool.MHJGMGPCDFF JMBIHKHIHFF) { }

	// RVA: 0x6C29724 Offset: 0x6C29724 VA: 0x6C29724
	public SceneEditPaintTool.MHNPHGGICNJ get_CurBasicPaintMode() { }

	// RVA: 0x6C29784 Offset: 0x6C29784 VA: 0x6C29784
	public void set_CurBasicPaintMode(SceneEditPaintTool.MHNPHGGICNJ JMBIHKHIHFF) { }

	// RVA: 0x6C29874 Offset: 0x6C29874 VA: 0x6C29874
	public SceneEditPaintTool.AIBBFHHBKNI get_CurSolidOrHollowFlag() { }

	// RVA: 0x6C298D4 Offset: 0x6C298D4 VA: 0x6C298D4
	public void set_CurSolidOrHollowFlag(SceneEditPaintTool.AIBBFHHBKNI JMBIHKHIHFF) { }

	// RVA: 0x6C299F0 Offset: 0x6C299F0 VA: 0x6C299F0
	public SceneEditPaintTool.NILNBLPIIBF get_CurSelectShape() { }

	// RVA: 0x6C29A50 Offset: 0x6C29A50 VA: 0x6C29A50
	public void set_CurSelectShape(SceneEditPaintTool.NILNBLPIIBF JMBIHKHIHFF) { }

	// RVA: 0x6C29AC8 Offset: 0x6C29AC8 VA: 0x6C29AC8
	public SceneEditPaintTool.NIIEMMLAGBB get_CurrentState() { }

	// RVA: 0x6C29B28 Offset: 0x6C29B28 VA: 0x6C29B28
	public void set_CurrentState(SceneEditPaintTool.NIIEMMLAGBB JMBIHKHIHFF) { }

	// RVA: 0x6C2AB70 Offset: 0x6C2AB70 VA: 0x6C2AB70
	public float get_mXInterval() { }

	// RVA: 0x6C2ABD0 Offset: 0x6C2ABD0 VA: 0x6C2ABD0
	public void set_mXInterval(float JMBIHKHIHFF) { }

	// RVA: 0x6C2B74C Offset: 0x6C2B74C VA: 0x6C2B74C
	public float get_mZInterval() { }

	// RVA: 0x6C2B7AC Offset: 0x6C2B7AC VA: 0x6C2B7AC
	public void set_mZInterval(float JMBIHKHIHFF) { }

	// RVA: 0x6C2B9C8 Offset: 0x6C2B9C8 VA: 0x6C2B9C8
	private float FJKAAKNCNCK() { }

	// RVA: 0x6C2BA28 Offset: 0x6C2BA28 VA: 0x6C2BA28
	public List<int> get_CurSelectItemIDs() { }

	// RVA: 0x6C2BA88 Offset: 0x6C2BA88 VA: 0x6C2BA88
	public int get_CurrentThemeID() { }

	// RVA: 0x6C2BAE8 Offset: 0x6C2BAE8 VA: 0x6C2BAE8
	public void set_CurrentThemeID(int JMBIHKHIHFF) { }

	// RVA: 0x6C2BC2C Offset: 0x6C2BC2C VA: 0x6C2BC2C
	public SceneEditPaintTool.JIHPGEOENLD get_CurPreviewIndex() { }

	// RVA: 0x6C2BC8C Offset: 0x6C2BC8C VA: 0x6C2BC8C
	public void set_CurPreviewIndex(SceneEditPaintTool.JIHPGEOENLD JMBIHKHIHFF) { }

	// RVA: 0x6C29548 Offset: 0x6C29548 VA: 0x6C29548
	private UIHudSceneEditPaintPanelController AILFOLANKFK() { }

	// RVA: 0x6C2C110 Offset: 0x6C2C110 VA: 0x6C2C110
	private void Update() { }

	// RVA: 0x6C2C5A4 Offset: 0x6C2C5A4 VA: 0x6C2C5A4
	private void LMPCENCEHBB() { }

	// RVA: 0x6C2C8C4 Offset: 0x6C2C8C4 VA: 0x6C2C8C4
	private void JLOEPMJFPEA() { }

	// RVA: 0x6C2CD90 Offset: 0x6C2CD90 VA: 0x6C2CD90
	private void FONKPCBDIGD() { }

	// RVA: 0x6C2D620 Offset: 0x6C2D620 VA: 0x6C2D620
	private void GJDBBJGHNLF(Vector3 NFMGOMILCBB) { }

	// RVA: 0x6C2D18C Offset: 0x6C2D18C VA: 0x6C2D18C
	private void JJKNOCMCHGC() { }

	// RVA: 0x6C2D0AC Offset: 0x6C2D0AC VA: 0x6C2D0AC
	private void GLNLLIHIDHA() { }

	// RVA: 0x6C2DCD4 Offset: 0x6C2DCD4 VA: 0x6C2DCD4
	private void EJPNDIIJAPM() { }

	// RVA: 0x6C2E3B8 Offset: 0x6C2E3B8 VA: 0x6C2E3B8
	private void NOIGICOLEKM(Vector3 MMIFKFMIBIK, Vector3 ANPCGHOFPHH) { }

	// RVA: 0x6C2F000 Offset: 0x6C2F000 VA: 0x6C2F000
	private void BPBINGIMGJO(Vector3 MMIFKFMIBIK, Vector3 ANPCGHOFPHH) { }

	// RVA: 0x6C2EB5C Offset: 0x6C2EB5C VA: 0x6C2EB5C
	private void IJHOGJIGMJA(Vector3 MMIFKFMIBIK, Vector3 ANPCGHOFPHH) { }

	// RVA: 0x6C2E9E0 Offset: 0x6C2E9E0 VA: 0x6C2E9E0
	private void NCDAJBGPLBF(Vector3 MMIFKFMIBIK, Vector3 ANPCGHOFPHH) { }

	// RVA: 0x6C2ADEC Offset: 0x6C2ADEC VA: 0x6C2ADEC
	private void IBKJKOOKLJI(bool BEAHEMMLFFO, List<Vector3> AFBLPPIDLBP) { }

	// RVA: 0x6C2B44C Offset: 0x6C2B44C VA: 0x6C2B44C
	private void OGLEJABNELF(List<Vector3> AFBLPPIDLBP) { }

	// RVA: 0x6C2F270 Offset: 0x6C2F270 VA: 0x6C2F270
	private void PDOJPLJFDID() { }

	// RVA: 0x6C2F9A0 Offset: 0x6C2F9A0 VA: 0x6C2F9A0
	private void OIFFIMKOONL() { }

	// RVA: 0x6C2FA64 Offset: 0x6C2FA64 VA: 0x6C2FA64
	private void KNCBLEHGCJM(bool GJCPOOADODF) { }

	// RVA: 0x6C2CFB4 Offset: 0x6C2CFB4 VA: 0x6C2CFB4
	private void JLKAIEHFEAD(bool AKLPJKEJBIE = true) { }

	// RVA: 0x6C2FAF4 Offset: 0x6C2FAF4 VA: 0x6C2FAF4
	public void ChangeSelectItem(int MGLNGCPFCNP) { }

	// RVA: 0x6C30340 Offset: 0x6C30340 VA: 0x6C30340
	public void AddSelectItem(int MGLNGCPFCNP) { }

	// RVA: 0x6C30700 Offset: 0x6C30700 VA: 0x6C30700
	public void RemoveSelectItem(int MGLNGCPFCNP) { }

	// RVA: 0x6C30018 Offset: 0x6C30018 VA: 0x6C30018
	public Bounds GetItemBounds(int MGLNGCPFCNP) { }

	// RVA: 0x6C2FEB0 Offset: 0x6C2FEB0 VA: 0x6C2FEB0
	private bool PABCIHJNGDA(int CHKNJEHEIIM) { }

	// RVA: 0x6C30984 Offset: 0x6C30984 VA: 0x6C30984
	public void ConfirmGenerateItems() { }

	// RVA: 0x6C30E40 Offset: 0x6C30E40 VA: 0x6C30E40
	private void FGCNMFKLHFO(SceneEditPaintTool.JIHPGEOENLD KDCPGLIAMLI) { }

	// RVA: 0x6C30F7C Offset: 0x6C30F7C VA: 0x6C30F7C
	private void CNAJGFHKOBH(bool LECGLOKJGPI) { }

	// RVA: 0x6C31110 Offset: 0x6C31110 VA: 0x6C31110
	private void OnDestroy() { }

	// RVA: 0x6C31190 Offset: 0x6C31190 VA: 0x6C31190
	public void TryPaintPreview() { }

	// RVA: 0x6C3143C Offset: 0x6C3143C VA: 0x6C3143C
	public void OnAsyncCreateNormalPrefabFinished(GEvent BHALEMFNGJN) { }

	// RVA: 0x6C29C18 Offset: 0x6C29C18 VA: 0x6C29C18
	private void JGNBDOICIHD() { }

	// RVA: 0x6C29DE8 Offset: 0x6C29DE8 VA: 0x6C29DE8
	private void FKFMFKPJDKJ() { }

	// RVA: 0x6C2A054 Offset: 0x6C2A054 VA: 0x6C2A054
	private void CKJKGPMLNEA() { }

	// RVA: 0x6C2A19C Offset: 0x6C2A19C VA: 0x6C2A19C
	private void CJJACIPPBDE() { }

	// RVA: 0x6C2A7A8 Offset: 0x6C2A7A8 VA: 0x6C2A7A8
	private void ENACJDJOGJL() { }

	// RVA: 0x6C2A9EC Offset: 0x6C2A9EC VA: 0x6C2A9EC
	private void OGGMOKLKJPL() { }

	// RVA: 0x6C28C74 Offset: 0x6C28C74 VA: 0x6C28C74
	public void OnPaintModeChange() { }

	// RVA: 0x6C2BE54 Offset: 0x6C2BE54 VA: 0x6C2BE54
	private void JCOEAKIEHKO() { }

	// RVA: 0x6C2B3EC Offset: 0x6C2B3EC VA: 0x6C2B3EC
	private List<Vector3> MLMPABIDNOG() { }

	// RVA: 0x6C2ED68 Offset: 0x6C2ED68 VA: 0x6C2ED68
	private List<Vector2> GFLKKNECNGK() { }

	// RVA: 0x6C2DA74 Offset: 0x6C2DA74 VA: 0x6C2DA74
	private void OLKEBHMFGMD(Vector3 DLIMBEGFDEC) { }

	// RVA: 0x6C2EE78 Offset: 0x6C2EE78 VA: 0x6C2EE78
	private void GBJENIMAFAA(List<Vector3> AFBLPPIDLBP) { }

	// RVA: 0x6C2D994 Offset: 0x6C2D994 VA: 0x6C2D994
	private void ICEOPDDDIKE(int MMIFKFMIBIK, int ANPCGHOFPHH) { }

	// RVA: 0x6C2D8D4 Offset: 0x6C2D8D4 VA: 0x6C2D8D4
	private int CDCDKIBBIKC() { }

	// RVA: 0x6C2EDC8 Offset: 0x6C2EDC8 VA: 0x6C2EDC8
	private void FBCPPPALGFN() { }

	// RVA: 0x6C2D04C Offset: 0x6C2D04C VA: 0x6C2D04C
	public bool get_IsExccedMaxS() { }

	// RVA: 0x6C2DC5C Offset: 0x6C2DC5C VA: 0x6C2DC5C
	public void set_IsExccedMaxS(bool JMBIHKHIHFF) { }

	// RVA: 0x6C2C250 Offset: 0x6C2C250 VA: 0x6C2C250
	public void CheckTouch() { }

	// RVA: 0x6C31F80 Offset: 0x6C31F80 VA: 0x6C31F80
	public bool CheckHitUi(Vector2 NAMFLEDCGNB) { }

	// RVA: 0x6C32094 Offset: 0x6C32094 VA: 0x6C32094
	private bool FJPFNPLOJPJ(Vector3 KBCGOIADFAF, ref Vector3 OLFGECFOMAM) { }

	// RVA: 0x6C32270 Offset: 0x6C32270 VA: 0x6C32270
	public bool get_IsDuringAIReq() { }

	// RVA: 0x6C3154C Offset: 0x6C3154C VA: 0x6C3154C
	public void set_IsDuringAIReq(bool JMBIHKHIHFF) { }

	// RVA: 0x6C316B8 Offset: 0x6C316B8 VA: 0x6C316B8
	public void InitRefreshCnt() { }

	// RVA: 0x6C322D0 Offset: 0x6C322D0 VA: 0x6C322D0
	public void RegisterRefreshCount() { }

	// RVA: 0x6C3171C Offset: 0x6C3171C VA: 0x6C3171C
	private void KLNFEHADCCL() { }

	// RVA: 0x6C32358 Offset: 0x6C32358 VA: 0x6C32358
	public void .ctor() { }

	// RVA: 0x6C32770 Offset: 0x6C32770 VA: 0x6C32770
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x6C327DC Offset: 0x6C327DC VA: 0x6C327DC
	private void BNBIBJECHOF() { }

	[CompilerGenerated]
	// RVA: 0x6C327E4 Offset: 0x6C327E4 VA: 0x6C327E4
	private void IENDFNDDEIN(HttpErrorCode BACIFGIHAPG, object EHCBDMGNKPE) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OFHBIOACJEO // TypeDefIndex: 37512
{

	// Fields
	public int value__; // 0x0
	public const SceneEditPaintTool.OFHBIOACJEO Basic = 0;
	public const SceneEditPaintTool.OFHBIOACJEO Cloud = 1;
	public const SceneEditPaintTool.OFHBIOACJEO Race = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MHJGMGPCDFF // TypeDefIndex: 37513
{

	// Fields
	public int value__; // 0x0
	public const SceneEditPaintTool.MHJGMGPCDFF Official = 0;
	public const SceneEditPaintTool.MHJGMGPCDFF Customize = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MHNPHGGICNJ // TypeDefIndex: 37514
{

	// Fields
	public int value__; // 0x0
	public const SceneEditPaintTool.MHNPHGGICNJ Single = 0;
	public const SceneEditPaintTool.MHNPHGGICNJ Multiple = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NIIEMMLAGBB // TypeDefIndex: 37515
{

	// Fields
	public int value__; // 0x0
	public const SceneEditPaintTool.NIIEMMLAGBB Pending = 0;
	public const SceneEditPaintTool.NIIEMMLAGBB Before = 1;
	public const SceneEditPaintTool.NIIEMMLAGBB Painting = 2;
	public const SceneEditPaintTool.NIIEMMLAGBB AfterPainting = 3;
	public const SceneEditPaintTool.NIIEMMLAGBB Generating = 4;
	public const SceneEditPaintTool.NIIEMMLAGBB Generated = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AIBBFHHBKNI // TypeDefIndex: 37516
{

	// Fields
	public int value__; // 0x0
	public const SceneEditPaintTool.AIBBFHHBKNI Solid = 0;
	public const SceneEditPaintTool.AIBBFHHBKNI Hollow = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum NILNBLPIIBF // TypeDefIndex: 37517
{

	// Fields
	public int value__; // 0x0
	public const SceneEditPaintTool.NILNBLPIIBF None = 0;
	public const SceneEditPaintTool.NILNBLPIIBF Square = 1;
	public const SceneEditPaintTool.NILNBLPIIBF Triangle = 2;
	public const SceneEditPaintTool.NILNBLPIIBF Circle = 3;
	public const SceneEditPaintTool.NILNBLPIIBF Custom = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum JIHPGEOENLD // TypeDefIndex: 37518
{

	// Fields
	public int value__; // 0x0
	public const SceneEditPaintTool.JIHPGEOENLD Preview1 = 0;
	public const SceneEditPaintTool.JIHPGEOENLD Preview2 = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FADMCHFAIOF // TypeDefIndex: 37519
{

	// Fields
	public int MGLNGCPFCNP; // 0x10

	// Methods

	// RVA: 0x6C306F8 Offset: 0x6C306F8 VA: 0x6C306F8
	public void .ctor() { }

	// RVA: 0x6C3308C Offset: 0x6C3308C VA: 0x6C3308C
	internal bool CPGHONAFAPJ(int ELODGGGIDLK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class IDABHLCPPOM // TypeDefIndex: 37520
{

	// Fields
	public int MGLNGCPFCNP; // 0x10

	// Methods

	// RVA: 0x6C3097C Offset: 0x6C3097C VA: 0x6C3097C
	public void .ctor() { }

	// RVA: 0x6C3309C Offset: 0x6C3309C VA: 0x6C3309C
	internal bool MNAAOIBODOP(int ELODGGGIDLK) { }
}
