// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[AddComponentMenu("")]
public class UIUGCHudSceneEditLocalFileController : UIPopupWindowController, IEasyList // TypeDefIndex: 33532
{

	// Fields
	private UIHudSceneEditLocalFilePanelView m_View; // 0xF0
	private UIUGCHudSceneEditLocalFileController.EOpenMode m_OpenMode; // 0xF8
	private MFABJLNMPLP m_ResourceType; // 0xFC
	private UIUGCHudSceneEditLocalFileController.EViewMode m_CurrentViewMode; // 0x100
	private List<int> m_TabList; // 0x108
	private Dictionary<int, UIUGCHudSceneEditLocalFileController.FileTypeTabData> m_TabDataDictionary; // 0x110
	private UIUGCHudSceneEditLocalFileController.ESortFliterType m_CurrentSelectdSortFliter; // 0x118
	private UIUGCHudSceneEditLocalFileController.EFilterType m_CurrentSelectdFilterType; // 0x11C
	private List<UIUGCHudSceneEditLocalFileTypeItemController> m_FileTypeTabItemCache; // 0x120
	private UIClickMask m_ClickMask; // 0x128
	private GameObject[] m_SortHighLightArray; // 0x130
	private UILabel[] m_SortLabelsArray; // 0x138
	private GameObject[] m_FilterHighLightArray; // 0x140
	private UILabel[] m_FilterLabelsArray; // 0x148
	private UGCAssetExplorer m_Explorer; // 0x150
	private BNOIPMIBMLF m_Game; // 0x158
	private SceneEditResourceShopManager m_ShopManager; // 0x160
	private UGCAssetMetadata m_SelectedAssetMetadata; // 0x168
	private UINewDownloadInfoController mDownloadCtrl; // 0x170
	private ShowPreview m_ShowPreview; // 0x178
	private Vector2Int m_PreviewTextureSize; // 0x180
	private bool m_IsReferencedByMap; // 0x188
	private List<string> m_TipsData; // 0x190
	private UGCQuery m_Query; // 0x198

	// Properties
	private bool IsSearch { get; }
	private List<UGCAssetMetadata> CurrTypeAssetList { get; }

	// Methods

	// RVA: 0x59ADBF8 Offset: 0x59ADBF8 VA: 0x59ADBF8
	public static void OpenLocalFile(UIUGCHudSceneEditLocalFileController.EOpenMode openMode = 0, MFABJLNMPLP resourceType = 0, string uuidWithVersion = "") { }

	// RVA: 0x59AE37C Offset: 0x59AE37C VA: 0x59AE37C
	private bool get_IsSearch() { }

	// RVA: 0x59AE474 Offset: 0x59AE474 VA: 0x59AE474
	private List<UGCAssetMetadata> get_CurrTypeAssetList() { }

	// RVA: 0x59AE584 Offset: 0x59AE584 VA: 0x59AE584
	public static ResourceID GetResourceID() { }

	// RVA: 0x59AE638 Offset: 0x59AE638 VA: 0x59AE638 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x59AFA7C Offset: 0x59AFA7C VA: 0x59AFA7C
	private List<UGCAssetMetadata> RefreshQuery() { }

	// RVA: 0x59AFF44 Offset: 0x59AFF44 VA: 0x59AFF44
	private void OnBtnFilterAllClicked() { }

	// RVA: 0x59B08DC Offset: 0x59B08DC VA: 0x59B08DC
	private void OnBtnFilterMapRefClicked() { }

	// RVA: 0x59B07F8 Offset: 0x59B07F8 VA: 0x59B07F8
	private void RefreshRefFilterState() { }

	// RVA: 0x59B09D0 Offset: 0x59B09D0 VA: 0x59B09D0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x59ADE00 Offset: 0x59ADE00 VA: 0x59ADE00
	public void SetViewData(UIUGCHudSceneEditLocalFileController.EOpenMode openMode, MFABJLNMPLP resourceType, string uuidWithVersion = "") { }

	// RVA: 0x59B1090 Offset: 0x59B1090 VA: 0x59B1090
	private UGCAssetMetadata GetAssetMetaData(List<UGCAssetMetadata> list, string uuidWithVersion) { }

	// RVA: 0x59B022C Offset: 0x59B022C VA: 0x59B022C
	private void RefreshFilterButtonState(UIUGCHudSceneEditLocalFileController.EFilterType eFilterType) { }

	// RVA: 0x59B1378 Offset: 0x59B1378 VA: 0x59B1378
	private void RefreshSortButtonState(UIUGCHudSceneEditLocalFileController.ESortFliterType sort) { }

	// RVA: 0x59B0BA8 Offset: 0x59B0BA8 VA: 0x59B0BA8
	private void RefreshFileTypeTabDataList(bool showAllType = true) { }

