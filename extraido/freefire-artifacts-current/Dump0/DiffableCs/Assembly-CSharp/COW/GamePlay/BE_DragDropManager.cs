// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class BE_DragDropManager : MonoBehaviour // TypeDefIndex: 37709
{

	// Fields
	public static float ButtonOffsetX; // 0x0
	public static float ButtonOffsetY; // 0x4
	[CompilerGenerated]
	private BE_DragDropItemBase <HINKINNJHKE>k__BackingField; // 0x20
	private BlockData NMAMNCNEAMP; // 0x28
	public UISprite HorizHighLightSprite; // 0x30
	public UISprite VerticalHighLightSprite; // 0x38
	private HashSet<BE_BlockSpot> HPMGIKMLHJP; // 0x40
	private HashSet<BE_SlotSpot> MJGOHOEAGKD; // 0x48
	private bool FLGCFLACOEK; // 0x50
	public UIPanel BlockContainerPanel; // 0x58
	public UIPanel DragRelativePanel; // 0x60
	public UITable CallOutTab; // 0x68
	public UIButton CopyBtn; // 0x70
	public UIButton PasteBtn; // 0x78
	public UIButton ClearButton; // 0x80
	public UIButton ExportBtn; // 0x88
	public UIButton ExportAllBtn; // 0x90
	public UIButton ImportBtn; // 0x98
	public UIButton GotoDefBtn; // 0xA0
	public float DetectionSpotDistance; // 0xA8
	public LNJHBIIDBPM LastHighLight; // 0xB0
	private UIClickMask JHBMPHNDGDK; // 0xB8
	public static readonly Dictionary<string, LocalVarDefineData> LocalVarDefineCache; // 0x8
	public static readonly Dictionary<string, FuncDefineData> FuncDefineCache; // 0x10
	public UIButton BtnClear; // 0xC0
	public UIPanel ClipboardPanel; // 0xC8
	public Transform LineAdjust; // 0xD0
	public UIGrid GridAdjust; // 0xD8
	public UIButton BtnCopy; // 0xE0
	public UIButton BtnPaste; // 0xE8
	public UIButton BtnPopup; // 0xF0
	public UIButton BtnDisable; // 0xF8
	public UIButton BtnEnable; // 0x100
	public UIButton BtnDelete; // 0x108
	public UIButton BtnSaveBlockTemplate; // 0x110
	public UIButton BtnGotoDef; // 0x118
	public UIButton BtnEditFunc; // 0x120
	public GameObject BlockTemplateImageContainer; // 0x128
	public UITexture BlockTemplateImageBg; // 0x130
	private GameObject OACGKMDPCJO; // 0x138
	private Camera EOOPGLBOIEI; // 0x140
	private const int LMIDABFMKKP = 264;
	private const int EBIKHKFDHML = 172;
	private const int LIINDIGCBKN = 44;
	private const int ENGPMONLMFM = 32;
	private float DEOKLOJEALK; // 0x148
	public int m_MargineSpace; // 0x14C
	public int m_displayDistance; // 0x150

	// Properties
	public BE_DragDropItemBase GMDCDKJDKCA { get; set; }
	public BlockData JBKBKOHEDKG { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6D101E4 Offset: 0x6D101E4 VA: 0x6D101E4
	public BE_DragDropItemBase get_CurrentDrag() { }

	[CompilerGenerated]
	// RVA: 0x6D101EC Offset: 0x6D101EC VA: 0x6D101EC
	public void set_CurrentDrag(BE_DragDropItemBase JMBIHKHIHFF) { }

	// RVA: 0x6D101F4 Offset: 0x6D101F4 VA: 0x6D101F4
	public BlockData get_CurrentBlockData() { }

	// RVA: 0x6D09AC8 Offset: 0x6D09AC8 VA: 0x6D09AC8
	public void set_CurrentBlockData(BlockData JMBIHKHIHFF) { }

	// RVA: 0x6D109DC Offset: 0x6D109DC VA: 0x6D109DC
	private void Awake() { }

	// RVA: 0x6D10BB8 Offset: 0x6D10BB8 VA: 0x6D10BB8
	private void Start() { }

	// RVA: 0x6D0042C Offset: 0x6D0042C VA: 0x6D0042C
	public void SetCurrentBlockData(BlockData JHLDGNNCKCJ) { }

	// RVA: 0x6D0CA00 Offset: 0x6D0CA00 VA: 0x6D0CA00
	public void OnDragStart(BE_DragDropItemBase GLOELMJFFAM) { }

	// RVA: 0x6D09744 Offset: 0x6D09744 VA: 0x6D09744
	public void OnDragEnd() { }

	// RVA: 0x6D1116C Offset: 0x6D1116C VA: 0x6D1116C
	public void OnApplicationFocus(bool HIOCAJBMFGH) { }

	// RVA: 0x6D0B548 Offset: 0x6D0B548 VA: 0x6D0B548
	public void AddSpotInToSet(BE_BlockSpot CEEKEHBEFBC) { }

	// RVA: 0x6D11274 Offset: 0x6D11274 VA: 0x6D11274
	public void RemoveFromSpotsSet(BE_BlockSpot CEEKEHBEFBC) { }

	// RVA: 0x6D1131C Offset: 0x6D1131C VA: 0x6D1131C
	public void RemoveHorizSpotFromSet(BE_SlotSpot CEEKEHBEFBC) { }

	// RVA: 0x6D113C4 Offset: 0x6D113C4 VA: 0x6D113C4
	private void LNBOJNBCADH(AIEHMMHFHHC OOJLDIPBHBF) { }

	// RVA: 0x6D11E40 Offset: 0x6D11E40 VA: 0x6D11E40
	private void NNAKNNCPEKF(HEDABIDBKBF LHFEFIBLGJG) { }

	// RVA: 0x6D0BD84 Offset: 0x6D0BD84 VA: 0x6D0BD84
	public void AddBlockSpot(BE_Base KMELCGNCCME) { }

	// RVA: 0x6D1218C Offset: 0x6D1218C VA: 0x6D1218C
	public BE_BlockSpot FindSlotForBlockInAndOut(AIEHMMHFHHC OOJLDIPBHBF) { }

	// RVA: 0x6D07F6C Offset: 0x6D07F6C VA: 0x6D07F6C
	public BE_BlockSpot FindClosestSpotForBlockInAndOut(AIEHMMHFHHC OOJLDIPBHBF) { }

	// RVA: 0x6D12794 Offset: 0x6D12794 VA: 0x6D12794
	public BE_SlotSpot FindClosestSpotHoriz(BE_DataSpot PLHKLMAGALE) { }

	// RVA: 0x6D089FC Offset: 0x6D089FC VA: 0x6D089FC
	public void ShowHighLightSprite(bool AEKINJAMNGF, Vector3 NAMFLEDCGNB, Vector3 MIKKIMGJLHB) { }

	// RVA: 0x6D07E08 Offset: 0x6D07E08 VA: 0x6D07E08
	public void CloseHighLightSprite() { }

	// RVA: 0x6D12EC0 Offset: 0x6D12EC0 VA: 0x6D12EC0
	public BE_Base FindDataBlockAncestorBlock(BE_DataBlock LHFEFIBLGJG) { }

	// RVA: 0x6D124E0 Offset: 0x6D124E0 VA: 0x6D124E0
	public AIEHMMHFHHC FindProcessBlockAncestor(AIEHMMHFHHC OOJLDIPBHBF) { }

	// RVA: 0x6D131E0 Offset: 0x6D131E0 VA: 0x6D131E0
	public void OnCopyBtn() { }

	// RVA: 0x6D1324C Offset: 0x6D1324C VA: 0x6D1324C
	public void CopyData() { }

	// RVA: 0x6D134E4 Offset: 0x6D134E4 VA: 0x6D134E4
	public void ExportUserBlockData() { }

	// RVA: 0x6D13848 Offset: 0x6D13848 VA: 0x6D13848
	public void CacheClonedDefineDataForUI(BlockData JHLDGNNCKCJ) { }

	// RVA: 0x6D139F4 Offset: 0x6D139F4 VA: 0x6D139F4
	public void PasteData(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x6D14338 Offset: 0x6D14338 VA: 0x6D14338
	public void OnPasteBtn() { }

	// RVA: 0x6D14474 Offset: 0x6D14474 VA: 0x6D14474
	public void ExportAllUserBlockData() { }

	// RVA: 0x6D145D4 Offset: 0x6D145D4 VA: 0x6D145D4
	public void ImportUserBlockData() { }

	// RVA: 0x6D1371C Offset: 0x6D1371C VA: 0x6D1371C
	private void OHGMPACKODA(bool FDAHOFCDCEC) { }

	// RVA: 0x6D13E38 Offset: 0x6D13E38 VA: 0x6D13E38
	private void EDECBECBAGJ() { }

	// RVA: 0x6D00494 Offset: 0x6D00494 VA: 0x6D00494
	public void GotoBlockDef() { }

	// RVA: 0x6D13F70 Offset: 0x6D13F70 VA: 0x6D13F70
	public HPNAGNFDLOA BuildPasteCommand(BlockData DILEKHGEODF, int KPOPBJOJPNH) { }

	// RVA: 0x6D0FAB4 Offset: 0x6D0FAB4 VA: 0x6D0FAB4
	public void ShowOptBtn() { }

	// RVA: 0x6D15250 Offset: 0x6D15250 VA: 0x6D15250
	public void ShowPasteAndClearAllBtn() { }

	// RVA: 0x6D1500C Offset: 0x6D1500C VA: 0x6D1500C
	private void ANDLEDILFGM() { }

	// RVA: 0x6D10A48 Offset: 0x6D10A48 VA: 0x6D10A48
	public void CancelMaskClick(bool CJIOBAELOLK = true) { }

	// RVA: 0x6D1567C Offset: 0x6D1567C VA: 0x6D1567C
	private void LGOMDBDOPFH() { }

	// RVA: 0x6D156E8 Offset: 0x6D156E8 VA: 0x6D156E8
	public void ClearAllBlock() { }

	// RVA: 0x6D15A64 Offset: 0x6D15A64 VA: 0x6D15A64
	public void ClearGraphConfirmCallBack() { }

	// RVA: 0x6D15C5C Offset: 0x6D15C5C VA: 0x6D15C5C
	public void ClearCurrentGraph() { }

	// RVA: 0x6D15D5C Offset: 0x6D15D5C VA: 0x6D15D5C
	public BlockData GetHighLightBlockData() { }

	// RVA: 0x6D07710 Offset: 0x6D07710 VA: 0x6D07710
	public void SetCurrentHighLight(LNJHBIIDBPM OKJGHGMJKMK, bool EFOAPKBHKGO, bool GHOKEEABHEI = false) { }

	// RVA: 0x6D098F8 Offset: 0x6D098F8 VA: 0x6D098F8
	public void CloseAllHighLight() { }

	// RVA: 0x6D0F380 Offset: 0x6D0F380 VA: 0x6D0F380
	public bool CheckAllGraphItemLimit(int LANCHMEELCA) { }

	// RVA: 0x6D15E60 Offset: 0x6D15E60 VA: 0x6D15E60
	public bool CheckDataBlockNestLimit(BE_SlotSpot CEEKEHBEFBC, BE_DataBlock LHFEFIBLGJG) { }

	// RVA: 0x6D160C4 Offset: 0x6D160C4 VA: 0x6D160C4
	public int GetDataBlockDepth(HEDABIDBKBF LHFEFIBLGJG) { }

	// RVA: 0x6D0C8A8 Offset: 0x6D0C8A8 VA: 0x6D0C8A8
	public void SetDraggingPanelDepth(BE_Base FDCDDBCEDBC) { }

	// RVA: 0x6D0F758 Offset: 0x6D0F758 VA: 0x6D0F758
	public void AddRootBlockDataFacadePanel(BlockData JHLDGNNCKCJ, bool PBBNEOGFJDL = false, bool LBIAEDIFFGB = true) { }

	// RVA: 0x6D167BC Offset: 0x6D167BC VA: 0x6D167BC
	public void RemoveRootBlockDataFacadePanelAfterParentChanged(BlockData JHLDGNNCKCJ) { }

	// RVA: 0x6D16ADC Offset: 0x6D16ADC VA: 0x6D16ADC
	public void InitGraphBlockPanelDepth(BlockData JHLDGNNCKCJ, int JBHEOGJJMGB) { }

	// RVA: 0x6D163FC Offset: 0x6D163FC VA: 0x6D163FC
	public void ResortBlockRootPanelDepth(BE_Base FDCDDBCEDBC) { }

	// RVA: 0x6D16D4C Offset: 0x6D16D4C VA: 0x6D16D4C
	public void UpdateClipboardPanelDepth() { }

	// RVA: 0x6D16EBC Offset: 0x6D16EBC VA: 0x6D16EBC
	private void OnDestroy() { }

	// RVA: 0x6D16F40 Offset: 0x6D16F40 VA: 0x6D16F40
	private void ELOBHNMNFGH() { }

	// RVA: 0x6D1024C Offset: 0x6D1024C VA: 0x6D1024C
	public void RefreshAdjustPanel() { }

	// RVA: 0x6D17284 Offset: 0x6D17284 VA: 0x6D17284
	private void OHADPADMIBA() { }

	// RVA: 0x6D172E4 Offset: 0x6D172E4 VA: 0x6D172E4
	private void LIGOLODOOPM() { }

	// RVA: 0x6D17570 Offset: 0x6D17570 VA: 0x6D17570
	private Vector2 DFNPBDPFAOI(BE_Base CMJIENANJBA) { }

	// RVA: 0x6D1763C Offset: 0x6D1763C VA: 0x6D1763C
	private void GDONADGKNDM(BE_Base CCPIDIPIAJB) { }

	// RVA: 0x6D176C4 Offset: 0x6D176C4 VA: 0x6D176C4
	private void JGGMEANBLOC() { }

	// RVA: 0x6D18A38 Offset: 0x6D18A38 VA: 0x6D18A38
	private void NKONFJGONHI() { }

	// RVA: 0x6D18E20 Offset: 0x6D18E20 VA: 0x6D18E20
	private void EEFFELAKKJE() { }

	// RVA: 0x6D190E0 Offset: 0x6D190E0 VA: 0x6D190E0
	private void IFOCMMEHFDH() { }

	// RVA: 0x6D1939C Offset: 0x6D1939C VA: 0x6D1939C
	public void DeleteCurrentBlock() { }

	// RVA: 0x6D1A5F0 Offset: 0x6D1A5F0 VA: 0x6D1A5F0
	private void IEEABIHDPFN() { }

	// RVA: 0x6D1A9D4 Offset: 0x6D1A9D4 VA: 0x6D1A9D4
	private void IPAGHIGPJGC() { }

	[IteratorStateMachine]
	// RVA: 0x6D1AB88 Offset: 0x6D1AB88 VA: 0x6D1AB88
	private IEnumerator MCLIIBLAMPL() { }

	// RVA: 0x6D16FA0 Offset: 0x6D16FA0 VA: 0x6D16FA0
	private bool MPEGNOIGEDA() { }

	// RVA: 0x6D1AC3C Offset: 0x6D1AC3C VA: 0x6D1AC3C
	public void .ctor() { }

	// RVA: 0x6D1AD38 Offset: 0x6D1AD38 VA: 0x6D1AD38
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x6D1AE38 Offset: 0x6D1AE38 VA: 0x6D1AE38
	private void DPMLEBHHMDL() { }

	[CompilerGenerated]
	// RVA: 0x6D1AE40 Offset: 0x6D1AE40 VA: 0x6D1AE40
	private void OGAMPFDNKLM() { }

	[CompilerGenerated]
	// RVA: 0x6D1AE48 Offset: 0x6D1AE48 VA: 0x6D1AE48
	private bool AOPCCHGEMKN(BlockData OADIMEDFCLO) { }

	[CompilerGenerated]
	// RVA: 0x6D1AEB8 Offset: 0x6D1AEB8 VA: 0x6D1AEB8
	private void FMMLNOFIFFJ() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class HHLADNKHHEJ // TypeDefIndex: 37707
{

	// Fields
	public BlockData CNHKMMFNBJG; // 0x10

	// Methods

	// RVA: 0x6D1AEBC Offset: 0x6D1AEBC VA: 0x6D1AEBC
	public void .ctor() { }

	// RVA: 0x6D1AEC4 Offset: 0x6D1AEC4 VA: 0x6D1AEC4
	internal void MBFGPIKFIAB() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MMNABFHNAIJ : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37708
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public BE_DragDropManager GNOIJAKDDPN; // 0x20
	private BE_Base CPCLNMGFKCK; // 0x28
	private UIRoot BGMHMCPKBOP; // 0x30
	private RenderTexture PMHJALDMKNN; // 0x38
	private Transform KCPODNEJNKD; // 0x40
	private Vector3 OFLHNENLKAM; // 0x48
	private List<UIWidget> FIBPGNKNGFD; // 0x58
	private List<bool> GJAJKNJJGLE; // 0x60

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6D1AEF8 Offset: 0x6D1AEF8 VA: 0x6D1AEF8
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6D1AF24 Offset: 0x6D1AF24 VA: 0x6D1AF24 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6D1AF28 Offset: 0x6D1AF28 VA: 0x6D1AF28 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6D1C030 Offset: 0x6D1C030 VA: 0x6D1C030 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6D1C038 Offset: 0x6D1C038 VA: 0x6D1C038 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6D1C078 Offset: 0x6D1C078 VA: 0x6D1C078 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
