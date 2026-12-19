// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaDoubleWheelRewardPreviewController : UIPreviewNavigationController // TypeDefIndex: 20888
{

	// Fields
	private UIGachaDoubleWheelRewardPreviewView m_View; // 0x150
	private List<GachaShowItem> m_GrandPrizeList; // 0x158
	private List<GachaShowItem> m_CommonRewardList; // 0x160
	private List<UIGachaDoubleWheelRewardPreviewItemController> m_GrandPrizeItemList; // 0x168
	private List<UIGachaDoubleWheelRewardPreviewItemController> m_CommonRewardItemList; // 0x170
	private UIGachaDoubleWheelRewardPreviewItemController m_LastSelectedCtrl; // 0x178
	private uint m_GachaID; // 0x180
	private uint m_NaviID; // 0x184
	private UIModelGacha m_ModelGacha; // 0x188

	// Methods

	// RVA: 0x32C80B4 Offset: 0x32C80B4 VA: 0x32C80B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x32C8160 Offset: 0x32C8160 VA: 0x32C8160 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32C83B8 Offset: 0x32C83B8 VA: 0x32C83B8 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x32C8490 Offset: 0x32C8490 VA: 0x32C8490 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x32C84F8 Offset: 0x32C84F8 VA: 0x32C84F8 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x32C8558 Offset: 0x32C8558 VA: 0x32C8558 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x32C86E0 Offset: 0x32C86E0 VA: 0x32C86E0
	private void RefreshView() { }

	// RVA: 0x32C8C28 Offset: 0x32C8C28 VA: 0x32C8C28
	private void RefreshGrid(List<GachaShowItem> dataList, List<UIGachaDoubleWheelRewardPreviewItemController> ctrlList, Transform pos) { }

	// RVA: 0x32C89C0 Offset: 0x32C89C0 VA: 0x32C89C0
	private void NavigationToItem() { }

	// RVA: 0x32C9338 Offset: 0x32C9338 VA: 0x32C9338
	public void OnItemSelected(UIGachaDoubleWheelRewardPreviewItemController itemCtrl, BaseItemInfo itemInfo) { }

	[IteratorStateMachine]
	// RVA: 0x32C9264 Offset: 0x32C9264 VA: 0x32C9264
	private IEnumerator CoCenterOnTarget(Transform trans) { }

	// RVA: 0x32C9590 Offset: 0x32C9590 VA: 0x32C9590
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x32C96B8 Offset: 0x32C96B8 VA: 0x32C96B8
	private bool <NavigationToItem>b__17_0(GachaShowItem prize) { }

	[CompilerGenerated]
	// RVA: 0x32C96DC Offset: 0x32C96DC VA: 0x32C96DC
	private bool <NavigationToItem>b__17_1(GachaShowItem reward) { }

	// RVA: 0x32C9700 Offset: 0x32C9700 VA: 0x32C9700
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32C9708 Offset: 0x32C9708 VA: 0x32C9708
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x32C9710 Offset: 0x32C9710 VA: 0x32C9710
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20886
{

	// Fields
	public static readonly UIGachaDoubleWheelRewardPreviewController.<>c <>9; // 0x0
	public static Comparison<GachaShowItem> <>9__15_0; // 0x8

	// Methods

	// RVA: 0x32C9718 Offset: 0x32C9718 VA: 0x32C9718
	private static void .cctor() { }

	// RVA: 0x32C977C Offset: 0x32C977C VA: 0x32C977C
	public void .ctor() { }

	// RVA: 0x32C9784 Offset: 0x32C9784 VA: 0x32C9784
	internal int <RefreshView>b__15_0(GachaShowItem x, GachaShowItem y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCenterOnTarget>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20887
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaDoubleWheelRewardPreviewController <>4__this; // 0x20
	public Transform trans; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32C9564 Offset: 0x32C9564 VA: 0x32C9564
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32C97B0 Offset: 0x32C97B0 VA: 0x32C97B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32C97B4 Offset: 0x32C97B4 VA: 0x32C97B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32C986C Offset: 0x32C986C VA: 0x32C986C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32C9874 Offset: 0x32C9874 VA: 0x32C9874 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32C98B4 Offset: 0x32C98B4 VA: 0x32C98B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