	// RVA: 0x59B0034 Offset: 0x59B0034 VA: 0x59B0034
	private void RefreshFileTypeCount() { }

	// RVA: 0x59B17F0 Offset: 0x59B17F0 VA: 0x59B17F0
	private void RefreshSelectButtonState(MFABJLNMPLP type) { }

	// RVA: 0x59B1988 Offset: 0x59B1988 VA: 0x59B1988
	private void OnCloseBtnClicked() { }

	// RVA: 0x59B1ADC Offset: 0x59B1ADC VA: 0x59B1ADC
	private void OnBtnModeClicked() { }

	// RVA: 0x59B1B60 Offset: 0x59B1B60 VA: 0x59B1B60
	private void RefreshTableData(List<UGCAssetMetadata> list) { }

	// RVA: 0x59B03BC Offset: 0x59B03BC VA: 0x59B03BC
	private void RefreshViewMode(List<UGCAssetMetadata> list, UGCAssetMetadata selected) { }

	// RVA: 0x59B2008 Offset: 0x59B2008 VA: 0x59B2008
	private void OnHelpBtnClicked() { }

	// RVA: 0x59B2134 Offset: 0x59B2134 VA: 0x59B2134
	private void OnBtnFilterClicked() { }

	// RVA: 0x59B227C Offset: 0x59B227C VA: 0x59B227C
	private void OnBtnSortClicked() { }

	// RVA: 0x59B23A4 Offset: 0x59B23A4 VA: 0x59B23A4
	private void OnBtnGoToStoreClicked() { }

	// RVA: 0x59B24F8 Offset: 0x59B24F8 VA: 0x59B24F8
	private void OnBtnSortNameClicked() { }

	// RVA: 0x59B25E0 Offset: 0x59B25E0 VA: 0x59B25E0
	private void OnBtnSortDateClicked() { }

	// RVA: 0x59B26CC Offset: 0x59B26CC VA: 0x59B26CC
	private void OnBtnSortTypeClicked() { }

	// RVA: 0x59B27B8 Offset: 0x59B27B8 VA: 0x59B27B8
	private void OnBtnSortSizeClicked() { }

	// RVA: 0x59B28A4 Offset: 0x59B28A4 VA: 0x59B28A4
	private void OnBtnClearClicked() { }

	// RVA: 0x59AF7D0 Offset: 0x59AF7D0 VA: 0x59AF7D0
	private void OnSearchInputChange() { }

	// RVA: 0x59B2980 Offset: 0x59B2980 VA: 0x59B2980
	private void OnSearchInputSubmit() { }

	// RVA: 0x59B2CE0 Offset: 0x59B2CE0 VA: 0x59B2CE0
	private void OnBtnUseClicked() { }

	// RVA: 0x59B319C Offset: 0x59B319C VA: 0x59B319C
	private void OnBtnUploadClicked() { }

	// RVA: 0x59B342C Offset: 0x59B342C VA: 0x59B342C
	private void OnBtnDeleteClicked() { }

	// RVA: 0x59B3B58 Offset: 0x59B3B58 VA: 0x59B3B58
	private void OnFileInputSubmit() { }

	// RVA: 0x59B3D2C Offset: 0x59B3D2C VA: 0x59B3D2C
	private void OnBtnRenameClicked() { }

	// RVA: 0x59B12B0 Offset: 0x59B12B0 VA: 0x59B12B0
	private void SetSelectedTypeData(MFABJLNMPLP type, UGCAssetMetadata selected) { }

	// RVA: 0x59B3DA0 Offset: 0x59B3DA0 VA: 0x59B3DA0 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x59B3FA8 Offset: 0x59B3FA8 VA: 0x59B3FA8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x59B1D18 Offset: 0x59B1D18 VA: 0x59B1D18
	private void EmptyDetailsView() { }

	// RVA: 0x59B4018 Offset: 0x59B4018 VA: 0x59B4018
	private void OnItemClicked(UGCAssetMetadata assetMetadata) { }

	// RVA: 0x59B45FC Offset: 0x59B45FC VA: 0x59B45FC
	private void ShowFileDetails(UGCAssetMetadata assetMetadata) { }

	// RVA: 0x59B4DF0 Offset: 0x59B4DF0 VA: 0x59B4DF0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x59B4E74 Offset: 0x59B4E74 VA: 0x59B4E74
	private void <OnBtnUploadClicked>b__64_0() { }

	[CompilerGenerated]
	// RVA: 0x59B4FAC Offset: 0x59B4FAC VA: 0x59B4FAC
	private void <OnBtnDeleteClicked>b__65_0() { }

	[CompilerGenerated]
	// RVA: 0x59B5010 Offset: 0x59B5010 VA: 0x59B5010
	private void <OnBtnDeleteClicked>b__65_1() { }

