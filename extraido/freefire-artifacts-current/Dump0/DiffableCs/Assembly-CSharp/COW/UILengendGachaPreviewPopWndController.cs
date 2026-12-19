// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILengendGachaPreviewPopWndController : UIPopupWindowController // TypeDefIndex: 20862
{

	// Fields
	private UILengendGachaPreviewPopWndView m_View; // 0xF0
	private UIModelGacha m_Model; // 0xF8
	private List<GachaShowItem> m_ItemList; // 0x100
	private List<UIGachaShowRewardItemController> m_ItemCtrlList; // 0x108
	private uint m_GachaID; // 0x110
	private const int MAXTOKENCOUNT = 5;

	// Methods

	// RVA: 0x32B6390 Offset: 0x32B6390 VA: 0x32B6390
	public static ResourceID GetResourceID() { }

	// RVA: 0x32B643C Offset: 0x32B643C VA: 0x32B643C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32B66C4 Offset: 0x32B66C4 VA: 0x32B66C4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x32B6728 Offset: 0x32B6728 VA: 0x32B6728 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x32B678C Offset: 0x32B678C VA: 0x32B678C
	public void SetGachaID(uint gachaID) { }

	// RVA: 0x32B67F0 Offset: 0x32B67F0 VA: 0x32B67F0
	private void ShowView() { }

	// RVA: 0x32B6C3C Offset: 0x32B6C3C VA: 0x32B6C3C
	public void CenterOnTarget(uint itemId) { }

	[IteratorStateMachine]
	// RVA: 0x32B6D7C Offset: 0x32B6D7C VA: 0x32B6D7C
	private IEnumerator CoCenterOnTarget(Transform trans) { }

	// RVA: 0x32B6E74 Offset: 0x32B6E74 VA: 0x32B6E74
	private void OnBtnProbabilityClick() { }

	// RVA: 0x32B6F2C Offset: 0x32B6F2C VA: 0x32B6F2C
	private void ShowRareProbabilityTips(object[] param) { }

	// RVA: 0x32B7448 Offset: 0x32B7448 VA: 0x32B7448
	public void .ctor() { }

	// RVA: 0x32B7528 Offset: 0x32B7528 VA: 0x32B7528
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32B7530 Offset: 0x32B7530 VA: 0x32B7530
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x32B7538 Offset: 0x32B7538 VA: 0x32B7538
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCenterOnTarget>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20861
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILengendGachaPreviewPopWndController <>4__this; // 0x20
	public Transform trans; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32B6E48 Offset: 0x32B6E48 VA: 0x32B6E48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32B7540 Offset: 0x32B7540 VA: 0x32B7540 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32B7544 Offset: 0x32B7544 VA: 0x32B7544 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32B75FC Offset: 0x32B75FC VA: 0x32B75FC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32B7604 Offset: 0x32B7604 VA: 0x32B7604 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32B7644 Offset: 0x32B7644 VA: 0x32B7644 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
