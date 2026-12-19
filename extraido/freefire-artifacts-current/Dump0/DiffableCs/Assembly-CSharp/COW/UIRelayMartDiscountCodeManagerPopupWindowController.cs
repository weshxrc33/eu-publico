// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRelayMartDiscountCodeManagerPopupWindowController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 18406
{

	// Fields
	private UIRelayMartDiscountCodeManagerPopupWindowView m_View; // 0xF0
	private UIModelRelayMart m_ModelRelayMart; // 0xF8
	private List<RelayMartDiscountCodeInfo> m_DiscountCodeList; // 0x100
	private List<RelayMartDiscountCodeInfo> m_SortedDiscountCodeList; // 0x108
	private Coroutine m_DiamondSumRollCoroutine; // 0x110
	private uint m_CurrentDisplayedDiamondSum; // 0x118
	private uint m_PublicTipDelayCallID; // 0x11C
	private int m_CurrentBubbleIndex; // 0x120
	private int m_LastDismissedBubbleIndex; // 0x124
	private int m_TipTargetIndex; // 0x128
	private ulong m_SelfId; // 0x130
	private const float FINAL_LERP_TIME = 0.3;

	// Methods

	// RVA: 0x2757EF0 Offset: 0x2757EF0 VA: 0x2757EF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2757FA4 Offset: 0x2757FA4 VA: 0x2757FA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27583E0 Offset: 0x27583E0 VA: 0x27583E0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x275902C Offset: 0x275902C VA: 0x275902C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2759458 Offset: 0x2759458 VA: 0x2759458 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x27594E4 Offset: 0x27594E4 VA: 0x27594E4 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] data) { }

	// RVA: 0x27584C8 Offset: 0x27584C8 VA: 0x27584C8
	private void SetUIData() { }

	// RVA: 0x2759C30 Offset: 0x2759C30 VA: 0x2759C30
	private void OnRewardWndClose() { }

	// RVA: 0x27599A4 Offset: 0x27599A4 VA: 0x27599A4
	private void RefreshRelayMartRebateInfo() { }

	// RVA: 0x275A260 Offset: 0x275A260 VA: 0x275A260
	private int GetDiscountCodeSortPriority(RelayMartDiscountCodeInfo codeInfo) { }

	// RVA: 0x275A308 Offset: 0x275A308 VA: 0x275A308
	private void OnCloseBtnClick() { }

	// RVA: 0x275A66C Offset: 0x275A66C VA: 0x275A66C
	private void OnClaimAllBtnClick() { }

	// RVA: 0x275A8D8 Offset: 0x275A8D8 VA: 0x275A8D8
	private void OnRuleIconClick() { }

	// RVA: 0x2759CA4 Offset: 0x2759CA4 VA: 0x2759CA4
	private void RollToTargetDiamondSum(uint targetDiamondSum) { }

	[IteratorStateMachine]
	// RVA: 0x275AA04 Offset: 0x275AA04 VA: 0x275AA04
	private IEnumerator RollToTargetDiamondSumCoroutine(uint targetDiamondSum) { }

	// RVA: 0x275AAF8 Offset: 0x275AAF8 VA: 0x275AAF8 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x275ABD8 Offset: 0x275ABD8 VA: 0x275ABD8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2758B74 Offset: 0x2758B74 VA: 0x2758B74
	private void RegisterScrollEvents() { }

	// RVA: 0x27590C4 Offset: 0x27590C4 VA: 0x27590C4
	private void UnregisterScrollEvents() { }

	// RVA: 0x275AC48 Offset: 0x275AC48 VA: 0x275AC48
	private void OnScrollChanged() { }

	// RVA: 0x2758E4C Offset: 0x2758E4C VA: 0x2758E4C
	private void CheckAndShowPublicTip() { }

	// RVA: 0x275ACA8 Offset: 0x275ACA8 VA: 0x275ACA8
	private int FindFirstUnpublishedIndex() { }

	// RVA: 0x275AED0 Offset: 0x275AED0 VA: 0x275AED0
	private void ShowPublicTip(int index) { }

	// RVA: 0x275ADB4 Offset: 0x275ADB4 VA: 0x275ADB4
	private void HidePublicTip() { }

	// RVA: 0x275939C Offset: 0x275939C VA: 0x275939C
	private void ClearPublicTipDelayCall() { }

	// RVA: 0x275B30C Offset: 0x275B30C VA: 0x275B30C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x275B3CC Offset: 0x275B3CC VA: 0x275B3CC
	private void <OnUIInit>b__13_0(string data) { }

	[CompilerGenerated]
	// RVA: 0x275B3D4 Offset: 0x275B3D4 VA: 0x275B3D4
	private int <SetUIData>b__18_0(RelayMartDiscountCodeInfo x) { }

	[CompilerGenerated]
	// RVA: 0x275B47C Offset: 0x275B47C VA: 0x275B47C
	private void <ShowPublicTip>b__34_0() { }

	// RVA: 0x275B488 Offset: 0x275B488 VA: 0x275B488
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x275B490 Offset: 0x275B490 VA: 0x275B490
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x275B498 Offset: 0x275B498 VA: 0x275B498
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18404
{

	// Fields
	public static readonly UIRelayMartDiscountCodeManagerPopupWindowController.<>c <>9; // 0x0
	public static Func<RelayMartDiscountCodeInfo, uint> <>9__18_1; // 0x8

	// Methods

	// RVA: 0x275B4A0 Offset: 0x275B4A0 VA: 0x275B4A0
	private static void .cctor() { }

	// RVA: 0x275B504 Offset: 0x275B504 VA: 0x275B504
	public void .ctor() { }

	// RVA: 0x275B50C Offset: 0x275B50C VA: 0x275B50C
	internal uint <SetUIData>b__18_1(RelayMartDiscountCodeInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RollToTargetDiamondSumCoroutine>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18405
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRelayMartDiscountCodeManagerPopupWindowController <>4__this; // 0x20
	public uint targetDiamondSum; // 0x28
	private uint <startValue>5__2; // 0x2C
	private float <elapsedTime>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x275AACC Offset: 0x275AACC VA: 0x275AACC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x275B524 Offset: 0x275B524 VA: 0x275B524 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x275B528 Offset: 0x275B528 VA: 0x275B528 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x275B75C Offset: 0x275B75C VA: 0x275B75C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x275B764 Offset: 0x275B764 VA: 0x275B764 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x275B7A4 Offset: 0x275B7A4 VA: 0x275B7A4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