	// RVA: 0x59B5074 Offset: 0x59B5074 VA: 0x59B5074
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x59B507C Offset: 0x59B507C VA: 0x59B507C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EOpenMode // TypeDefIndex: 33525
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudSceneEditLocalFileController.EOpenMode Normal = 0;
	public const UIUGCHudSceneEditLocalFileController.EOpenMode Upload = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EViewMode // TypeDefIndex: 33526
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudSceneEditLocalFileController.EViewMode Details = 0;
	public const UIUGCHudSceneEditLocalFileController.EViewMode Preview = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESortFliterType // TypeDefIndex: 33527
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudSceneEditLocalFileController.ESortFliterType Name = 0;
	public const UIUGCHudSceneEditLocalFileController.ESortFliterType Date = 1;
	public const UIUGCHudSceneEditLocalFileController.ESortFliterType Type = 2;
	public const UIUGCHudSceneEditLocalFileController.ESortFliterType Size = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EFilterType // TypeDefIndex: 33528
{

	// Fields
	public int value__; // 0x0
	public const UIUGCHudSceneEditLocalFileController.EFilterType All = 0;
	public const UIUGCHudSceneEditLocalFileController.EFilterType MapRef = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FileTypeTabData // TypeDefIndex: 33531
{

	// Fields
	public MFABJLNMPLP Type; // 0x10
	private UIUGCHudSceneEditLocalFileController.ESortFliterType m_eSortFliterType; // 0x14
	[CompilerGenerated]
	private List<UGCAssetMetadata> <TypeAssets>k__BackingField; // 0x18
	public Action<MFABJLNMPLP, UGCAssetMetadata> OnClick; // 0x20

	// Properties
	public string Name { get; }
	public int Count { get; }
	public List<UGCAssetMetadata> TypeAssets { get; set; }

	// Methods

	// RVA: 0x59B5084 Offset: 0x59B5084 VA: 0x59B5084
	public string get_Name() { }

	// RVA: 0x59B1758 Offset: 0x59B1758 VA: 0x59B1758
	public int get_Count() { }

	[CompilerGenerated]
	// RVA: 0x59B50E8 Offset: 0x59B50E8 VA: 0x59B50E8
	public List<UGCAssetMetadata> get_TypeAssets() { }

	[CompilerGenerated]
	// RVA: 0x59B50F0 Offset: 0x59B50F0 VA: 0x59B50F0
	private void set_TypeAssets(List<UGCAssetMetadata> value) { }

	// RVA: 0x59AFCC0 Offset: 0x59AFCC0 VA: 0x59AFCC0
	public void RefreshAssets(List<UGCAssetMetadata> assetDataList) { }

	// RVA: 0x59B16AC Offset: 0x59B16AC VA: 0x59B16AC
	public void Sort(UIUGCHudSceneEditLocalFileController.ESortFliterType eSortFliterType) { }

	// RVA: 0x59B50F8 Offset: 0x59B50F8 VA: 0x59B50F8
	private void SortFileList() { }

	// RVA: 0x59AF88C Offset: 0x59AF88C VA: 0x59AF88C
	public void .ctor(MFABJLNMPLP type, Action<MFABJLNMPLP, UGCAssetMetadata> onClick) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33529
{

	// Fields
	public static readonly UIUGCHudSceneEditLocalFileController.FileTypeTabData.<>c <>9; // 0x0
	public static Comparison<UGCAssetMetadata> <>9__12_1; // 0x8
	public static Comparison<UGCAssetMetadata> <>9__12_2; // 0x10
	public static Comparison<UGCAssetMetadata> <>9__12_3; // 0x18

	// Methods

	// RVA: 0x59B54E4 Offset: 0x59B54E4 VA: 0x59B54E4
	private static void .cctor() { }

	// RVA: 0x59B5548 Offset: 0x59B5548 VA: 0x59B5548
	public void .ctor() { }

	// RVA: 0x59B5550 Offset: 0x59B5550 VA: 0x59B5550
	internal int <SortFileList>b__12_1(UGCAssetMetadata a, UGCAssetMetadata b) { }

	// RVA: 0x59B55D4 Offset: 0x59B55D4 VA: 0x59B55D4
	internal int <SortFileList>b__12_2(UGCAssetMetadata a, UGCAssetMetadata b) { }

	// RVA: 0x59B5670 Offset: 0x59B5670 VA: 0x59B5670
	internal int <SortFileList>b__12_3(UGCAssetMetadata a, UGCAssetMetadata b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 33530
{

	// Fields
	public string locale; // 0x10

	// Methods

	// RVA: 0x59B54DC Offset: 0x59B54DC VA: 0x59B54DC
	public void .ctor() { }

	// RVA: 0x59B56A4 Offset: 0x59B56A4 VA: 0x59B56A4
	internal int <SortFileList>b__0(UGCAssetMetadata a, UGCAssetMetadata b) { }
}
