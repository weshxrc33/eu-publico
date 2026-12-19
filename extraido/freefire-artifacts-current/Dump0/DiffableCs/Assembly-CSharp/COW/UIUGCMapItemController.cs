// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIUGCMapItemController : UIBaseController, IUIModelDataChangeObserver, UITable2.IUITable2Item // TypeDefIndex: 23715
{

	// Fields
	private UIUGCMapItemView m_View; // 0xB0
	private UIModelSceneEdit m_Model; // 0xB8
	private UIModelMapOpeningInfo m_MapModel; // 0xC0
	private SceneEditSlotInfo m_Info; // 0xC8
	private Action m_OnClickAction; // 0xD0
	private bool m_NeedCheckDuoVersion; // 0xD8
	private UINavigationUtil.UINavigationFrom m_From; // 0xDC
	private string m_FromInfo; // 0xE0
	private UIPopupWindowController m_ExposureAllowedPopup; // 0xE8
	protected int m_Table2ItemIndex; // 0xF0
	private UIUGCHotIndicatorController m_HotIndicatorCtrl; // 0xF8
	private EditorConnectionMode m_OfflineMode; // 0x100

	// Properties
	public SceneEditSlotInfo Info { get; }

	// Methods

	// RVA: 0x40B7F44 Offset: 0x40B7F44 VA: 0x40B7F44
	public SceneEditSlotInfo get_Info() { }

	// RVA: 0x40B7F9C Offset: 0x40B7F9C VA: 0x40B7F9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x40B8048 Offset: 0x40B8048 VA: 0x40B8048 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40B8434 Offset: 0x40B8434 VA: 0x40B8434 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x40B84C8 Offset: 0x40B84C8 VA: 0x40B84C8
	private void ReleaseRuntimeMapTexture() { }

	// RVA: 0x40B8614 Offset: 0x40B8614 VA: 0x40B8614
	private void OpenWorkshopDetail() { }

	// RVA: 0x40B8754 Offset: 0x40B8754 VA: 0x40B8754
	private void ShowLockedTip() { }

	// RVA: 0x40B88C0 Offset: 0x40B88C0 VA: 0x40B88C0
	private void OnBtnClick() { }

	// RVA: 0x40B893C Offset: 0x40B893C VA: 0x40B893C
	private void RefreshDuoVersion() { }

	// RVA: 0x40B8A58 Offset: 0x40B8A58 VA: 0x40B8A58 Slot: 58
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x40B9EEC Offset: 0x40B9EEC VA: 0x40B9EEC
	public void SetExposureAllowedPopup(UIPopupWindowController popup) { }

	// RVA: 0x40B9DE0 Offset: 0x40B9DE0 VA: 0x40B9DE0
	private void RefreshExposureContext() { }

	// RVA: 0x40B9F64 Offset: 0x40B9F64 VA: 0x40B9F64 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40BA0C0 Offset: 0x40BA0C0 VA: 0x40BA0C0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40B8D48 Offset: 0x40B8D48 VA: 0x40B8D48
	private void RefreshLastPlayTxt(SceneEditSlotInfo info) { }

	// RVA: 0x40B9244 Offset: 0x40B9244 VA: 0x40B9244
	private void RefreshMapNameTxt(string name) { }

	// RVA: 0x40B92C0 Offset: 0x40B92C0 VA: 0x40B92C0
	private void RefreshMapModeTxt(SceneEditSlotInfo info) { }

	// RVA: 0x40B93F8 Offset: 0x40B93F8 VA: 0x40B93F8
	private void RefreshLikeLabel(ulong likeCount, ulong dislikeCount, float likeRate) { }

	// RVA: 0x40B94AC Offset: 0x40B94AC VA: 0x40B94AC
	private void RefreshLabelSubscribeCount(SceneEditSlotInfo info) { }

	// RVA: 0x40B9548 Offset: 0x40B9548 VA: 0x40B9548
	private void RefreshLabelHeatCount(ulong count) { }

	// RVA: 0x40B9730 Offset: 0x40B9730 VA: 0x40B9730
	private void RefreshCDNMap(SceneEditSlotInfo slotInfo) { }

	[IDTag(0)]
	// RVA: 0x40BA7AC Offset: 0x40BA7AC VA: 0x40BA7AC
	private void RefreshCDNMapIcon(string url) { }

	[IDTag(1)]
	// RVA: 0x40BA1BC Offset: 0x40BA1BC VA: 0x40BA1BC
	private void RefreshCDNMapIcon(SceneEditSlotInfo info) { }

	// RVA: 0x40BA6FC Offset: 0x40BA6FC VA: 0x40BA6FC
	private void RedepthMiniMapPanel() { }

	// RVA: 0x40BA94C Offset: 0x40BA94C VA: 0x40BA94C
	private void ReSizeMapSize() { }

	// RVA: 0x40B8CCC Offset: 0x40B8CCC VA: 0x40B8CCC
	private void RefreshKolPanelDepth(int depth) { }

	// RVA: 0x40B9838 Offset: 0x40B9838 VA: 0x40B9838
	private void RefreshKolMap(uint[] idArray) { }

	// RVA: 0x40B9A44 Offset: 0x40B9A44 VA: 0x40B9A44
	private void RefreshSubscribeState(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x40B9CA8 Offset: 0x40B9CA8 VA: 0x40B9CA8
	private void RefreshLockCon() { }

	// RVA: 0x40B9B2C Offset: 0x40B9B2C VA: 0x40B9B2C
	private void RefreshSelect(SceneEditSlotInfo info) { }

	// RVA: 0x40B9BF8 Offset: 0x40B9BF8 VA: 0x40B9BF8
	private void RefreshOfflineTag(SceneEditSlotInfo info) { }

	// RVA: 0x40BAC20 Offset: 0x40BAC20 VA: 0x40BAC20 Slot: 59
	public void SetPosition(Vector2 position) { }

	// RVA: 0x40BACB8 Offset: 0x40BACB8 VA: 0x40BACB8 Slot: 60
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x40BAD34 Offset: 0x40BAD34 VA: 0x40BAD34
	public void SetOfflineMode(EditorConnectionMode offlineMode) { }

	// RVA: 0x40BAD9C Offset: 0x40BAD9C VA: 0x40BAD9C
	public void SetOfflineData(SceneEditSlotInfo info, UINavigationUtil.UINavigationFrom from, string fromInfo) { }

	// RVA: 0x40BB2D8 Offset: 0x40BB2D8 VA: 0x40BB2D8
	public void SetFromInfo(string fromInfo) { }

	// RVA: 0x40BAEF8 Offset: 0x40BAEF8 VA: 0x40BAEF8
	private void RefreshLocalMap(SceneEditSlotInfo info) { }

	// RVA: 0x40BB340 Offset: 0x40BB340 VA: 0x40BB340
	public void RefreshOfflineTip(bool show) { }

	// RVA: 0x40BB3B4 Offset: 0x40BB3B4 VA: 0x40BB3B4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40BB470 Offset: 0x40BB470 VA: 0x40BB470
	private void <RefreshCDNMapIcon>b__33_0() { }

	[CompilerGenerated]
	// RVA: 0x40BB564 Offset: 0x40BB564 VA: 0x40BB564
	private void <RefreshCDNMapIcon>b__34_0() { }

	[CompilerGenerated]
	// RVA: 0x40BB658 Offset: 0x40BB658 VA: 0x40BB658
	private void <RefreshCDNMapIcon>b__34_1() { }

	// RVA: 0x40BB74C Offset: 0x40BB74C VA: 0x40BB74C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40BB754 Offset: 0x40BB754 VA: 0x40BB754
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 23714
{

	// Fields
	public UGCMapLabelConfig mapLabelConfig; // 0x10

	// Methods

	// RVA: 0x40BAC18 Offset: 0x40BAC18 VA: 0x40BAC18
	public void .ctor() { }

	// RVA: 0x40BB75C Offset: 0x40BB75C VA: 0x40BB75C
	internal void <RefreshKolMap>b__0() { }
}
