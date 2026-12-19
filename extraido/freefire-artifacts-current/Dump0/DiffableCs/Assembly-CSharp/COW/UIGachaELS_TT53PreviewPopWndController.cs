// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaELS_TT53PreviewPopWndController : UIPopupWindowController // TypeDefIndex: 20620
{

	// Fields
	private UIGachaELS_TT53PreviewPopWndView m_View; // 0xF0
	private UIModelGacha m_Model; // 0xF8
	private List<GachaShowItem> m_ItemList; // 0x100
	private List<UIGachaShowRewardItemController> m_ItemCtrlList; // 0x108
	private uint m_GachaID; // 0x110
	private const int MAXTOKENCOUNT = 5;

	// Methods

	// RVA: 0x318FE78 Offset: 0x318FE78 VA: 0x318FE78
	public static ResourceID GetResourceID() { }

	// RVA: 0x318FF2C Offset: 0x318FF2C VA: 0x318FF2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x319027C Offset: 0x319027C VA: 0x319027C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31902E0 Offset: 0x31902E0 VA: 0x31902E0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x319042C Offset: 0x319042C VA: 0x319042C
	public void SetGachaID(uint gachaID) { }

	// RVA: 0x3190890 Offset: 0x3190890 VA: 0x3190890
	private void SetCDN() { }

	// RVA: 0x3190500 Offset: 0x3190500 VA: 0x3190500
	private void ShowView() { }

	// RVA: 0x3190904 Offset: 0x3190904 VA: 0x3190904
	public void CenterOnTarget(uint itemId) { }

	[IteratorStateMachine]
	// RVA: 0x3190A4C Offset: 0x3190A4C VA: 0x3190A4C
	private IEnumerator CoCenterOnTarget(Transform trans) { }

	// RVA: 0x3190B4C Offset: 0x3190B4C VA: 0x3190B4C
	private void ShowRareProbabilityTips(UiGachaProbabilityGettedContext ctx) { }

	// RVA: 0x319109C Offset: 0x319109C VA: 0x319109C
	public void .ctor() { }

	// RVA: 0x319117C Offset: 0x319117C VA: 0x319117C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3191184 Offset: 0x3191184 VA: 0x3191184
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x319118C Offset: 0x319118C VA: 0x319118C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCenterOnTarget>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20619
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53PreviewPopWndController <>4__this; // 0x20
	public Transform trans; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3190B20 Offset: 0x3190B20 VA: 0x3190B20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3191194 Offset: 0x3191194 VA: 0x3191194 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3191198 Offset: 0x3191198 VA: 0x3191198 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3191250 Offset: 0x3191250 VA: 0x3191250 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3191258 Offset: 0x3191258 VA: 0x3191258 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3191298 Offset: 0x3191298 VA: 0x3191298 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
