// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudEditListController : UIPopupWindowController, IEasyList // TypeDefIndex: 19469
{

	// Fields
	public static bool ShowHudTemplateTutorial; // 0x0
	private UIUGCHudEditListView m_View; // 0xF0
	private UIModelUGCHudEdit m_Model; // 0xF8
	private UIModelSceneEdit m_ModelScene; // 0x100
	private UIModelUGCResourceSelect m_ResourceModel; // 0x108
	private UGCAssetExplorer m_Explorer; // 0x110
	private LEJFMDDMNOH m_CurrentHudData; // 0x118
	private HNJILLNEILK m_CurrentEditState; // 0x120
	private List<LEJFMDDMNOH> m_Prefabs; // 0x128
	private UIUGCHudEditPopupMenuPanelController m_MenuPanel; // 0x130
	private UIUGCHudEditPopupMenuPanelController.MenuItemData[] m_MenuItemDatas; // 0x138
	private UGCHudPrefabRoot m_PrefabPreview; // 0x140
	private int m_SelectedIndex; // 0x148
	private GameObject m_ScreenshotCameraObject; // 0x150
	private Camera m_ScreenshotCamera; // 0x158
	private const int m_ScreenshotWidth = 172;
	private const int m_ScreenshotHeight = 100;
	private bool m_OpenEditUI; // 0x160
	private BNOIPMIBMLF m_SceneEditGame; // 0x168
	private ulong m_StartTime; // 0x170
	private HashSet<string> NamesForDuplicationCheck; // 0x178
	private Color m_DefaultButtonHoverColor; // 0x180
	private Color m_DefaultButtonPressedColor; // 0x190

	// Methods

	// RVA: 0x2BE087C Offset: 0x2BE087C VA: 0x2BE087C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BE0928 Offset: 0x2BE0928 VA: 0x2BE0928 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BE1858 Offset: 0x2BE1858 VA: 0x2BE1858
	private void OnEnable() { }

	// RVA: 0x2BE1978 Offset: 0x2BE1978 VA: 0x2BE1978
	private void OnDisable() { }

	// RVA: 0x2BE1AA0 Offset: 0x2BE1AA0 VA: 0x2BE1AA0
	private void Start() { }

	// RVA: 0x2BE1C98 Offset: 0x2BE1C98 VA: 0x2BE1C98 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2BE1F24 Offset: 0x2BE1F24 VA: 0x2BE1F24
	private LEJFMDDMNOH CreateGuideHudPrefab() { }

	// RVA: 0x2BE2140 Offset: 0x2BE2140 VA: 0x2BE2140
	private LEJFMDDMNOH CreateEmptyHudPrefab() { }

	// RVA: 0x2BE1634 Offset: 0x2BE1634 VA: 0x2BE1634
	private void RefreshHudList() { }

	// RVA: 0x2BE22EC Offset: 0x2BE22EC VA: 0x2BE22EC
	private void UpdateHudPrefabList() { }

	// RVA: 0x2BE2520 Offset: 0x2BE2520 VA: 0x2BE2520
	private void RebuildPrefab() { }

	// RVA: 0x2BE271C Offset: 0x2BE271C VA: 0x2BE271C
	private void OnEntityGetter(UiUgcBeEntitygetterContext data) { }

	// RVA: 0x2BE27CC Offset: 0x2BE27CC VA: 0x2BE27CC
	private void OnNewBtnClick() { }

	// RVA: 0x2BE29C8 Offset: 0x2BE29C8 VA: 0x2BE29C8
	private void OnFinalSelected(string assetKey, int itemID) { }

	// RVA: 0x2BE2AB4 Offset: 0x2BE2AB4 VA: 0x2BE2AB4
	public void InstantiateHudTemplate(UGCAssetMetadata metaData) { }

	// RVA: 0x2BE3434 Offset: 0x2BE3434 VA: 0x2BE3434
	private void OnClickUseTemplate() { }

	// RVA: 0x2BE3020 Offset: 0x2BE3020 VA: 0x2BE3020
	private string GetNewHudNameFromTemplate(LEJFMDDMNOH templateHudData) { }

	// RVA: 0x2BE36DC Offset: 0x2BE36DC VA: 0x2BE36DC
	private void OnLayoutGuide(int value) { }

	// RVA: 0x2BE3810 Offset: 0x2BE3810 VA: 0x2BE3810
	private void OnCloseHudEditList() { }

	// RVA: 0x2BE3874 Offset: 0x2BE3874 VA: 0x2BE3874
	private void OnClickEditPrefab() { }

	// RVA: 0x2BE43D0 Offset: 0x2BE43D0 VA: 0x2BE43D0
	private void OnClickScript() { }

	// RVA: 0x2BE492C Offset: 0x2BE492C VA: 0x2BE492C
	private void DoMenuRename() { }

	// RVA: 0x2BE4AF4 Offset: 0x2BE4AF4 VA: 0x2BE4AF4
	private void DoMenuCopy() { }

	// RVA: 0x2BE4E60 Offset: 0x2BE4E60 VA: 0x2BE4E60
	private string GetNewHudNameForCopy(string baseName) { }

	// RVA: 0x2BE51AC Offset: 0x2BE51AC VA: 0x2BE51AC
	private void DoMenuSaveTemplate() { }

	[IteratorStateMachine]
	// RVA: 0x2BE5334 Offset: 0x2BE5334 VA: 0x2BE5334
	private IEnumerator GenerateHudTemplateImage() { }

	// RVA: 0x2BE5410 Offset: 0x2BE5410 VA: 0x2BE5410
	private void DoMenuDelete() { }

	// RVA: 0x2BE17CC Offset: 0x2BE17CC VA: 0x2BE17CC
	private void ForceSelectItem(int index) { }

	// RVA: 0x2BE5698 Offset: 0x2BE5698 VA: 0x2BE5698
	private void SelectItem(int index) { }

	// RVA: 0x2BE5894 Offset: 0x2BE5894 VA: 0x2BE5894
	private void LongPressItem(int index, Vector3 position) { }

	// RVA: 0x2BE5BA4 Offset: 0x2BE5BA4 VA: 0x2BE5BA4 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2BE5D58 Offset: 0x2BE5D58 VA: 0x2BE5D58 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2BE3C78 Offset: 0x2BE3C78 VA: 0x2BE3C78
	private void UpdateEditState() { }

	// RVA: 0x2BE4650 Offset: 0x2BE4650 VA: 0x2BE4650
	private void UpdateClickScriptButtonLable() { }

	// RVA: 0x2BE47C4 Offset: 0x2BE47C4 VA: 0x2BE47C4
	private void RefreshItemView() { }

	// RVA: 0x2BE5E58 Offset: 0x2BE5E58 VA: 0x2BE5E58
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2BE5F54 Offset: 0x2BE5F54 VA: 0x2BE5F54
	private void <DoMenuRename>b__41_0(string newName) { }

	[CompilerGenerated]
	// RVA: 0x2BE60EC Offset: 0x2BE60EC VA: 0x2BE60EC
	private void <DoMenuDelete>b__47_0() { }

	// RVA: 0x2BE61B8 Offset: 0x2BE61B8 VA: 0x2BE61B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BE61C0 Offset: 0x2BE61C0 VA: 0x2BE61C0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19466
{

	// Fields
	public static readonly UIUGCHudEditListController.<>c <>9; // 0x0
	public static Comparison<LEJFMDDMNOH> <>9__29_0; // 0x8

	// Methods

	// RVA: 0x2BE61C8 Offset: 0x2BE61C8 VA: 0x2BE61C8
	private static void .cctor() { }

	// RVA: 0x2BE622C Offset: 0x2BE622C VA: 0x2BE622C
	public void .ctor() { }

	// RVA: 0x2BE6234 Offset: 0x2BE6234 VA: 0x2BE6234
	internal int <UpdateHudPrefabList>b__29_0(LEJFMDDMNOH a, LEJFMDDMNOH b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 19467
{

	// Fields
	public UIUGCHudEditorController editorUI; // 0x10
	public UIUGCHudEditListController <>4__this; // 0x18

	// Methods

	// RVA: 0x2BE3C70 Offset: 0x2BE3C70 VA: 0x2BE3C70
	public void .ctor() { }

	// RVA: 0x2BE6268 Offset: 0x2BE6268 VA: 0x2BE6268
	internal void <OnClickEditPrefab>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GenerateHudTemplateImage>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19468
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCHudEditListController <>4__this; // 0x20
	private UITutorialIndicatorController <tutorialIndicator>5__2; // 0x28
	private bool <isTutorialIndicatorHided>5__3; // 0x30
	private RenderTexture <renderTexture>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2BE53E4 Offset: 0x2BE53E4 VA: 0x2BE53E4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2BE6414 Offset: 0x2BE6414 VA: 0x2BE6414 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2BE6418 Offset: 0x2BE6418 VA: 0x2BE6418 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2BE6D38 Offset: 0x2BE6D38 VA: 0x2BE6D38 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2BE6D40 Offset: 0x2BE6D40 VA: 0x2BE6D40 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2BE6D80 Offset: 0x2BE6D80 VA: 0x2BE6D80 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
