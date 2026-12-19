// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class UIBlockEditMgr : MonoBehaviour // TypeDefIndex: 37657
{

	// Fields
	[CompilerGenerated]
	private static UIBlockEditMgr <COPMIGLHPFO>k__BackingField; // 0x0
	public bool IsRecoveGraphDone; // 0x20
	private Dictionary<ResourceID, Queue<OPJEOINDGDG>> CHGENAFJHLN; // 0x28
	private Queue<BE_DropdownItem> EOOOOANOIKM; // 0x30
	private Dictionary<string, Func<List<BEEnumData>>> LDNFAIFOOCJ; // 0x38

	// Properties
	public static UIBlockEditMgr FHBPFMOLADE { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6CC9F4C Offset: 0x6CC9F4C VA: 0x6CC9F4C
	public static UIBlockEditMgr get_Instance() { }

	[CompilerGenerated]
	// RVA: 0x6CC9F98 Offset: 0x6CC9F98 VA: 0x6CC9F98
	private static void OIOMBHGJEON(UIBlockEditMgr JMBIHKHIHFF) { }

	// RVA: 0x6CC9FF4 Offset: 0x6CC9FF4 VA: 0x6CC9FF4
	private void Awake() { }

	// RVA: 0x6CCA4B0 Offset: 0x6CCA4B0 VA: 0x6CCA4B0
	private void OnDestroy() { }

	// RVA: 0x6CCA574 Offset: 0x6CCA574 VA: 0x6CCA574
	public Color GetBlockTypeColor(string HDCJBCDKFKC) { }

	// RVA: 0x6CCA798 Offset: 0x6CCA798 VA: 0x6CCA798
	public string GetBlockTypeText(string HDCJBCDKFKC) { }

	// RVA: 0x6CCA8C8 Offset: 0x6CCA8C8 VA: 0x6CCA8C8
	public string GetBlockTypeName(string HDCJBCDKFKC) { }

	// RVA: 0x6CCA9F4 Offset: 0x6CCA9F4 VA: 0x6CCA9F4
	public string GetBlockTypeIconLabelName(string HDCJBCDKFKC) { }

	// RVA: 0x6CCAB40 Offset: 0x6CCAB40 VA: 0x6CCAB40
	public string GetBlockIconName(string HDCJBCDKFKC) { }

	// RVA: 0x6CCAC70 Offset: 0x6CCAC70 VA: 0x6CCAC70
	public GameObject BuildGraphVarTypeLabel(TypeInfo NFGODEOKJDM) { }

	// RVA: 0x6CCAF4C Offset: 0x6CCAF4C VA: 0x6CCAF4C
	public GameObject BuildGraphBlock(BlockData JHLDGNNCKCJ) { }

	// RVA: 0x6CCBF60 Offset: 0x6CCBF60 VA: 0x6CCBF60
	public GameObject BuildEventBlock(BlockData JHLDGNNCKCJ, bool ECLMHJLNBFK = false, bool CNLINKNKNGC = false, bool JPJOGEBLIBB = true, bool CKGDBHKMECB = false) { }

	// RVA: 0x6CCFA0C Offset: 0x6CCFA0C VA: 0x6CCFA0C
	public GameObject BuildUserCustomEventBlock(BlockData JHLDGNNCKCJ, bool ECLMHJLNBFK = false) { }

	// RVA: 0x6CD0BB0 Offset: 0x6CD0BB0 VA: 0x6CD0BB0
	public void BuildDispatchUserCustomEventBlock(BlockData JHLDGNNCKCJ, BE_BodyBlock OJAHCCLHMHH) { }

	// RVA: 0x6CCE93C Offset: 0x6CCE93C VA: 0x6CCE93C
	public GameObject BuildFuncDefinerBlock(BlockData JHLDGNNCKCJ) { }

	// RVA: 0x6CCB248 Offset: 0x6CCB248 VA: 0x6CCB248
	public GameObject BuildActionBlock(BlockData JHLDGNNCKCJ, bool ECLMHJLNBFK = false, bool CNLINKNKNGC = false, bool JPJOGEBLIBB = true, bool CKGDBHKMECB = false, bool DKICAALGHFE = false) { }

	// RVA: 0x6CCCAD8 Offset: 0x6CCCAD8 VA: 0x6CCCAD8
	public GameObject BuildDataBlock(BlockData JHLDGNNCKCJ, bool ECLMHJLNBFK = false, bool CNLINKNKNGC = false, bool JPJOGEBLIBB = true, bool CKGDBHKMECB = false) { }

	// RVA: 0x6CD4510 Offset: 0x6CD4510 VA: 0x6CD4510
	private UILabel JMCEDFGHMCA(DataBlockDefine GEOJEPKJGED, Transform CGBFKGHCDGL) { }

	// RVA: 0x6CB9864 Offset: 0x6CB9864 VA: 0x6CB9864
	public void BindDataBlockHeaderItem(OPJEOINDGDG KADDNFNLPOK, BE_DataBlock LHFEFIBLGJG, ValueData NPLEAPBGIPB, int KPOPBJOJPNH = -1) { }

	// RVA: 0x6CD3D5C Offset: 0x6CD3D5C VA: 0x6CD3D5C
	public void BuildDataFuncCallerBlock(BlockData JHLDGNNCKCJ, FuncDefineData PLJCAJMOIHP, BE_DataBlock LHFEFIBLGJG) { }

	// RVA: 0x6CD191C Offset: 0x6CD191C VA: 0x6CD191C
	public void BuildActionFuncCallerBlock(BlockData JHLDGNNCKCJ, FuncDefineData HPNEGMABBNM, BE_BodyBlock OJAHCCLHMHH) { }

	// RVA: 0x6CD20F8 Offset: 0x6CD20F8 VA: 0x6CD20F8
	public void BuildDefLocalVar(BlockData JHLDGNNCKCJ, BE_BodyBlock OJAHCCLHMHH) { }

	// RVA: 0x6CCAE1C Offset: 0x6CCAE1C VA: 0x6CCAE1C
	public GameObject GetResObj(ResourceID DHOAGPPIFPJ, Transform DMNLKHIKMBH) { }

	// RVA: 0x6CD4A2C Offset: 0x6CD4A2C VA: 0x6CD4A2C
	public void RegisterEnumDynamicHandler(string JBHADBBDFME, Func<List<BEEnumData>> NKLEGGBILGK) { }

	// RVA: 0x6CCA1B8 Offset: 0x6CCA1B8 VA: 0x6CCA1B8
	private void DCCFMDJBDHM() { }

	// RVA: 0x6CB5170 Offset: 0x6CB5170 VA: 0x6CB5170
	public List<OPJEOINDGDG> BuildField(BlockFieldDefine GEOJEPKJGED, BlockData JHLDGNNCKCJ, Transform LGDOLDMHGJK, bool BHCPMLDEODJ = false) { }

	// RVA: 0x6CD4AF0 Offset: 0x6CD4AF0 VA: 0x6CD4AF0
	public bool BuildHeaderItem(ResourceID MLJDBBLAPNN, Transform LGDOLDMHGJK, bool BHCPMLDEODJ, out GameObject APLOHOJKLAG, out OPJEOINDGDG HBDAKOJIIHM) { }

	// RVA: 0x6CD05C0 Offset: 0x6CD05C0 VA: 0x6CD05C0
	public GameObject BuildBodyBlock(int JBHEOGJJMGB, int ICJGPIHPHPP, bool EGLFCBMCPLA, bool ODPCIIDBBDH, Transform DMNLKHIKMBH, bool DFJDIBJNCJN) { }

	// RVA: 0x6CD3288 Offset: 0x6CD3288 VA: 0x6CD3288
	public void SetHudWidgetPairData(BE_BlockSectionHeader_DropdownList ONMNELOPANJ, BE_BlockSectionHeader_DropdownList OMLAMJMPGFA, bool ECLMHJLNBFK) { }

	// RVA: 0x6CD4F84 Offset: 0x6CD4F84 VA: 0x6CD4F84
	public void ShowMsgPop(string HJCGCJPLECA, float HJBOJPKAGEA = 2) { }

	// RVA: 0x6CD5120 Offset: 0x6CD5120 VA: 0x6CD5120
	public void ShowTutorial(BlockData DHLCDJKPKNE) { }

	// RVA: 0x6CD0794 Offset: 0x6CD0794 VA: 0x6CD0794
	public void CreateQuestionMark(BlockData JHLDGNNCKCJ, Transform LGDOLDMHGJK, UILabel MDCOBOJBAJE) { }

	// RVA: 0x6CD47E8 Offset: 0x6CD47E8 VA: 0x6CD47E8
	private UILabel LPEBAHLCBGO(string LFICPOFFPIC, Transform LGDOLDMHGJK) { }

	// RVA: 0x6CBAC74 Offset: 0x6CBAC74 VA: 0x6CBAC74
	public void UpdateBlockAvailableUI(GraphData FKHAJPGFGHL) { }

	// RVA: 0x6CD4D50 Offset: 0x6CD4D50 VA: 0x6CD4D50
	public string GetMissingLabel(bool GFIDMEPILGB = true) { }

	// RVA: 0x6CBE864 Offset: 0x6CBE864 VA: 0x6CBE864
	public string GetUnselectedLabel(bool GFIDMEPILGB = true) { }

	// RVA: 0x6CD557C Offset: 0x6CD557C VA: 0x6CD557C
	public string BuildTypeMismatchMsg(string HDCJBCDKFKC, string PIICEDKKBHB, bool DJMGICMCDOA) { }

	// RVA: 0x6CD4E74 Offset: 0x6CD4E74 VA: 0x6CD4E74
	public OPJEOINDGDG GetCachedHeaderItem(ResourceID MLJDBBLAPNN) { }

	// RVA: 0x6CB9DE8 Offset: 0x6CB9DE8 VA: 0x6CB9DE8
	public void RecycleHeaderItem(ResourceID MLJDBBLAPNN, OPJEOINDGDG CDGBOGOPNGN) { }

	// RVA: 0x6CD5878 Offset: 0x6CD5878 VA: 0x6CD5878
	public BE_DropdownItem GetCacheDropDownItem() { }

	// RVA: 0x6CD5928 Offset: 0x6CD5928 VA: 0x6CD5928
	public void RecycleDropDownItem(BE_DropdownItem CDGBOGOPNGN) { }

	// RVA: 0x6CD5A14 Offset: 0x6CD5A14 VA: 0x6CD5A14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 37653
{

	// Fields
	public static readonly UIBlockEditMgr.<>c <>9; // 0x0
	public static Func<List<BEEnumData>> <>9__30_0; // 0x8
	public static Comparison<BEEnumData> <>9__30_3; // 0x10
	public static Func<List<BEEnumData>> <>9__30_1; // 0x18
	public static Func<List<BEEnumData>> <>9__30_2; // 0x20
	public static Predicate<BEEnumData> <>9__31_2; // 0x28
	public static Predicate<OPJEOINDGDG> <>9__36_0; // 0x30

	// Methods

	// RVA: 0x6CF810C Offset: 0x6CF810C VA: 0x6CF810C
	private static void .cctor() { }

	// RVA: 0x6CF8170 Offset: 0x6CF8170 VA: 0x6CF8170
	public void .ctor() { }

	// RVA: 0x6CF8178 Offset: 0x6CF8178 VA: 0x6CF8178
	internal List<BEEnumData> FFJMDALMJEO() { }

	// RVA: 0x6CF84E4 Offset: 0x6CF84E4 VA: 0x6CF84E4
	internal List<BEEnumData> ICFGAENBGBC() { }

	// RVA: 0x6CF8F64 Offset: 0x6CF8F64 VA: 0x6CF8F64
	internal int GFOFHIEILOJ(BEEnumData ELODGGGIDLK, BEEnumData DBDDKHDHPBO) { }

	// RVA: 0x6CF8F90 Offset: 0x6CF8F90 VA: 0x6CF8F90
	internal List<BEEnumData> BKAPGMHAGJO() { }

	// RVA: 0x6CF9708 Offset: 0x6CF9708 VA: 0x6CF9708
	internal bool CFOKIPMBNIO(BEEnumData OADIMEDFCLO) { }

	// RVA: 0x6CF9738 Offset: 0x6CF9738 VA: 0x6CF9738
	internal bool OCBMNJCHODE(OPJEOINDGDG OADIMEDFCLO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AMGFACDOBOJ // TypeDefIndex: 37654
{

	// Fields
	public ValueData BJHHEDIBCCF; // 0x10

	// Methods

	// RVA: 0x6CF97BC Offset: 0x6CF97BC VA: 0x6CF97BC
	public void .ctor() { }

	// RVA: 0x6CF97C4 Offset: 0x6CF97C4 VA: 0x6CF97C4
	internal bool GFBEMJCLNDA(BEEnumData OADIMEDFCLO) { }

	// RVA: 0x6CF9800 Offset: 0x6CF9800 VA: 0x6CF9800
	internal bool MGJPMGMEMGF(BEEnumData OADIMEDFCLO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class KILBGJNAAMM // TypeDefIndex: 37655
{

	// Fields
	public long AANDOBNPPOJ; // 0x10
	public long FPMLJCMNPHJ; // 0x18

	// Methods

	// RVA: 0x6CF9840 Offset: 0x6CF9840 VA: 0x6CF9840
	public void .ctor() { }

	// RVA: 0x6CF9848 Offset: 0x6CF9848 VA: 0x6CF9848
	internal bool IDKGFOAAGKF(BEEnumData OADIMEDFCLO) { }

	// RVA: 0x6CF986C Offset: 0x6CF986C VA: 0x6CF986C
	internal bool MGLIMJBIIIC(BEEnumData OADIMEDFCLO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class ABEJKNNKMIO // TypeDefIndex: 37656
{

	// Fields
	public GameObject CLELKLCMEAB; // 0x10
	public BlockData JHLDGNNCKCJ; // 0x18

	// Methods

	// RVA: 0x6CF9890 Offset: 0x6CF9890 VA: 0x6CF9890
	public void .ctor() { }

	// RVA: 0x6CF9898 Offset: 0x6CF9898 VA: 0x6CF9898
	internal void CECCFNKMFLH() { }
}
