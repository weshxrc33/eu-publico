// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICombinationDetailTipsController : UIPopupWindowController // TypeDefIndex: 20169
{

	// Fields
	private UICombinationDetailTipsView m_View; // 0xF0
	private List<UILabel> m_Labels; // 0xF8
	private List<GameObject> m_LabelContainer; // 0x100
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x108
	private UIModelLadderMatch m_ModelLadderMatch; // 0x110
	private List<UIStandardItemMiniController> m_RewardItemCtrlList; // 0x118
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0x120

	// Methods

	// RVA: 0x2F79128 Offset: 0x2F79128 VA: 0x2F79128
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F791D4 Offset: 0x2F791D4 VA: 0x2F791D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F79600 Offset: 0x2F79600 VA: 0x2F79600 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F79664 Offset: 0x2F79664 VA: 0x2F79664 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2F796C4 Offset: 0x2F796C4 VA: 0x2F796C4
	public void SetViewData(uint matchMode, bool needFirstWinTip, bool needDoubleWinTip, Dictionary<uint, string> labelDescrips, Dictionary<uint, List<ResourceID>> spriteResIds, Vector3 itempos, uint maxCount, bool showSlayDragBuff = false) { }

	// RVA: 0x2F7AEC4 Offset: 0x2F7AEC4 VA: 0x2F7AEC4
	private void SetDoubleWinViewData(bool needDoubleWinTip, uint matchMode) { }

	// RVA: 0x2F79FBC Offset: 0x2F79FBC VA: 0x2F79FBC
	private void SetDailyFirstWinViewData(bool needFirstWinTip, uint matchMode) { }

	// RVA: 0x2F7B54C Offset: 0x2F7B54C VA: 0x2F7B54C
	private void SetDailyTaskReward(List<BaseItemInfo> lst) { }

	[IteratorStateMachine]
	// RVA: 0x2F7B464 Offset: 0x2F7B464 VA: 0x2F7B464
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x2F7B9FC Offset: 0x2F7B9FC VA: 0x2F7B9FC
	public void .ctor() { }

	// RVA: 0x2F7BB30 Offset: 0x2F7BB30 VA: 0x2F7BB30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F7BB38 Offset: 0x2F7BB38 VA: 0x2F7BB38
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2F7BB40 Offset: 0x2F7BB40 VA: 0x2F7BB40
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20167
{

	// Fields
	public static readonly UICombinationDetailTipsController.<>c <>9; // 0x0
	public static Predicate<uint> <>9__14_0; // 0x8
	public static Converter<uint, object> <>9__14_1; // 0x10
	public static Predicate<uint> <>9__14_2; // 0x18
	public static Converter<uint, object> <>9__14_3; // 0x20

	// Methods

	// RVA: 0x2F7BB48 Offset: 0x2F7BB48 VA: 0x2F7BB48
	private static void .cctor() { }

	// RVA: 0x2F7BBAC Offset: 0x2F7BBAC VA: 0x2F7BBAC
	public void .ctor() { }

	// RVA: 0x2F7BBB4 Offset: 0x2F7BBB4 VA: 0x2F7BBB4
	internal bool <SetDailyFirstWinViewData>b__14_0(uint i) { }

	// RVA: 0x2F7BBC0 Offset: 0x2F7BBC0 VA: 0x2F7BBC0
	internal object <SetDailyFirstWinViewData>b__14_1(uint s) { }

	// RVA: 0x2F7BC24 Offset: 0x2F7BC24 VA: 0x2F7BC24
	internal bool <SetDailyFirstWinViewData>b__14_2(uint i) { }

	// RVA: 0x2F7BC30 Offset: 0x2F7BC30 VA: 0x2F7BC30
	internal object <SetDailyFirstWinViewData>b__14_3(uint s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20168
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICombinationDetailTipsController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2F7B9D0 Offset: 0x2F7B9D0 VA: 0x2F7B9D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2F7BC94 Offset: 0x2F7BC94 VA: 0x2F7BC94 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2F7BC98 Offset: 0x2F7BC98 VA: 0x2F7BC98 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2F7BEAC Offset: 0x2F7BEAC VA: 0x2F7BEAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2F7BEB4 Offset: 0x2F7BEB4 VA: 0x2F7BEB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2F7BEF4 Offset: 0x2F7BEF4 VA: 0x2F7BEF4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
