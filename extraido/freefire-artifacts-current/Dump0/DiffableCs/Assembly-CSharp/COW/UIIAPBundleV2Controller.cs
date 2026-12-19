// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIIAPBundleV2Controller : UIPreviewPopUpWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 17086
{

	// Fields
	private UIIAPBundleV2View m_View; // 0x118
	private UIModelIAPBundle m_ModeIAPBundle; // 0x120
	private IAPBundleStoreData m_Data; // 0x128
	private List<UIIAPBundleContentItemController> m_GridItemControllers; // 0x130
	private Transform[] m_ItemRoots; // 0x138
	private GameObject[] m_HightLights; // 0x140
	private bool m_IsFirstShow; // 0x148
	private const int MAX_ITEM = 5;
	private int m_PreviewItemIndex; // 0x14C
	private bool m_IsIAPBundlePreview; // 0x150
	private bool m_HasLeftTab; // 0x151
	private List<UIIAPBundleV2TabItemController> m_TabItemControllers; // 0x158
	private List<uint> m_StoreIdList; // 0x160
	private uint m_CurrentStoreId; // 0x168
	private bool m_IsShowedBooyahPass; // 0x16C
	private bool m_IsCheckedBooyahPassAnim; // 0x16D
	private bool m_IsShowingBooyahPassPreview; // 0x16E
	private int m_LastSelectBPItemIndex; // 0x170
	private float m_FlyTime; // 0x174
	private uint m_AnimDelayCall; // 0x178

	// Methods

	// RVA: 0x208F81C Offset: 0x208F81C VA: 0x208F81C
	public static ResourceID GetResourceID() { }

	// RVA: 0x208F8C8 Offset: 0x208F8C8 VA: 0x208F8C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2090074 Offset: 0x2090074 VA: 0x2090074 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x20901E0 Offset: 0x20901E0 VA: 0x20901E0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x209037C Offset: 0x209037C VA: 0x209037C Slot: 95
	public override bool IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x20903DC Offset: 0x20903DC VA: 0x20903DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2090440 Offset: 0x2090440 VA: 0x2090440 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2090618 Offset: 0x2090618 VA: 0x2090618 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2090678 Offset: 0x2090678 VA: 0x2090678 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x20906E0 Offset: 0x20906E0 VA: 0x20906E0 Slot: 117
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x209076C Offset: 0x209076C VA: 0x209076C Slot: 118
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2090A18 Offset: 0x2090A18 VA: 0x2090A18
	public void SetData(IAPBundleStoreData data, bool showVFX = false) { }

	// RVA: 0x209050C Offset: 0x209050C VA: 0x209050C
	private void UpdateData(uint storeId) { }

	[IDTag(0)]
	// RVA: 0x2093FB0 Offset: 0x2093FB0 VA: 0x2093FB0
	private void UpdateItemControllers(List<BundleShowData> bundleShowDataList) { }

	[IDTag(1)]
	// RVA: 0x2094F1C Offset: 0x2094F1C VA: 0x2094F1C
	private void UpdateItemControllers(BaseItemInfo itemInfo) { }

	[IDTag(1)]
	// RVA: 0x2094DE8 Offset: 0x2094DE8 VA: 0x2094DE8
	private void RefreshBooyahPassList(List<BundleShowData> bundleShowDataList) { }

	[IDTag(0)]
	// RVA: 0x2095284 Offset: 0x2095284 VA: 0x2095284
	private void RefreshBooyahPassList(BaseItemInfo itemInfo) { }

	// RVA: 0x2094B30 Offset: 0x2094B30 VA: 0x2094B30
	private void ResetItemController() { }

	// RVA: 0x20920FC Offset: 0x20920FC VA: 0x20920FC
	private void RefreshToggleUI(bool show) { }

	// RVA: 0x20921F4 Offset: 0x20921F4 VA: 0x20921F4
	private void ProcessBundleShowData() { }

	// RVA: 0x2091C18 Offset: 0x2091C18 VA: 0x2091C18
	private bool CheckCanShowToggleUI(uint storeId) { }

	// RVA: 0x2092CC8 Offset: 0x2092CC8 VA: 0x2092CC8
	private void RefreshPurchaseView() { }

	// RVA: 0x2095A40 Offset: 0x2095A40 VA: 0x2095A40
	private bool ShowDiamondPurchaseBtn() { }

	// RVA: 0x2095AC0 Offset: 0x2095AC0 VA: 0x2095AC0
	private bool ShowPurchaseBtn() { }

	[IteratorStateMachine]
	// RVA: 0x2094D40 Offset: 0x2094D40 VA: 0x2094D40
	private IEnumerator ShowItemControlers() { }

	// RVA: 0x2090FA4 Offset: 0x2090FA4 VA: 0x2090FA4
	private void ShowPreviewItem() { }

	// RVA: 0x2095BFC Offset: 0x2095BFC VA: 0x2095BFC
	public void ShowPreviewInternal(object data, int itemIndex) { }

	// RVA: 0x2095F0C Offset: 0x2095F0C VA: 0x2095F0C
	public void RefreshPreviewLabel(EInventory.AwardType awardType, uint awardNum) { }

	// RVA: 0x2096034 Offset: 0x2096034 VA: 0x2096034
	public void RefreshHighLight(int itemIndex) { }

	// RVA: 0x2095B88 Offset: 0x2095B88 VA: 0x2095B88
	private bool IsPreviewCoveredByPopup() { }

	// RVA: 0x2095954 Offset: 0x2095954 VA: 0x2095954
	private void PrintDebuggerLogError(string debuggerLogError) { }

	// RVA: 0x2090EB8 Offset: 0x2090EB8 VA: 0x2090EB8
	private void PrintDebuggerLog(string debuggerLog) { }

	// RVA: 0x2096130 Offset: 0x2096130 VA: 0x2096130
	private void OnPurchaseButtonClick() { }

	// RVA: 0x20962F4 Offset: 0x20962F4 VA: 0x20962F4
	private void OnDiamondPurchaseButtonClick() { }

	// RVA: 0x209667C Offset: 0x209667C VA: 0x209667C
	private void OnPendingHelpBtnClick() { }

	// RVA: 0x2091410 Offset: 0x2091410 VA: 0x2091410
	private void RefreshLeftTab() { }

	// RVA: 0x2096B88 Offset: 0x2096B88 VA: 0x2096B88
	public void OnTabBtnClick(uint storeId) { }

	// RVA: 0x2091190 Offset: 0x2091190 VA: 0x2091190
	private void ExecuteFlyEffect() { }

	[IDTag(1)]
	// RVA: 0x2096F20 Offset: 0x2096F20 VA: 0x2096F20 Slot: 119
	public virtual bool IsPurchasable() { }

	[IDTag(0)]
	// RVA: 0x2096FD4 Offset: 0x2096FD4 VA: 0x2096FD4 Slot: 120
	public virtual bool IsPurchasable(uint storeId) { }

	// RVA: 0x2097098 Offset: 0x2097098 VA: 0x2097098 Slot: 121
	public virtual bool ReviewMode() { }

	[IDTag(1)]
	// RVA: 0x2097144 Offset: 0x2097144 VA: 0x2097144 Slot: 122
	public virtual bool IsIAPVisible() { }

	[IDTag(0)]
	// RVA: 0x20971F8 Offset: 0x20971F8 VA: 0x20971F8 Slot: 123
	public virtual bool IsIAPVisible(uint storeId) { }

	[IDTag(1)]
	// RVA: 0x20972BC Offset: 0x20972BC VA: 0x20972BC Slot: 124
	public virtual IAPBundleStoreData GetIapBundleStoreData() { }

	[IDTag(0)]
	// RVA: 0x2097370 Offset: 0x2097370 VA: 0x2097370 Slot: 125
	public virtual IAPBundleStoreData GetIapBundleStoreData(uint storeId) { }

	// RVA: 0x2097434 Offset: 0x2097434 VA: 0x2097434 Slot: 126
	public virtual int GetIapBundleStoreDataID() { }

	// RVA: 0x20974E8 Offset: 0x20974E8 VA: 0x20974E8 Slot: 127
	public virtual string GetIAPBundleFirstShow() { }

	// RVA: 0x2097568 Offset: 0x2097568 VA: 0x2097568 Slot: 128
	public virtual void Purchase(IAPBundleStoreData data) { }

	// RVA: 0x2097634 Offset: 0x2097634 VA: 0x2097634 Slot: 129
	public virtual void RequestDiamondPurchase(IAPBundleStoreData data) { }

	// RVA: 0x2097700 Offset: 0x2097700 VA: 0x2097700 Slot: 130
	public virtual ulong GetEndTime() { }

	// RVA: 0x20977AC Offset: 0x20977AC VA: 0x20977AC Slot: 131
	public virtual void SetIsFirstTime(bool isFirstTime) { }

	// RVA: 0x2097870 Offset: 0x2097870 VA: 0x2097870 Slot: 132
	public virtual EventLogger.ClickType GetClickLogType() { }

	// RVA: 0x20978D0 Offset: 0x20978D0 VA: 0x20978D0 Slot: 133
	public virtual string GetControllerName() { }

	// RVA: 0x2097950 Offset: 0x2097950 VA: 0x2097950 Slot: 134
	public virtual void RegisterModel() { }

	// RVA: 0x2097A0C Offset: 0x2097A0C VA: 0x2097A0C
	private void OnBooyahPassPreviewSmallItemClick(int value) { }

	// RVA: 0x2097A7C Offset: 0x2097A7C VA: 0x2097A7C Slot: 116
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2097AEC Offset: 0x2097AEC VA: 0x2097AEC Slot: 115
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2097BE8 Offset: 0x2097BE8 VA: 0x2097BE8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2097D28 Offset: 0x2097D28 VA: 0x2097D28
	private void <RefreshPurchaseView>b__39_0() { }

	[CompilerGenerated]
	// RVA: 0x2097DEC Offset: 0x2097DEC VA: 0x2097DEC
	private void <OnDiamondPurchaseButtonClick>b__51_0() { }

	[CompilerGenerated]
	// RVA: 0x2097E28 Offset: 0x2097E28 VA: 0x2097E28
	private void <ExecuteFlyEffect>b__57_0() { }

	// RVA: 0x2097E74 Offset: 0x2097E74 VA: 0x2097E74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2097E7C Offset: 0x2097E7C VA: 0x2097E7C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2097E84 Offset: 0x2097E84 VA: 0x2097E84
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2097E8C Offset: 0x2097E8C VA: 0x2097E8C
	public bool <>iFixBaseProxy_IsAutoCalculatePreviewPanelSize() { }

	// RVA: 0x2097E94 Offset: 0x2097E94 VA: 0x2097E94
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2097E9C Offset: 0x2097E9C VA: 0x2097E9C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17082
{

	// Fields
	public static readonly UIIAPBundleV2Controller.<>c <>9; // 0x0
	public static Func<BundleShowData, uint> <>9__37_1; // 0x8
	public static Func<int, string> <>9__53_0; // 0x10

	// Methods

	// RVA: 0x2097EA4 Offset: 0x2097EA4 VA: 0x2097EA4
	private static void .cctor() { }

	// RVA: 0x2097F08 Offset: 0x2097F08 VA: 0x2097F08
	public void .ctor() { }

	// RVA: 0x2097F10 Offset: 0x2097F10 VA: 0x2097F10
	internal uint <ProcessBundleShowData>b__37_1(BundleShowData p) { }

	// RVA: 0x2097F28 Offset: 0x2097F28 VA: 0x2097F28
	internal string <RefreshLeftTab>b__53_0(int p) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 17083
{

	// Fields
	public BaseItemInfo info; // 0x10

	// Methods

	// RVA: 0x209594C Offset: 0x209594C VA: 0x209594C
	public void .ctor() { }

	// RVA: 0x2097F50 Offset: 0x2097F50 VA: 0x2097F50
	internal bool <ProcessBundleShowData>b__0(BundleShowData id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 17084
{

	// Fields
	public uint storeId; // 0x10

	// Methods

	// RVA: 0x2096E08 Offset: 0x2096E08 VA: 0x2096E08
	public void .ctor() { }

	// RVA: 0x2097F80 Offset: 0x2097F80 VA: 0x2097F80
	internal bool <OnTabBtnClick>b__0(uint id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowItemControlers>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17085
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIIAPBundleV2Controller <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2095B5C Offset: 0x2095B5C VA: 0x2095B5C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2097F90 Offset: 0x2097F90 VA: 0x2097F90 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2097F94 Offset: 0x2097F94 VA: 0x2097F94 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2098224 Offset: 0x2098224 VA: 0x2098224 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x209822C Offset: 0x209822C VA: 0x209822C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x209826C Offset: 0x209826C VA: 0x209826C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
