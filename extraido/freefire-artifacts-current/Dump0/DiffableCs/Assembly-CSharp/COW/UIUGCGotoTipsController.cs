// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCGotoTipsController : UIPopupWindowController // TypeDefIndex: 23705
{

	// Fields
	private const float m_HeightSpace = 40;
	private const uint m_DefaultGoPos = 0;
	private const string m_DefaultSubGoPos = "V2";
	private const UINavigationUtil.UINavigationFrom m_DefaultNavigationFrom = 219;
	private static UIUGCGotoTipsController m_CurrentTips; // 0x0
	private UIUGCGotoTipsView m_View; // 0xF0
	private UIRoot m_UIRoot; // 0xF8
	private uint m_GoPos; // 0x100
	private string m_SubGoPos; // 0x108
	private string m_GoPosName; // 0x110
	private string m_GoPosIconName; // 0x118
	private UINavigationUtil.UINavigationFrom m_NavigationFrom; // 0x120
	private Action m_GotoCallback; // 0x128
	private bool m_CloseOnGoto; // 0x130

	// Methods

	// RVA: 0x40A0664 Offset: 0x40A0664 VA: 0x40A0664
	public static ResourceID GetResourceID() { }

	[IDTag(1)]
	// RVA: 0x40A0718 Offset: 0x40A0718 VA: 0x40A0718
	public static UIUGCGotoTipsController ShowTips(Vector3 anchorPos, string tips, uint goPos, string subGoPos, UINavigationUtil.UINavigationFrom navigationFrom, string goPosName, string iconName) { }

	[IDTag(0)]
	// RVA: 0x40A0C44 Offset: 0x40A0C44 VA: 0x40A0C44
	public static UIUGCGotoTipsController ShowTips(Vector3 anchorPos, string tips, Action callback, bool closeOnGoto = true, string goPosName, string iconName) { }

	// RVA: 0x40A0890 Offset: 0x40A0890 VA: 0x40A0890
	private static UIUGCGotoTipsController OpenTipsController() { }

	// RVA: 0x40A0F44 Offset: 0x40A0F44 VA: 0x40A0F44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40A1290 Offset: 0x40A1290 VA: 0x40A1290 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x40A13AC Offset: 0x40A13AC VA: 0x40A13AC Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x40A1418 Offset: 0x40A1418 VA: 0x40A1418
	public void SetTips(string tips) { }

	// RVA: 0x40A1520 Offset: 0x40A1520 VA: 0x40A1520
	public void SetGotoData(uint goPos, string subGoPos, Action callback, bool closeOnGoto = true, UINavigationUtil.UINavigationFrom navigationFrom = 219, string goPosName, string iconName) { }

	[IDTag(2)]
	// RVA: 0x40A1948 Offset: 0x40A1948 VA: 0x40A1948
	public void SetData(string tips, uint goPos, string subGoPos = "V2", UINavigationUtil.UINavigationFrom navigationFrom = 219, string goPosName, string iconName) { }

	[IDTag(0)]
	// RVA: 0x40A1A20 Offset: 0x40A1A20 VA: 0x40A1A20
	public void SetData(string tips, uint goPos, string subGoPos, UINavigationUtil.UINavigationFrom navigationFrom, string goPosName, string iconName, Action callback, bool closeOnGoto = true) { }

	[IDTag(3)]
	// RVA: 0x40A0B00 Offset: 0x40A0B00 VA: 0x40A0B00
	public void SetData(Vector3 anchorPos, string tips, uint goPos, string subGoPos = "V2", UINavigationUtil.UINavigationFrom navigationFrom = 219, string goPosName, string iconName) { }

	[IDTag(1)]
	// RVA: 0x40A0DDC Offset: 0x40A0DDC VA: 0x40A0DDC
	public void SetData(Vector3 anchorPos, string tips, uint goPos, string subGoPos, UINavigationUtil.UINavigationFrom navigationFrom, string goPosName, string iconName, Action callback, bool closeOnGoto = true) { }

	[IDTag(4)]
	// RVA: 0x40A1D18 Offset: 0x40A1D18 VA: 0x40A1D18
	public void SetData(Vector3 anchorPos, string tips) { }

	// RVA: 0x40A1DF4 Offset: 0x40A1DF4 VA: 0x40A1DF4
	private void ClearGotoData() { }

	// RVA: 0x40A1B28 Offset: 0x40A1B28 VA: 0x40A1B28
	private void PrepareForShow() { }

	// RVA: 0x40A16D0 Offset: 0x40A16D0 VA: 0x40A16D0
	private void RefreshGotoState() { }

	// RVA: 0x40A1EA8 Offset: 0x40A1EA8 VA: 0x40A1EA8
	private void OnGotoClick() { }

	[IteratorStateMachine]
	// RVA: 0x40A1C30 Offset: 0x40A1C30 VA: 0x40A1C30
	private IEnumerator SetPosition(Vector3 anchorPos) { }

	// RVA: 0x40A1FE0 Offset: 0x40A1FE0 VA: 0x40A1FE0
	public void .ctor() { }

	// RVA: 0x40A2098 Offset: 0x40A2098 VA: 0x40A2098
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40A20A0 Offset: 0x40A20A0 VA: 0x40A20A0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x40A20A8 Offset: 0x40A20A8 VA: 0x40A20A8
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23704
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCGotoTipsController <>4__this; // 0x20
	public Vector3 anchorPos; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x40A1FB4 Offset: 0x40A1FB4 VA: 0x40A1FB4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x40A20B0 Offset: 0x40A20B0 VA: 0x40A20B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x40A20B4 Offset: 0x40A20B4 VA: 0x40A20B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40A2314 Offset: 0x40A2314 VA: 0x40A2314 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40A231C Offset: 0x40A231C VA: 0x40A231C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x40A235C Offset: 0x40A235C VA: 0x40A235C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
