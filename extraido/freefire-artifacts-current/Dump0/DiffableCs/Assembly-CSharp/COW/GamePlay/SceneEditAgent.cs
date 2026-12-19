// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class SceneEditAgent : MonoBehaviour, JOOIOMGCLOO // TypeDefIndex: 37356
{

	// Fields
	public Vector3 WorldCenter; // 0x20
	public Vector3 CameraOriginalPos; // 0x2C
	private Transform FOMFGJIOCGB; // 0x38
	private Vector3 GMGMPJMNIDJ; // 0x40
	private Quaternion HDLBCJOCLCF; // 0x4C
	public SceneEditObjectBase m_LastSelectedObj; // 0x60
	private SceneEditOutlineOrderManager EMFFLAFEFCA; // 0x68
	private Dictionary<uint, ItemEditAttributeBaseConfig> CMCFNHLJJBG; // 0x70
	private Dictionary<uint, List<ItemEditAttributeUIData>> OIGLMFAEMOB; // 0x78
	private Dictionary<uint, ItemFunctionAttributeBaseConfig> PPLHKLKPEEO; // 0x80
	public NMGHMFAMKIK AddType; // 0x88
	private EUGCAssetProviderType AJAIDEGINCE; // 0x8C
	private IGADFDKGMEI FEIMNJEDCIL; // 0x90
	private SceneEditPrefabConfigData GIDKFLODLOE; // 0x98
	private SceneEditObjectBase LFNGBAJMCMO; // 0xA0
	private List<SceneEditObjectBase> OMPPIKEPPOJ; // 0xA8
	public List<OHNFCPGJHGJ> OperateRecord; // 0xB0
	public List<OHNFCPGJHGJ> ModifyRecord; // 0xB8
	private FNLJOBCJLML GJNJJABPJJO; // 0xC0
	private SceneEditGridMesh GNJMAGDCIBG; // 0xC8
	private SceneEditPaintTool CHFMAAHEAPA; // 0xD0
	private DDALCFDMGGP HEAGENJJIPD; // 0xD8
	private SceneEditBoxSelectTool OHAPMGAEMJE; // 0xE0
	private bool MBIJHIOJMCK; // 0xE8
	private bool JEDDNCIDKIO; // 0xE9
	private bool MLHFHFMGCMD; // 0xEA
	private NNGLKNHGGFE NBBNDJGCCMG; // 0xEC
	[CompilerGenerated]
	private bool <KHFOBBHIOIM>k__BackingField; // 0xF0
	private bool DBFOKMAPNBO; // 0xF1
	private KAOLGHLDAKI JKNAENACGFP; // 0xF4
	private AJKAEGHPPCJ OIHKPIAHIBD; // 0xF8
	private float LIJGCFNHKMB; // 0xFC
	private float IAHIKFJPENH; // 0x100
	private float EKLCBGMNGLJ; // 0x104
	private Player ICODDCNGODG; // 0x108
	private BNOIPMIBMLF CGJLCJNDNOO; // 0x110
	private GameObject HIKDDABBGID; // 0x118
	private float KALAOPFPAGH; // 0x120
	private float KAFGAPKFEBC; // 0x124
	private UIModelSceneEdit BACAOLJPCMO; // 0x128
	private SceneEditObjectBase HLNLDCGKEDE; // 0x130
	private SceneEditObjectBase OEPGEBMCMCF; // 0x138
	private SceneEditObjectBase GCHJDJLGOAN; // 0x140
	[CompilerGenerated]
	private List<SceneEditObjectBase> <GKMNDMONJFK>k__BackingField; // 0x148
	private bool GJJBCAFFFPP; // 0x150
	private bool LPFEDCJJMDI; // 0x151
	private bool BBEECOJNAEL; // 0x152
	private bool NHHNLGAGEFH; // 0x153
	private bool KCLBEGDAKCC; // 0x154
	public Vector2 DragObjOffset; // 0x158
	private Camera HAOKEMHFCMJ; // 0x160
	private TransformGizmo LBHLADBHNIK; // 0x168
	private bool CDNHPLKELPO; // 0x170
	private bool HGMACFACAIP; // 0x171
	private Vector2 JAFLKFDACCB; // 0x174
	private bool CBKBMAMNDHI; // 0x17C
	private SceneEditAgent.BMBNOJKJDPC KKHJHBKPBKK; // 0x180
	private SceneEditObjectBase OHLPDAJEHMF; // 0x188
	private float KBPOKEPBICJ; // 0x190
	private SceneEditObjectBase ACCAEAFFLEK; // 0x198
	private bool AINIGOBEALG; // 0x1A0
	private EAdjustType EGOBBHKFNKC; // 0x1A4
	private bool HFJFEGBECGA; // 0x1A8
	private bool DDDBCJCHAEF; // 0x1A9
	private bool ABBBGJCACMA; // 0x1AA
	private bool BKLGLAFCHIF; // 0x1AB
	private uint ABACLNGNGBH; // 0x1AC
	private HashSet<string> IINKMDKPNIL; // 0x1B0
	private HashSet<uint> KHEEAGPGNHA; // 0x1B8
	private List<ItemEditAttributeCacheValueBase> NPKECAAKCAG; // 0x1C0
	private Coroutine CNMBEFHGBAN; // 0x1C8
	private Coroutine ELMIKPDJJPH; // 0x1D0
	private List<SceneEditObjectBase> NNDPGAKMPIL; // 0x1D8
	private EPHHCBBLIPF FNCOPMGOGOD; // 0x1E0
	private UserControlHandler IGIKKAGJLHJ; // 0x1E8
	private bool DOLINMKEMCC; // 0x1F0
	private bool BKIFDBFLMND; // 0x1F1
	private bool DDODIGFHNIJ; // 0x1F2
	private bool EGHIDGFOFGC; // 0x1F3
	private bool CAEHOFBPIHJ; // 0x1F4
	private bool NEPCHDBMKNJ; // 0x1F5
	private bool HBALNIFGBJE; // 0x1F6
	private bool KPKNHHLCEJO; // 0x1F7
	private bool JPEGDHKDJMH; // 0x1F8
	public bool IsScaling; // 0x1F9
	private float HKEEEPEFFCI; // 0x1FC
	private const float AIGCHADAEKG = 326;
	private const float COHBAGKJDLI = 300;
	private const float IDANCLBFKLN = 5;
	private UserControlHandler OPOEIOCBEBL; // 0x200
	private Vector3 KLDPGKJILJA; // 0x208
	private Vector3 LHBKAJCFFLL; // 0x214
	private Quaternion FOGEFBFGMNC; // 0x220
	private Quaternion HJBFFAPDGMH; // 0x230
	private float NMECKCCKAAL; // 0x240
	private float HGCOKCAEFJM; // 0x244
	private SceneEditAgent.OOICDKJCPFM ACMDBDBGMIA; // 0x248

	// Properties
	public uint OCKKLNMGACE { get; }
	public int KKMPGPBPNNA { get; }
	public int GNDAOHGCEMK { get; }
	public int OBDGCDNCGHN { get; }
	public int NLJLKIONEJM { get; }
	public Transform NCCCJCPDNBB { get; }
	public SceneEditOutlineOrderManager EINJEOKKANC { get; }
	public FNLJOBCJLML IPGEAFIEIOL { get; }
	public SceneEditGridMesh NECPPNPJNCE { get; }
	public SceneEditPaintTool ICBCNMCCAEP { get; }
	public DDALCFDMGGP DDALCFDMGGP { get; set; }
	public SceneEditBoxSelectTool PEGELJLNGBI { get; }
	public bool BALEAENFOJD { get; set; }
	public bool GIGLCJAFNOK { get; set; }
	public bool JAEJJHJJPHO { get; set; }
	public NNGLKNHGGFE NNGLKNHGGFE { get; set; }
	public bool LOOJKNJJFLJ { get; set; }
	public bool EGGEONPFJKL { get; set; }
	public AJKAEGHPPCJ NANOBMDFCBB { get; set; }
	public int LBAGKCBBJIK { get; set; }
	public SceneEditObjectBase NBDMKOGNJEA { get; set; }
	public float FEJLBJOAGDP { get; }
	public SceneEditObjectBase MEMNJMBGIMC { get; set; }
	public SceneEditObjectBase JAHLHKKOCDA { get; set; }
	public List<SceneEditObjectBase> BIEPHDHCDKA { get; set; }
	public bool PHMODOCEHDG { get; set; }
	public bool GNBAJJPFCIH { get; set; }
	public bool EFLGPILEEDD { get; set; }
	public bool MFMBHDDIIDH { get; set; }
	public bool OODDLJMBDFO { get; set; }
	public Camera HDHKFAEKIMK { get; }
	public TransformGizmo EGIDENKELHM { get; }
	public bool EEADMANENPC { get; set; }
	private List<ItemEditAttributeCacheValueBase> DMNJDOMPMEF { get; }
	public bool HJBPDHHLGKI { get; set; }
	public bool AFECBEHAPGM { get; set; }
	public bool HMHHMMFFCCF { get; set; }
	public bool CDLNMDOPIJF { get; set; }
	private UserControlHandler OMKJOKLBLAN { get; }
	public SceneEditAgent.OOICDKJCPFM LOGJIHDFOFF { get; set; }

	// Methods

	// RVA: 0x6B933FC Offset: 0x6B933FC VA: 0x6B933FC
	public uint get_SceneEdit_AdjustFloorPlaneStep() { }

	// RVA: 0x6B93464 Offset: 0x6B93464 VA: 0x6B93464
	public int get_SceneEdit_AdjustFloorPlaneMax() { }

	// RVA: 0x6B934CC Offset: 0x6B934CC VA: 0x6B934CC
	public int get_SceneEdit_AdjustFloorPlaneMin() { }

	// RVA: 0x6B93534 Offset: 0x6B93534 VA: 0x6B93534
	public int get_SceneEdit_YMOVE_Max() { }

	// RVA: 0x6B9359C Offset: 0x6B9359C VA: 0x6B9359C
	public int get_SceneEdit_Default_Floor_Height() { }

	// RVA: 0x6B9360C Offset: 0x6B9360C VA: 0x6B9360C
	public Transform get_CachedTransform() { }

	// RVA: 0x6B93708 Offset: 0x6B93708 VA: 0x6B93708
	public SceneEditOutlineOrderManager get_OutlineOrderManager() { }

	// RVA: 0x6B939AC Offset: 0x6B939AC VA: 0x6B939AC
	public FNLJOBCJLML get_GridMgr() { }

	// RVA: 0x6B93A04 Offset: 0x6B93A04 VA: 0x6B93A04
	public SceneEditGridMesh get_GridMesh() { }

	// RVA: 0x6B93A5C Offset: 0x6B93A5C VA: 0x6B93A5C
	public SceneEditPaintTool get_PaintTool() { }

	// RVA: 0x6B93ABC Offset: 0x6B93ABC VA: 0x6B93ABC
	public DDALCFDMGGP get_SelectionMode() { }

	// RVA: 0x6B93B14 Offset: 0x6B93B14 VA: 0x6B93B14
	public void set_SelectionMode(DDALCFDMGGP JMBIHKHIHFF) { }

	// RVA: 0x6B9476C Offset: 0x6B9476C VA: 0x6B9476C
	public SceneEditBoxSelectTool get_BoxSelectTool() { }

	// RVA: 0x6B947CC Offset: 0x6B947CC VA: 0x6B947CC
	public bool get_EnableBoxSelect() { }

	// RVA: 0x6B943AC Offset: 0x6B943AC VA: 0x6B943AC
	public void set_EnableBoxSelect(bool JMBIHKHIHFF) { }

	// RVA: 0x6B94824 Offset: 0x6B94824 VA: 0x6B94824
	public bool get_IsBoxSelecting() { }

	// RVA: 0x6B9487C Offset: 0x6B9487C VA: 0x6B9487C
	public void set_IsBoxSelecting(bool JMBIHKHIHFF) { }

	// RVA: 0x6B94BD4 Offset: 0x6B94BD4 VA: 0x6B94BD4
	public bool get_ShowDesc() { }

	// RVA: 0x6B94C34 Offset: 0x6B94C34 VA: 0x6B94C34
	public void set_ShowDesc(bool JMBIHKHIHFF) { }

	// RVA: 0x6B94D58 Offset: 0x6B94D58 VA: 0x6B94D58
	public NNGLKNHGGFE get_EditMode() { }

	// RVA: 0x6B94DB0 Offset: 0x6B94DB0 VA: 0x6B94DB0
	public void set_EditMode(NNGLKNHGGFE JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6B94F0C Offset: 0x6B94F0C VA: 0x6B94F0C
	private void BHACOGHNEKC(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6B94F14 Offset: 0x6B94F14 VA: 0x6B94F14
	public bool get_m_IsResMgrMode() { }

	// RVA: 0x6B94F1C Offset: 0x6B94F1C VA: 0x6B94F1C
	public bool get_ResSelectedActive() { }

	// RVA: 0x6B94F98 Offset: 0x6B94F98 VA: 0x6B94F98
	public void set_ResSelectedActive(bool JMBIHKHIHFF) { }

	// RVA: 0x6B95000 Offset: 0x6B95000 VA: 0x6B95000
	public void SwitchCameraProjection() { }

	// RVA: 0x6B950D0 Offset: 0x6B950D0 VA: 0x6B950D0
	public AJKAEGHPPCJ get_CameraProjection() { }

	// RVA: 0x6B95130 Offset: 0x6B95130 VA: 0x6B95130
	public void set_CameraProjection(AJKAEGHPPCJ JMBIHKHIHFF) { }

	// RVA: 0x6B95B88 Offset: 0x6B95B88 VA: 0x6B95B88
	public int get_RotateStep() { }

	// RVA: 0x6B95D48 Offset: 0x6B95D48 VA: 0x6B95D48
	public void set_RotateStep(int JMBIHKHIHFF) { }

	// RVA: 0x6B95DBC Offset: 0x6B95DBC VA: 0x6B95DBC
	public SceneEditObjectBase get_FPVObj() { }

	// RVA: 0x6B95E14 Offset: 0x6B95E14 VA: 0x6B95E14
	public void set_FPVObj(SceneEditObjectBase JMBIHKHIHFF) { }

	// RVA: 0x6B95FDC Offset: 0x6B95FDC VA: 0x6B95FDC
	private void Awake() { }

	// RVA: 0x6B96D90 Offset: 0x6B96D90 VA: 0x6B96D90
	private void Start() { }

	// RVA: 0x6B96850 Offset: 0x6B96850 VA: 0x6B96850
	private void NBOAOHHGLAH(uint MIPIEBFNDLO) { }

	// RVA: 0x6B97568 Offset: 0x6B97568 VA: 0x6B97568
	private void EFGLOBEFBEM(float GNKGDMLLGOM) { }

	// RVA: 0x6B97870 Offset: 0x6B97870 VA: 0x6B97870
	public float get_CurrentFloorPanelRealHeight() { }

	// RVA: 0x6B978D8 Offset: 0x6B978D8 VA: 0x6B978D8
	public static uint GetFloorPlaneLayerMask() { }

	// RVA: 0x6B9797C Offset: 0x6B9797C VA: 0x6B9797C
	public void BindTrackingPlayer() { }

	// RVA: 0x6B97A24 Offset: 0x6B97A24 VA: 0x6B97A24
	public SceneEditObjectBase get_TempSelectedObj() { }

	// RVA: 0x6B97A7C Offset: 0x6B97A7C VA: 0x6B97A7C
	public void set_TempSelectedObj(SceneEditObjectBase JMBIHKHIHFF) { }

	// RVA: 0x6B97BB8 Offset: 0x6B97BB8 VA: 0x6B97BB8
	public SceneEditObjectBase get_SelectedObj() { }

	// RVA: 0x6B97C10 Offset: 0x6B97C10 VA: 0x6B97C10
	public void set_SelectedObj(SceneEditObjectBase JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6B97FB4 Offset: 0x6B97FB4 VA: 0x6B97FB4
	public List<SceneEditObjectBase> get_SelectedList() { }

	[CompilerGenerated]
	// RVA: 0x6B97FBC Offset: 0x6B97FBC VA: 0x6B97FBC
	private void DNFCGPNABMH(List<SceneEditObjectBase> JMBIHKHIHFF) { }

	// RVA: 0x6B97FC8 Offset: 0x6B97FC8 VA: 0x6B97FC8
	private void Update() { }

	// RVA: 0x6B9A2E8 Offset: 0x6B9A2E8 VA: 0x6B9A2E8
	private void JCBIBKENNID(float JFNNEFJACOK) { }

	// RVA: 0x6B9A444 Offset: 0x6B9A444 VA: 0x6B9A444
	private bool PJFLNNIPOFK() { }

	// RVA: 0x6B9A4E4 Offset: 0x6B9A4E4 VA: 0x6B9A4E4
	public bool get_IsModify() { }

	// RVA: 0x6B9A53C Offset: 0x6B9A53C VA: 0x6B9A53C
	public void set_IsModify(bool JMBIHKHIHFF) { }

	// RVA: 0x6B9A628 Offset: 0x6B9A628 VA: 0x6B9A628
	public bool get_IsOperate() { }

	// RVA: 0x6B9A680 Offset: 0x6B9A680 VA: 0x6B9A680
	public void set_IsOperate(bool JMBIHKHIHFF) { }

	// RVA: 0x6B9A0F4 Offset: 0x6B9A0F4 VA: 0x6B9A0F4
	public bool get_IsDraggingCross() { }

	// RVA: 0x6B9A79C Offset: 0x6B9A79C VA: 0x6B9A79C
	public void set_IsDraggingCross(bool JMBIHKHIHFF) { }

	// RVA: 0x6B9A09C Offset: 0x6B9A09C VA: 0x6B9A09C
	public bool get_IsDraggingObj() { }

	// RVA: 0x6B9B01C Offset: 0x6B9B01C VA: 0x6B9B01C
	public void set_IsDraggingObj(bool JMBIHKHIHFF) { }

	// RVA: 0x6B9A044 Offset: 0x6B9A044 VA: 0x6B9A044
	public bool get_IsDraggingAxis() { }

	// RVA: 0x6B9B1CC Offset: 0x6B9B1CC VA: 0x6B9B1CC
	public void set_IsDraggingAxis(bool JMBIHKHIHFF) { }

	// RVA: 0x6B93898 Offset: 0x6B93898 VA: 0x6B93898
	public Camera get_GameCamera() { }

	// RVA: 0x6B95BF4 Offset: 0x6B95BF4 VA: 0x6B95BF4
	public TransformGizmo get_TransformGizmo() { }

	// RVA: 0x6B99F78 Offset: 0x6B99F78 VA: 0x6B99F78
	public void CheckTouch() { }

	// RVA: 0x6B9B6DC Offset: 0x6B9B6DC VA: 0x6B9B6DC
	private void ILKBMJEIEBI() { }

	// RVA: 0x6B9B818 Offset: 0x6B9B818 VA: 0x6B9B818
	private void GCPLLIELDAO(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B9BE90 Offset: 0x6B9BE90 VA: 0x6B9BE90
	private void NCHCGPMBNAM(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B9C030 Offset: 0x6B9C030 VA: 0x6B9C030
	private void MNOAJGIJMPL(bool CDBPOPEICIG) { }

	// RVA: 0x6B9C17C Offset: 0x6B9C17C VA: 0x6B9C17C
	private bool OANCCNFFLMO() { }

	// RVA: 0x6B9BFC8 Offset: 0x6B9BFC8 VA: 0x6B9BFC8
	private bool DEKPKNPBLAP(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B9C230 Offset: 0x6B9C230 VA: 0x6B9C230
	private bool OKKKNNDHHJH(SceneEditObjectBase HMBAKPHAMNJ, SceneEditObjectBase APJHPAAEEJE) { }

	// RVA: 0x6B9C428 Offset: 0x6B9C428 VA: 0x6B9C428
	public void set_HasUIModify(bool JMBIHKHIHFF) { }

	// RVA: 0x6B99BCC Offset: 0x6B99BCC VA: 0x6B99BCC
	public bool get_HasUIModify() { }

	// RVA: 0x6B9C4AC Offset: 0x6B9C4AC VA: 0x6B9C4AC
	public bool CheckHitAxis() { }

	// RVA: 0x6B9C648 Offset: 0x6B9C648 VA: 0x6B9C648
	public void UpdatePoint() { }

	// RVA: 0x6B9D01C Offset: 0x6B9D01C VA: 0x6B9D01C
	private void MGABDMELJDC(Vector2 MDDKJHCLJOD) { }

	// RVA: 0x6B9D1B4 Offset: 0x6B9D1B4 VA: 0x6B9D1B4
	public void UpdatePickSelect(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B9CC04 Offset: 0x6B9CC04 VA: 0x6B9CC04
	public bool CheckHitObj(Vector2 MGJEJJKLKDJ, out SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B9D558 Offset: 0x6B9D558 VA: 0x6B9D558
	public bool CheckObjInCurGroup(SceneEditObjectBase FKDGALNIDKC, SceneEditObjectBase BMCHNCJLIPA) { }

	// RVA: 0x6B9D740 Offset: 0x6B9D740 VA: 0x6B9D740
	public SceneEditObjectBase GetNextGroup(SceneEditObjectBase FKDGALNIDKC, SceneEditObjectBase BMCHNCJLIPA) { }

	// RVA: 0x6B9BB2C Offset: 0x6B9BB2C VA: 0x6B9BB2C
	public SceneEditObjectBase GetRootObj(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B9B9B8 Offset: 0x6B9B9B8 VA: 0x6B9B9B8
	public SceneEditObjectBase GetTopGroup(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B9DCA8 Offset: 0x6B9DCA8 VA: 0x6B9DCA8
	public uint GetMaxGroupCnt() { }

	// RVA: 0x6B9DF90 Offset: 0x6B9DF90 VA: 0x6B9DF90
	public bool GroupModify() { }

	// RVA: 0x6B9E0C4 Offset: 0x6B9E0C4 VA: 0x6B9E0C4
	public SceneEditObjectBase Group(List<SceneEditObjectBase> ECKDNFOBHMC, List<OHNFCPGJHGJ> PFMHMKINOMF) { }

	// RVA: 0x6B9ED18 Offset: 0x6B9ED18 VA: 0x6B9ED18
	public bool UngroupModify() { }

	// RVA: 0x6B9F0C8 Offset: 0x6B9F0C8 VA: 0x6B9F0C8
	public float GetAfterStepScale(float CCPIDIPIAJB, Axis PLLIMKAFHFK) { }

	// RVA: 0x6B9F3D8 Offset: 0x6B9F3D8 VA: 0x6B9F3D8
	public float GetValidScale(float CCPIDIPIAJB, Axis PLLIMKAFHFK) { }

	// RVA: 0x6B9F6AC Offset: 0x6B9F6AC VA: 0x6B9F6AC
	public float GetValidPosition(float CCPIDIPIAJB, Axis PLLIMKAFHFK) { }

	// RVA: 0x6B9F850 Offset: 0x6B9F850 VA: 0x6B9F850
	public bool CheckCameraPosValid(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x6B9B590 Offset: 0x6B9B590 VA: 0x6B9B590
	public bool CheckHitUi(Vector2 NAMFLEDCGNB) { }

	// RVA: 0x6B9F9F8 Offset: 0x6B9F9F8 VA: 0x6B9F9F8
	private bool PJMKANCCBBD(Vector2 NAMFLEDCGNB) { }

	// RVA: 0x6B9FC38 Offset: 0x6B9FC38 VA: 0x6B9FC38
	public bool IsSelected(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B9CEBC Offset: 0x6B9CEBC VA: 0x6B9CEBC
	public bool IsHierarchySelected(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B9FCE8 Offset: 0x6B9FCE8 VA: 0x6B9FCE8
	public void SelectTemp(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6B94180 Offset: 0x6B94180 VA: 0x6B94180
	public void DeselectTemp(bool BFCCNCKAOMH = true) { }

	// RVA: 0x6B93E70 Offset: 0x6B93E70 VA: 0x6B93E70
	public void DeselectAll(bool EBNAJDNEDAJ = true, bool OCLKACJHJOO = true) { }

	// RVA: 0x6B9F00C Offset: 0x6B9F00C VA: 0x6B9F00C
	public void DeselectCurObj(bool OCLKACJHJOO = true) { }

	// RVA: 0x6B9D980 Offset: 0x6B9D980 VA: 0x6B9D980
	public void DeselectObj(SceneEditObjectBase FKDGALNIDKC, bool EBNAJDNEDAJ = true, bool OCLKACJHJOO = true) { }

	// RVA: 0x6B9BC20 Offset: 0x6B9BC20 VA: 0x6B9BC20
	public void SelectObj(SceneEditObjectBase FKDGALNIDKC, bool OCLKACJHJOO = true) { }

	// RVA: 0x6B9FE34 Offset: 0x6B9FE34 VA: 0x6B9FE34
	public void RefreshSelectionVisuals() { }

	// RVA: 0x6B9FF8C Offset: 0x6B9FF8C VA: 0x6B9FF8C
	private void OnDestroy() { }

	// RVA: 0x6BA0424 Offset: 0x6BA0424 VA: 0x6BA0424
	private void CCILHHLMOCB() { }

	// RVA: 0x6B9A154 Offset: 0x6B9A154 VA: 0x6B9A154
	private void GKJJGFJBBAN() { }

	// RVA: 0x6BA04D4 Offset: 0x6BA04D4 VA: 0x6BA04D4
	public void UpdateDrivenModify() { }

	// RVA: 0x6BA077C Offset: 0x6BA077C VA: 0x6BA077C
	public void UpdateModifyPlaceable() { }

	// RVA: 0x6BA0ACC Offset: 0x6BA0ACC VA: 0x6BA0ACC
	private SceneEditObjectBase MIPHCAIMKGI() { }

	// RVA: 0x6B94628 Offset: 0x6B94628 VA: 0x6B94628
	public void UpdateSelect() { }

	// RVA: 0x6BA0E1C Offset: 0x6BA0E1C VA: 0x6BA0E1C
	private void NMCAJGODNMD() { }

	// RVA: 0x6BA0FF0 Offset: 0x6BA0FF0 VA: 0x6BA0FF0
	public void UpdateAimSelect() { }

	// RVA: 0x6BA0EBC Offset: 0x6BA0EBC VA: 0x6BA0EBC
	private void IHEIODKLJCN() { }

	// RVA: 0x6BA132C Offset: 0x6BA132C VA: 0x6BA132C
	public ItemEditAttributeBaseConfig CheckAndGetItemAttributeConfig(SceneEditPrefabConfigData NOBKMMBKBGM) { }

	// RVA: 0x6BA158C Offset: 0x6BA158C VA: 0x6BA158C
	public List<ItemEditAttributeUIData> CheckAndGetItemAttributeUIData(uint CHKNJEHEIIM, ItemEditAttributeBaseConfig JHEOKBEPEPE) { }

	// RVA: 0x6BA16E4 Offset: 0x6BA16E4 VA: 0x6BA16E4
	public void RefreshCurEditObjectAttributeData(SceneEditPrefabConfigData NOBKMMBKBGM, SceneEditObjectBase NNJHHKJPKML) { }

	// RVA: 0x6BA1834 Offset: 0x6BA1834 VA: 0x6BA1834
	public ItemFunctionAttributeBaseConfig CheckAndGetItemFuncAttributeConfig(SceneEditPrefabConfigData NOBKMMBKBGM) { }

	// RVA: 0x6B9E958 Offset: 0x6B9E958 VA: 0x6B9E958
	public SceneEditAgent.GLIBDJIFEFL AddSceneEditObj(SceneEditPrefabConfigData BHALEMFNGJN, List<OHNFCPGJHGJ> PFMHMKINOMF, Vector3 NAMFLEDCGNB, Vector3 OKGMOEJNIAC, Vector3 MIKKIMGJLHB) { }

	// RVA: 0x6BA2524 Offset: 0x6BA2524 VA: 0x6BA2524
	public SceneEditObjectBase CreateSceneEditObj(SceneEditPrefabConfigData NOBKMMBKBGM, Vector3 NAMFLEDCGNB, Vector3 OKGMOEJNIAC, bool IMGEEKPGNGE = true, bool OBGLMDFBKAJ = true, bool BGAJFOKAGOK = true) { }

	// RVA: 0x6BA2AA0 Offset: 0x6BA2AA0 VA: 0x6BA2AA0
	public void RemoveCrosshair(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6BA1FD4 Offset: 0x6BA1FD4 VA: 0x6BA1FD4
	public void ApplyScaleConfigAfterCreateSceneEditObject(SceneEditObjectBase NNJHHKJPKML, SceneEditPrefabConfigData NOBKMMBKBGM) { }

	// RVA: 0x6B93D90 Offset: 0x6B93D90 VA: 0x6B93D90
	public void CancelEdit() { }

	// RVA: 0x6BA3264 Offset: 0x6BA3264 VA: 0x6BA3264
	public void EnterAddTemplate(IGADFDKGMEI ONNPAJDBKAE, KDFKENAAPJP OJMIGELLANI, EUGCAssetProviderType NFGODEOKJDM) { }

	// RVA: 0x6BA3944 Offset: 0x6BA3944 VA: 0x6BA3944
	public void AddTemplate(IGADFDKGMEI ONNPAJDBKAE, EUGCAssetProviderType NFGODEOKJDM) { }

	// RVA: 0x6BA45D0 Offset: 0x6BA45D0 VA: 0x6BA45D0
	public void EnterAddPrefab(SceneEditPrefabConfigData NOBKMMBKBGM, bool OCGAPIBCDBI = false, bool CAJILLNMAOD = false) { }

	// RVA: 0x6BA49DC Offset: 0x6BA49DC VA: 0x6BA49DC
	public void AddPrefab(SceneEditPrefabConfigData NOBKMMBKBGM, bool CFLAOKLDGAE = false, bool CAJILLNMAOD = false) { }

	// RVA: 0x6BA4EC4 Offset: 0x6BA4EC4 VA: 0x6BA4EC4
	public void OnCrosshairScaleChanged() { }

	// RVA: 0x6BA500C Offset: 0x6BA500C VA: 0x6BA500C
	public bool CheckAndConfirmAdd() { }

	// RVA: 0x6BA50C8 Offset: 0x6BA50C8 VA: 0x6BA50C8
	public void ConfirmAdd() { }

	// RVA: 0x6BA56FC Offset: 0x6BA56FC VA: 0x6BA56FC
	public void CancelAdd() { }

	// RVA: 0x6BA4208 Offset: 0x6BA4208 VA: 0x6BA4208
	public void EnterOperate(bool ALKDDDONJKM = true) { }

	// RVA: 0x6BA5D34 Offset: 0x6BA5D34 VA: 0x6BA5D34
	public void ConfirmOperate() { }

	// RVA: 0x6BA2FA4 Offset: 0x6BA2FA4 VA: 0x6BA2FA4
	public void CancelOperate() { }

	// RVA: 0x6B9A8A8 Offset: 0x6B9A8A8 VA: 0x6B9A8A8
	public void EnterModify(bool GOOLMPKBHPG = false) { }

	// RVA: 0x6BA5F48 Offset: 0x6BA5F48 VA: 0x6BA5F48
	public bool CheckSelectedValid() { }

	// RVA: 0x6B9AE78 Offset: 0x6B9AE78 VA: 0x6B9AE78
	public bool CheckAndConfirmModify() { }

	// RVA: 0x6BA616C Offset: 0x6BA616C VA: 0x6BA616C
	private void IIKAJPIFLJN() { }

	// RVA: 0x6BA2BA8 Offset: 0x6BA2BA8 VA: 0x6BA2BA8
	public void CancelModify() { }

	// RVA: 0x6BA65AC Offset: 0x6BA65AC VA: 0x6BA65AC
	public void ChangeScaleType(SceneEditObjectBase.CBMCMGKIPCJ NFGODEOKJDM) { }

	// RVA: 0x6B97E1C Offset: 0x6B97E1C VA: 0x6B97E1C
	private void KDOJDKAOFEB(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6BA66E8 Offset: 0x6BA66E8 VA: 0x6BA66E8
	public void SetGizmoType(TransformType NFGODEOKJDM) { }

	[IteratorStateMachine]
	// RVA: 0x6BA6880 Offset: 0x6BA6880 VA: 0x6BA6880
	private IEnumerator BELCAPIDEDE(float GNKGDMLLGOM) { }

	// RVA: 0x6BA693C Offset: 0x6BA693C VA: 0x6BA693C
	public void OnAdjustFloorPlaneMove(bool LNGLKBOOFPK) { }

	// RVA: 0x6BA6BFC Offset: 0x6BA6BFC VA: 0x6BA6BFC
	public void OnAdjustFloorPlane(float GGELPEEOLFH) { }

	// RVA: 0x6BA6E7C Offset: 0x6BA6E7C VA: 0x6BA6E7C
	private List<ItemEditAttributeCacheValueBase> OJNKPLEOLNB() { }

	// RVA: 0x6BA6F48 Offset: 0x6BA6F48 VA: 0x6BA6F48
	public List<ItemEditAttributeCacheValueBase> GenItemEditAttributeCacheValue(SceneEditPrefabConfigData NOBKMMBKBGM, SceneEditObjectBase NALMNFMIAAE) { }

	[Obsolete]
	// RVA: 0x6BA7338 Offset: 0x6BA7338 VA: 0x6BA7338
	public void NotifyItemAttributeChanged() { }

	[Obsolete]
	// RVA: 0x6BA290C Offset: 0x6BA290C VA: 0x6BA290C
	private void OCLBBLEFKMB(SceneEditObjectAttrBase GHMKHEFHBCH, SceneEditPrefabConfigData NOBKMMBKBGM) { }

	// RVA: 0x6BA7538 Offset: 0x6BA7538 VA: 0x6BA7538
	private bool LIAOLFNEECH(SceneEditObjectBase FKDGALNIDKC) { }

	// RVA: 0x6BA77CC Offset: 0x6BA77CC VA: 0x6BA77CC
	public void OnModifyBtnDuplicate() { }

	// RVA: 0x6BA5A74 Offset: 0x6BA5A74 VA: 0x6BA5A74
	private void OBAILGMKCIC() { }

	// RVA: 0x6BA7CC8 Offset: 0x6BA7CC8 VA: 0x6BA7CC8
	private SceneEditObjectBase MELLCENGCIH(SceneEditObjectBase APMGPLFGAPM, SceneEditObjectBase DMNLKHIKMBH) { }

	// RVA: 0x6BA8054 Offset: 0x6BA8054 VA: 0x6BA8054
	public void DeleteSelectedObj() { }

	// RVA: 0x6BA82F4 Offset: 0x6BA82F4 VA: 0x6BA82F4
	public void DeleteSceneEditObj(SceneEditObjectBase FKDGALNIDKC, List<OHNFCPGJHGJ> PFMHMKINOMF) { }

	// RVA: 0x6BA8490 Offset: 0x6BA8490 VA: 0x6BA8490
	public void RemoveSceneEditObj(SceneEditObjectBase FKDGALNIDKC, List<OHNFCPGJHGJ> PFMHMKINOMF, bool PJDCADAFLLP = false) { }

	// RVA: 0x6BA887C Offset: 0x6BA887C VA: 0x6BA887C
	public void SwitchResMgrMode(bool LECGLOKJGPI, bool BDFAEAKOMJD = false) { }

	// RVA: 0x6BA89F4 Offset: 0x6BA89F4 VA: 0x6BA89F4
	public void UpdateGridLine() { }

	// RVA: 0x6B97444 Offset: 0x6B97444 VA: 0x6B97444
	public void UpdateSnapGridState() { }

	// RVA: 0x6BA8C0C Offset: 0x6BA8C0C VA: 0x6BA8C0C
	public void ChangeEditMode(GPNJGGDHAKM MCKPAINKNPJ) { }

	// RVA: 0x6BA8DA0 Offset: 0x6BA8DA0 VA: 0x6BA8DA0
	public void SetAgentCameraMode(KAOLGHLDAKI MCKPAINKNPJ) { }

	// RVA: 0x6B958D8 Offset: 0x6B958D8 VA: 0x6B958D8
	public void ChangeCameraProjection(AJKAEGHPPCJ OOIKHFEFCNA) { }

	// RVA: 0x6BA8F08 Offset: 0x6BA8F08 VA: 0x6BA8F08
	private bool LFIFMNKICBJ() { }

	// RVA: 0x6BA9058 Offset: 0x6BA9058 VA: 0x6BA9058
	public void KeepCamTran() { }

	// RVA: 0x6BA9208 Offset: 0x6BA9208 VA: 0x6BA9208
	public void NotifyFPVCamTran() { }

	// RVA: 0x6B953D8 Offset: 0x6B953D8 VA: 0x6B953D8
	public void CacheTransform() { }

	// RVA: 0x6BA93D0 Offset: 0x6BA93D0 VA: 0x6BA93D0
	public void RevertTransform() { }

	// RVA: 0x6BA9458 Offset: 0x6BA9458 VA: 0x6BA9458
	public void OnSceneEditObjectPicked(SceneEditObjectBase APLOHOJKLAG) { }

	// RVA: 0x6BA95BC Offset: 0x6BA95BC VA: 0x6BA95BC
	public void MarkUIConfigDataDirty(uint MGLNGCPFCNP) { }

	// RVA: 0x6BA1A94 Offset: 0x6BA1A94 VA: 0x6BA1A94
	public void AddEntityAfterCreateSceneEditObject(SceneEditObjectBase FKDGALNIDKC, SceneEditPrefabConfigData DLIDOJEJMMC, FSceneEditObjectData AMDDDDDIMLO) { }

	// RVA: 0x6BA9684 Offset: 0x6BA9684 VA: 0x6BA9684
	public SceneEditObjectBase GetCurFocusObject() { }

	// RVA: 0x6BA97CC Offset: 0x6BA97CC VA: 0x6BA97CC
	public void AddPlaneToRecorder() { }

	// RVA: 0x6BA9868 Offset: 0x6BA9868 VA: 0x6BA9868
	public void CreateGroupSceneEditObjectsAsync(int[] KFDFJJKEDMA, List<Vector3> CLCMKADGIGP, List<Vector3> BHLBIHEEKNH) { }

	// RVA: 0x6BA9A60 Offset: 0x6BA9A60 VA: 0x6BA9A60
	public void CreateAIGroupSceneEditObjectsAsync(List<DBFNJIHFFON> MIBGHCKFFOG) { }

	// RVA: 0x6BA9BD8 Offset: 0x6BA9BD8 VA: 0x6BA9BD8
	public void StopAIGenerateCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x6BA9934 Offset: 0x6BA9934 VA: 0x6BA9934
	private IEnumerator EPLHCDGIMPE(int[] JKMLBCOMMML, List<Vector3> CLCMKADGIGP, List<Vector3> BHLBIHEEKNH, List<Vector3> FDKGPEIAOGL) { }

	[IteratorStateMachine]
	// RVA: 0x6BA9B00 Offset: 0x6BA9B00 VA: 0x6BA9B00
	private IEnumerator KNEHEMABIII(List<DBFNJIHFFON> MIBGHCKFFOG) { }

	// RVA: 0x6BA9D6C Offset: 0x6BA9D6C VA: 0x6BA9D6C
	private void MAKAONHGAAL(bool PGEGJPOPKGE) { }

	// RVA: 0x6B99C2C Offset: 0x6B99C2C VA: 0x6B99C2C
	public bool get_IsPaintMode() { }

	// RVA: 0x6BA9F20 Offset: 0x6BA9F20 VA: 0x6BA9F20
	public void set_IsPaintMode(bool JMBIHKHIHFF) { }

	// RVA: 0x6BAA034 Offset: 0x6BAA034 VA: 0x6BAA034
	public bool get_EnableMovement() { }

	// RVA: 0x6B94B14 Offset: 0x6B94B14 VA: 0x6B94B14
	public void set_EnableMovement(bool JMBIHKHIHFF) { }

	// RVA: 0x6BAA0B8 Offset: 0x6BAA0B8 VA: 0x6BAA0B8
	public bool get_EnableRotation() { }

	// RVA: 0x6B94AB4 Offset: 0x6B94AB4 VA: 0x6B94AB4
	public void set_EnableRotation(bool JMBIHKHIHFF) { }

	// RVA: 0x6BAA13C Offset: 0x6BAA13C VA: 0x6BAA13C
	public bool get_EnableScale() { }

	// RVA: 0x6B94B74 Offset: 0x6B94B74 VA: 0x6B94B74
	public void set_EnableScale(bool JMBIHKHIHFF) { }

	// RVA: 0x6B96C74 Offset: 0x6B96C74 VA: 0x6B96C74
	private void HAKPABCDAEI() { }

	// RVA: 0x6BA02B4 Offset: 0x6BA02B4 VA: 0x6BA02B4
	private void LFJDIEBCJNK() { }

	// RVA: 0x6BAA3A4 Offset: 0x6BAA3A4 VA: 0x6BAA3A4
	private void HGGANKHPGEN() { }

	// RVA: 0x6BAA1C0 Offset: 0x6BAA1C0 VA: 0x6BAA1C0
	private void LDHPPEDIBMA() { }

	// RVA: 0x6BAA404 Offset: 0x6BAA404 VA: 0x6BAA404
	private UGCTutorialRestrictionManager DGNNDPEEFEP() { }

	// RVA: 0x6B982A8 Offset: 0x6B982A8 VA: 0x6B982A8
	private void JFEKMHAEMEF() { }

	// RVA: 0x6B991DC Offset: 0x6B991DC VA: 0x6B991DC
	private void HAJANNJFHHP() { }

	// RVA: 0x6B99764 Offset: 0x6B99764 VA: 0x6B99764
	public void ProcessFPV() { }

	// RVA: 0x6B9FB28 Offset: 0x6B9FB28 VA: 0x6B9FB28
	private UserControlHandler INIIBPHBHII() { }

	// RVA: 0x6B949A8 Offset: 0x6B949A8 VA: 0x6B949A8
	public void SetInputEnable(bool JMBIHKHIHFF) { }

	// RVA: 0x6B98B68 Offset: 0x6B98B68 VA: 0x6B98B68
	private void KLNFIDCKAOO() { }

	[IDTag(1)]
	// RVA: 0x6BAA534 Offset: 0x6BAA534 VA: 0x6BAA534
	public void CameraLookAt() { }

	[IDTag(0)]
	// RVA: 0x6B9B40C Offset: 0x6B9B40C VA: 0x6B9B40C
	public void CameraLookAt(Vector3 OCNLEDJNJAE) { }

	// RVA: 0x6BAA68C Offset: 0x6BAA68C VA: 0x6BAA68C
	public void CameraFocus(SceneEditObjectBase APLOHOJKLAG) { }

	// RVA: 0x6BAAB28 Offset: 0x6BAAB28 VA: 0x6BAAB28
	public void ResetAgentRotation() { }

	// RVA: 0x6BAAE20 Offset: 0x6BAAE20 VA: 0x6BAAE20 Slot: 6
	public Quaternion GetCameraTrackableEntityAimRotation() { }

	// RVA: 0x6BAAEA8 Offset: 0x6BAAEA8 VA: 0x6BAAEA8 Slot: 4
	public Vector3 GetCameraTrackableEntityPosition() { }

	// RVA: 0x6BAAF30 Offset: 0x6BAAF30 VA: 0x6BAAF30 Slot: 5
	public Vector3 GetCameraTrackableEntityTopPosition() { }

	// RVA: 0x6BAAFD4 Offset: 0x6BAAFD4 VA: 0x6BAAFD4 Slot: 7
	public Transform GetCameraTrackableEntityTransfrom() { }

	// RVA: 0x6BAB058 Offset: 0x6BAB058 VA: 0x6BAB058 Slot: 8
	public bool IsCameraTrackableEntityAlive() { }

	// RVA: 0x6BAADC0 Offset: 0x6BAADC0 VA: 0x6BAADC0
	public SceneEditAgent.OOICDKJCPFM get_CameraSwitch() { }

	// RVA: 0x6B95464 Offset: 0x6B95464 VA: 0x6B95464
	public void set_CameraSwitch(SceneEditAgent.OOICDKJCPFM JMBIHKHIHFF) { }

	// RVA: 0x6BAB0B8 Offset: 0x6BAB0B8 VA: 0x6BAB0B8
	public float GetAgentHeightOrSizeRatio() { }

	[IteratorStateMachine]
	// RVA: 0x6BAB388 Offset: 0x6BAB388 VA: 0x6BAB388
	private IEnumerator JDBANKOGBJG() { }

	// RVA: 0x6BAB428 Offset: 0x6BAB428 VA: 0x6BAB428
	public void SetAgentHeightOrSizeRatio(float BBPCBKGLLGJ) { }

	// RVA: 0x6B99C8C Offset: 0x6B99C8C VA: 0x6B99C8C
	private void CJNDODJLACC() { }

	// RVA: 0x6BAB9BC Offset: 0x6BAB9BC VA: 0x6BAB9BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BMBNOJKJDPC // TypeDefIndex: 37347
{

	// Fields
	public int value__; // 0x0
	public const SceneEditAgent.BMBNOJKJDPC None = 0;
	public const SceneEditAgent.BMBNOJKJDPC Selected = 1;
	public const SceneEditAgent.BMBNOJKJDPC PreSelect = 2;
	public const SceneEditAgent.BMBNOJKJDPC PreDrag = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GLIBDJIFEFL // TypeDefIndex: 37348
{

	// Fields
	public SceneEditObjectBase APLOHOJKLAG; // 0x10
	public BBJCEKINPOJ BACIFGIHAPG; // 0x18

	// Methods

	// RVA: 0x6BB0B48 Offset: 0x6BB0B48 VA: 0x6BB0B48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OOICDKJCPFM // TypeDefIndex: 37349
{

	// Fields
	public int value__; // 0x0
	public const SceneEditAgent.OOICDKJCPFM None = 0;
	public const SceneEditAgent.OOICDKJCPFM Orthographic = 1;
	public const SceneEditAgent.OOICDKJCPFM Rotate = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AFADPOCPMGN // TypeDefIndex: 37350
{

	// Fields
	public SceneEditAgent GNOIJAKDDPN; // 0x10
	public List<OHNFCPGJHGJ> PFMHMKINOMF; // 0x18

	// Methods

	// RVA: 0x6BB0B50 Offset: 0x6BB0B50 VA: 0x6BB0B50
	public void .ctor() { }

	// RVA: 0x6BB0B58 Offset: 0x6BB0B58 VA: 0x6BB0B58
	internal void KEOEELLMJDO(SceneEditObjectBase APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PNHJDFPPLBG // TypeDefIndex: 37351
{

	// Fields
	public SceneEditAgent GNOIJAKDDPN; // 0x10
	public SceneEditObjectBase APLOHOJKLAG; // 0x18

	// Methods

	// RVA: 0x6BB0B80 Offset: 0x6BB0B80 VA: 0x6BB0B80
	public void .ctor() { }

	// RVA: 0x6BB0B88 Offset: 0x6BB0B88 VA: 0x6BB0B88
	internal void FFLDDDLANBA() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DHJPFPMFEBH : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37352
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public List<DBFNJIHFFON> MIBGHCKFFOG; // 0x20
	public SceneEditAgent GNOIJAKDDPN; // 0x28
	private List.Enumerator<DBFNJIHFFON> JFCHHAOPAMN; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6BB0FF0 Offset: 0x6BB0FF0 VA: 0x6BB0FF0
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6BB101C Offset: 0x6BB101C VA: 0x6BB101C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6BB1094 Offset: 0x6BB1094 VA: 0x6BB1094 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x6BB1624 Offset: 0x6BB1624 VA: 0x6BB1624
	private void DLGEIJCFELG() { }

	[DebuggerHidden]
	// RVA: 0x6BB16B4 Offset: 0x6BB16B4 VA: 0x6BB16B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6BB16BC Offset: 0x6BB16BC VA: 0x6BB16BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6BB16FC Offset: 0x6BB16FC VA: 0x6BB16FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class IHPLDJIJCAL : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37353
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public int[] JKMLBCOMMML; // 0x20
	public List<Vector3> CLCMKADGIGP; // 0x28
	public List<Vector3> BHLBIHEEKNH; // 0x30
	public List<Vector3> FDKGPEIAOGL; // 0x38
	public SceneEditAgent GNOIJAKDDPN; // 0x40
	private List<SceneEditPrefabConfigData> JKCAKCGLBKI; // 0x48
	private int JLLNLJDABCC; // 0x50
	private int ACCPNDBAMJC; // 0x54

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6BB1704 Offset: 0x6BB1704 VA: 0x6BB1704
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6BB1730 Offset: 0x6BB1730 VA: 0x6BB1730 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6BB1734 Offset: 0x6BB1734 VA: 0x6BB1734 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6BB1BF8 Offset: 0x6BB1BF8 VA: 0x6BB1BF8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6BB1C00 Offset: 0x6BB1C00 VA: 0x6BB1C00 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6BB1C40 Offset: 0x6BB1C40 VA: 0x6BB1C40 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NBLDHNBJBFL : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37354
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6BB1C48 Offset: 0x6BB1C48 VA: 0x6BB1C48
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6BB1C74 Offset: 0x6BB1C74 VA: 0x6BB1C74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6BB1C78 Offset: 0x6BB1C78 VA: 0x6BB1C78 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6BB1D60 Offset: 0x6BB1D60 VA: 0x6BB1D60 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6BB1D68 Offset: 0x6BB1D68 VA: 0x6BB1D68 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6BB1DA8 Offset: 0x6BB1DA8 VA: 0x6BB1DA8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MPMPENKCKMB : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37355
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public float GNKGDMLLGOM; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6BB1DB0 Offset: 0x6BB1DB0 VA: 0x6BB1DB0
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6BB1DDC Offset: 0x6BB1DDC VA: 0x6BB1DDC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6BB1DE0 Offset: 0x6BB1DE0 VA: 0x6BB1DE0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6BB1EC8 Offset: 0x6BB1EC8 VA: 0x6BB1EC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6BB1ED0 Offset: 0x6BB1ED0 VA: 0x6BB1ED0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6BB1F10 Offset: 0x6BB1F10 VA: 0x6BB1F10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
