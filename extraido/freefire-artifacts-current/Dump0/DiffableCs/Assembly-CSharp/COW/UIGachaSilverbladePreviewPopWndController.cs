// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaSilverbladePreviewPopWndController : UIPopupWindowController // TypeDefIndex: 20759
{

	// Fields
	private UIGachaSilverbladePreviewPopWndView m_View; // 0xF0
	private UIModelGacha m_Model; // 0xF8
	private List<GachaShowItem> m_ItemList; // 0x100
	private List<UIGachaShowRewardItemController> m_ItemCtrlList; // 0x108
	private uint m_GachaID; // 0x110
	private const int MAXTOKENCOUNT = 5;

	// Methods

	// RVA: 0x32642E8 Offset: 0x32642E8 VA: 0x32642E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x326439C Offset: 0x326439C VA: 0x326439C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32646EC Offset: 0x32646EC VA: 0x32646EC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3264750 Offset: 0x3264750 VA: 0x3264750 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x326489C Offset: 0x326489C VA: 0x326489C
	public void SetGachaID(uint gachaID) { }

	// RVA: 0x3264CA0 Offset: 0x3264CA0 VA: 0x3264CA0
	private void SetCDN() { }

	// RVA: 0x3264910 Offset: 0x3264910 VA: 0x3264910
	private void ShowView() { }

	// RVA: 0x3264E34 Offset: 0x3264E34 VA: 0x3264E34
	public void CenterOnTarget(uint itemId) { }

	[IteratorStateMachine]
	// RVA: 0x3264F7C Offset: 0x3264F7C VA: 0x3264F7C
	private IEnumerator CoCenterOnTarget(Transform trans) { }

	// RVA: 0x326507C Offset: 0x326507C VA: 0x326507C
	private void ShowRareProbabilityTips(UiGachaProbabilityGettedContext ctx) { }

	// RVA: 0x326558C Offset: 0x326558C VA: 0x326558C
	public void .ctor() { }

	// RVA: 0x326566C Offset: 0x326566C VA: 0x326566C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3265674 Offset: 0x3265674 VA: 0x3265674
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x326567C Offset: 0x326567C VA: 0x326567C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCenterOnTarget>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20758
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladePreviewPopWndController <>4__this; // 0x20
	public Transform trans; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3265050 Offset: 0x3265050 VA: 0x3265050
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3265684 Offset: 0x3265684 VA: 0x3265684 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3265688 Offset: 0x3265688 VA: 0x3265688 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3265740 Offset: 0x3265740 VA: 0x3265740 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3265748 Offset: 0x3265748 VA: 0x3265748 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3265788 Offset: 0x3265788 VA: 0x3265788 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
