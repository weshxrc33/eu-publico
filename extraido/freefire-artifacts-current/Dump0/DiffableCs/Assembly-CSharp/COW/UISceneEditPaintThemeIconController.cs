// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISceneEditPaintThemeIconController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18848
{

	// Fields
	private SceneEditPaintTool mPaintTool; // 0xB0
	private UIModelOptionalDownload m_ModelDownload; // 0xB8
	private UINewDownloadInfoController m_OptionalResDownloader; // 0xC0
	private bool m_NeedCheckAutoDownload; // 0xC8
	private bool m_NeedCheckAutoDownloadForDownloadTask; // 0xC9
	private UISceneEditPaintThemeIconView m_View; // 0xD0
	private int m_id; // 0xD8
	private List<ResourceID> m_NecessaryResOfPfbs; // 0xE0
	private List<UGCCustomLevelObjectEditorPackageInfo> m_CustomPackageList; // 0xE8
	private UGCSimpleDownloadTask m_DownloadTask; // 0xF0
	private bool m_HaveAdjustCollider; // 0xF8

	// Properties
	private SceneEditPaintTool PaintTool { get; }
	public int ID { get; }

	// Methods

	// RVA: 0x29181FC Offset: 0x29181FC VA: 0x29181FC
	private SceneEditPaintTool get_PaintTool() { }

	// RVA: 0x2918318 Offset: 0x2918318 VA: 0x2918318
	public int get_ID() { }

	// RVA: 0x2918378 Offset: 0x2918378 VA: 0x2918378
	public static ResourceID GetResourceID() { }

	// RVA: 0x2918424 Offset: 0x2918424 VA: 0x2918424 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29186BC Offset: 0x29186BC VA: 0x29186BC Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(0)]
	// RVA: 0x2918734 Offset: 0x2918734 VA: 0x2918734
	public void SetViewData(UGCAI_Procedural_ThemeInfo info) { }

	[IDTag(1)]
	// RVA: 0x29193E0 Offset: 0x29193E0 VA: 0x29193E0
	public void SetViewData(UGCAI_Procedural_Racing_Info info) { }

	// RVA: 0x2918918 Offset: 0x2918918 VA: 0x2918918
	public bool RefreshOptionalMapResDownloader() { }

	// RVA: 0x29195CC Offset: 0x29195CC VA: 0x29195CC
	private void CollectNecessaryOptionalRes() { }

	// RVA: 0x291A600 Offset: 0x291A600 VA: 0x291A600
	public bool StartDownloadIfNeeded() { }

	// RVA: 0x2919F80 Offset: 0x2919F80 VA: 0x2919F80
	public void OnUGCResDownloaderClick(List<ResourceID> resList, bool auto = false) { }

	// RVA: 0x291A268 Offset: 0x291A268 VA: 0x291A268
	private void OnUGCResDownloaderClickForCustomLevelObject(bool auto = false) { }

	// RVA: 0x291A67C Offset: 0x291A67C VA: 0x291A67C
	public bool IsDownloading(bool forceUpdate = false) { }

	// RVA: 0x291A728 Offset: 0x291A728 VA: 0x291A728
	private void OnThemeSelect() { }

	// RVA: 0x291A798 Offset: 0x291A798 VA: 0x291A798
	public void OnItemBtnSelect() { }

	// RVA: 0x291A848 Offset: 0x291A848 VA: 0x291A848
	public void OnItemBtnUnSelect() { }

	// RVA: 0x291A8F8 Offset: 0x291A8F8 VA: 0x291A8F8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x291A9D8 Offset: 0x291A9D8 VA: 0x291A9D8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x291AA64 Offset: 0x291AA64 VA: 0x291AA64
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x291AAEC Offset: 0x291AAEC VA: 0x291AAEC
	private void <SetViewData>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x291ABE0 Offset: 0x291ABE0 VA: 0x291ABE0
	private void <SetViewData>b__15_0() { }

	// RVA: 0x291ACD4 Offset: 0x291ACD4 VA: 0x291ACD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x291ACDC Offset: 0x291ACDC VA: 0x291ACDC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18845
{

	// Fields
	public static readonly UISceneEditPaintThemeIconController.<>c <>9; // 0x0
	public static Action<int> <>9__20_0; // 0x8

	// Methods

	// RVA: 0x291ACE4 Offset: 0x291ACE4 VA: 0x291ACE4
	private static void .cctor() { }

	// RVA: 0x291AD48 Offset: 0x291AD48 VA: 0x291AD48
	public void .ctor() { }

	// RVA: 0x291AD50 Offset: 0x291AD50 VA: 0x291AD50
	internal void <RefreshOptionalMapResDownloader>b__20_0(int codeOfLoadingCustomRes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 18846
{

	// Fields
	public UISceneEditPaintThemeIconController <>4__this; // 0x10
	public List<ResourceID> remainIds; // 0x18

	// Methods

	// RVA: 0x29195C4 Offset: 0x29195C4 VA: 0x29195C4
	public void .ctor() { }

	// RVA: 0x291AD54 Offset: 0x291AD54 VA: 0x291AD54
	internal void <RefreshOptionalMapResDownloader>b__1() { }

	// RVA: 0x291AD70 Offset: 0x291AD70 VA: 0x291AD70
	internal void <RefreshOptionalMapResDownloader>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 18847
{

	// Fields
	public UGCCustomLevelObjectEditorPackageInfo packageInfo; // 0x10

	// Methods

	// RVA: 0x291A5F8 Offset: 0x291A5F8 VA: 0x291A5F8
	public void .ctor() { }

	// RVA: 0x291AD94 Offset: 0x291AD94 VA: 0x291AD94
	internal bool <CollectNecessaryOptionalRes>b__0(UGCCustomLevelObjectEditorPackageInfo p) { }
}
