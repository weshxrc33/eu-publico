// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaNB2PreviewPopWndController : UIPopupWindowController // TypeDefIndex: 14681
{

	// Fields
	private UIGachaNB2PreviewPopWndView m_View; // 0xF0
	private UIModelGacha m_Model; // 0xF8
	private List<GachaShowItem> m_ItemList; // 0x100
	private List<UIGachaShowRewardItemController> m_ItemCtrlList; // 0x108
	private uint m_GachaID; // 0x110
	private const int MAXTOKENCOUNT = 5;

	// Methods

	// RVA: 0x16A96E8 Offset: 0x16A96E8 VA: 0x16A96E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x16A9794 Offset: 0x16A9794 VA: 0x16A9794 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16A9ADC Offset: 0x16A9ADC VA: 0x16A9ADC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x16A9B38 Offset: 0x16A9B38 VA: 0x16A9B38 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x16A9C7C Offset: 0x16A9C7C VA: 0x16A9C7C
	public void SetGachaID(uint gachaID) { }

	// RVA: 0x16AA070 Offset: 0x16AA070 VA: 0x16AA070
	private void SetCDN() { }

	// RVA: 0x16A9CE8 Offset: 0x16A9CE8 VA: 0x16A9CE8
	private void ShowView() { }

	// RVA: 0x16AA1FC Offset: 0x16AA1FC VA: 0x16AA1FC
	public void CenterOnTarget(uint itemId) { }

	[IteratorStateMachine]
	// RVA: 0x16AA33C Offset: 0x16AA33C VA: 0x16AA33C
	private IEnumerator CoCenterOnTarget(Transform trans) { }

	// RVA: 0x16AA434 Offset: 0x16AA434 VA: 0x16AA434
	private void OnBtnProbabilityClick() { }

	// RVA: 0x16AA4EC Offset: 0x16AA4EC VA: 0x16AA4EC
	private void ShowRareProbabilityTips(UiGachaProbabilityGettedContext ctx) { }

	// RVA: 0x16AAA34 Offset: 0x16AAA34 VA: 0x16AAA34
	public void .ctor() { }

	// RVA: 0x16AAB14 Offset: 0x16AAB14 VA: 0x16AAB14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x16AAB1C Offset: 0x16AAB1C VA: 0x16AAB1C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x16AAB24 Offset: 0x16AAB24 VA: 0x16AAB24
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCenterOnTarget>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14680
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaNB2PreviewPopWndController <>4__this; // 0x20
	public Transform trans; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16AA408 Offset: 0x16AA408 VA: 0x16AA408
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16AAB2C Offset: 0x16AAB2C VA: 0x16AAB2C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16AAB30 Offset: 0x16AAB30 VA: 0x16AAB30 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16AABE8 Offset: 0x16AABE8 VA: 0x16AABE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16AABF0 Offset: 0x16AABF0 VA: 0x16AABF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16AAC30 Offset: 0x16AAC30 VA: 0x16AAC30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
