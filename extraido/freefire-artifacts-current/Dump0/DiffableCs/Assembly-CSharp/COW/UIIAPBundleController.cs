// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIIAPBundleController : UIPreviewPopUpWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 22323
{

	// Fields
	private UIIAPBundleView m_View; // 0x118
	private IAPBundleStoreData m_Data; // 0x120
	private bool m_IsFirstShow; // 0x128
	private bool m_HasPlayedAnimation; // 0x129
	private const int MAX_ITEM = 5;
	private Transform[] m_ItemRoots; // 0x130
	private uint m_ItemID; // 0x138
	private List<UIIAPBundleContentItemController> m_GridItemControllers; // 0x140

	// Methods

	// RVA: 0x3A35CF0 Offset: 0x3A35CF0 VA: 0x3A35CF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A35D9C Offset: 0x3A35D9C VA: 0x3A35D9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A36508 Offset: 0x3A36508 VA: 0x3A36508 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3A3660C Offset: 0x3A3660C VA: 0x3A3660C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A36854 Offset: 0x3A36854 VA: 0x3A36854
	private void OnClickHint() { }

	// RVA: 0x3A36980 Offset: 0x3A36980 VA: 0x3A36980
	public void SetData(IAPBundleStoreData data) { }

	// RVA: 0x3A36A8C Offset: 0x3A36A8C VA: 0x3A36A8C
	private void ShowFirstItem() { }

	// RVA: 0x3A36A34 Offset: 0x3A36A34 VA: 0x3A36A34
	private void ShowInternal() { }

	// RVA: 0x3A367F8 Offset: 0x3A367F8 VA: 0x3A367F8
	private void HideInternal() { }

	// RVA: 0x3A382F0 Offset: 0x3A382F0 VA: 0x3A382F0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3A383C0 Offset: 0x3A383C0 VA: 0x3A383C0
	public void OnPurchaseButtonClick() { }

	// RVA: 0x3A38668 Offset: 0x3A38668 VA: 0x3A38668
	public void OnDiamondPurchaseButtonClick() { }

	// RVA: 0x3A389E8 Offset: 0x3A389E8 VA: 0x3A389E8 Slot: 117
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3A38A74 Offset: 0x3A38A74 VA: 0x3A38A74 Slot: 118
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3A38D10 Offset: 0x3A38D10 VA: 0x3A38D10
	private void UpdateItemControllers(List<BundleShowData> bundleShowDataList) { }

	// RVA: 0x3A39E08 Offset: 0x3A39E08 VA: 0x3A39E08
	private void ToggleUI(bool show) { }

	// RVA: 0x3A362A0 Offset: 0x3A362A0 VA: 0x3A362A0
	private void ShowNameContent() { }

	// RVA: 0x3A39F44 Offset: 0x3A39F44 VA: 0x3A39F44 Slot: 119
	protected virtual EAdIAPBundle GetAdType() { }

	// RVA: 0x3A39FA0 Offset: 0x3A39FA0 VA: 0x3A39FA0
	private void OnSuccessfullyDownloadTitleCDN() { }

	// RVA: 0x3A36B64 Offset: 0x3A36B64 VA: 0x3A36B64
	protected void UpdateData() { }

	// RVA: 0x3A3A250 Offset: 0x3A3A250 VA: 0x3A3A250 Slot: 115
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3A3A350 Offset: 0x3A3A350 VA: 0x3A3A350 Slot: 116
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3A3A134 Offset: 0x3A3A134 VA: 0x3A3A134
	private bool ShowDiamondPurchaseBtn() { }

	// RVA: 0x3A3A1B4 Offset: 0x3A3A1B4 VA: 0x3A3A1B4
	private bool ShowPurchaseBtn() { }

	[IteratorStateMachine]
	// RVA: 0x3A39D60 Offset: 0x3A39D60 VA: 0x3A39D60
	private IEnumerator ShowItemControlers() { }

	// RVA: 0x3A3A3EC Offset: 0x3A3A3EC VA: 0x3A3A3EC Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3A3A44C Offset: 0x3A3A44C VA: 0x3A3A44C Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3A3A4B4 Offset: 0x3A3A4B4 VA: 0x3A3A4B4
	public void ShowPreviewInternal(BundleShowData bBundleData) { }

	// RVA: 0x3A3A048 Offset: 0x3A3A048 VA: 0x3A3A048
	private void PrintDebuggerLogError(string debuggerLogError) { }

	// RVA: 0x3A3857C Offset: 0x3A3857C VA: 0x3A3857C
	private void PrintDebuggerLog(string debuggerLog) { }

	// RVA: 0x3A3A5EC Offset: 0x3A3A5EC VA: 0x3A3A5EC Slot: 120
	public virtual bool IsPurchasable() { }

	// RVA: 0x3A3A698 Offset: 0x3A3A698 VA: 0x3A3A698 Slot: 121
	public virtual bool ReviewMode() { }

	// RVA: 0x3A3A744 Offset: 0x3A3A744 VA: 0x3A3A744 Slot: 122
	public virtual bool IsIAPVisible() { }

	// RVA: 0x3A3A7F0 Offset: 0x3A3A7F0 VA: 0x3A3A7F0 Slot: 123
	public virtual IAPBundleStoreData GetIapBundleStoreData() { }

	// RVA: 0x3A3A89C Offset: 0x3A3A89C VA: 0x3A3A89C Slot: 124
	public virtual int GetIapBundleStoreDataID() { }

	// RVA: 0x3A3A948 Offset: 0x3A3A948 VA: 0x3A3A948 Slot: 125
	public virtual string GetIAPBundleFirstShow() { }

	// RVA: 0x3A3A9C8 Offset: 0x3A3A9C8 VA: 0x3A3A9C8 Slot: 126
	public virtual void Purchase(IAPBundleStoreData data) { }

	// RVA: 0x3A3AA94 Offset: 0x3A3AA94 VA: 0x3A3AA94 Slot: 127
	public virtual void RequestDiamondPurchase(IAPBundleStoreData data) { }

	// RVA: 0x3A3AB60 Offset: 0x3A3AB60 VA: 0x3A3AB60 Slot: 128
	public virtual ulong GetEndTime() { }

	// RVA: 0x3A3AC0C Offset: 0x3A3AC0C VA: 0x3A3AC0C Slot: 129
	public virtual void SetIsFirstTime(bool isFirstTime) { }

	// RVA: 0x3A3ACD0 Offset: 0x3A3ACD0 VA: 0x3A3ACD0 Slot: 130
	public virtual EventLogger.ClickType GetClickLogType() { }

	// RVA: 0x3A3AD30 Offset: 0x3A3AD30 VA: 0x3A3AD30 Slot: 131
	public virtual string GetControllerName() { }

	// RVA: 0x3A3ADB0 Offset: 0x3A3ADB0 VA: 0x3A3ADB0 Slot: 132
	public virtual void RegisterModel() { }

	// RVA: 0x3A3AE6C Offset: 0x3A3AE6C VA: 0x3A3AE6C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3A3AEF8 Offset: 0x3A3AEF8 VA: 0x3A3AEF8
	private void <OnDiamondPurchaseButtonClick>b__18_0() { }

	[CompilerGenerated]
	// RVA: 0x3A3AF34 Offset: 0x3A3AF34 VA: 0x3A3AF34
	private bool <ShowNameContent>b__24_0(AdvertDesc x) { }

	[CompilerGenerated]
	// RVA: 0x3A3AF84 Offset: 0x3A3AF84 VA: 0x3A3AF84
	private void <UpdateData>b__27_0() { }

	// RVA: 0x3A3B048 Offset: 0x3A3B048 VA: 0x3A3B048
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A3B050 Offset: 0x3A3B050 VA: 0x3A3B050
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3A3B058 Offset: 0x3A3B058 VA: 0x3A3B058
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3A3B060 Offset: 0x3A3B060 VA: 0x3A3B060
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowItemControlers>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22322
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIIAPBundleController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3A3A3C0 Offset: 0x3A3A3C0 VA: 0x3A3A3C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3A3B068 Offset: 0x3A3B068 VA: 0x3A3B068 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3A3B06C Offset: 0x3A3B06C VA: 0x3A3B06C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3A3B2FC Offset: 0x3A3B2FC VA: 0x3A3B2FC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3A3B304 Offset: 0x3A3B304 VA: 0x3A3B304 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3A3B344 Offset: 0x3A3B344 VA: 0x3A3B344 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
