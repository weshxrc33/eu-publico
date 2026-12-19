// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILimitedTimeRankTipController : UIPopupWindowController // TypeDefIndex: 22508
{

	// Fields
	private UILimitedTimeRankTipView m_View; // 0xF0
	private Color m_ColorSpecialPoint; // 0xF8
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0x108
	private UICountDownController m_CDController; // 0x110
	private uint m_GameModeID; // 0x118

	// Methods

	// RVA: 0x3B31E98 Offset: 0x3B31E98 VA: 0x3B31E98
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B31F44 Offset: 0x3B31F44 VA: 0x3B31F44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B32260 Offset: 0x3B32260 VA: 0x3B32260 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B322C4 Offset: 0x3B322C4 VA: 0x3B322C4 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3B32324 Offset: 0x3B32324 VA: 0x3B32324
	public void SetViewData(uint curPoint, ulong endTime, Vector3 itempos, uint gameMode) { }

	// RVA: 0x3B32DB4 Offset: 0x3B32DB4 VA: 0x3B32DB4
	private void GotoLeaderboard() { }

	[IteratorStateMachine]
	// RVA: 0x3B32CCC Offset: 0x3B32CCC VA: 0x3B32CCC
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x3B32EF0 Offset: 0x3B32EF0 VA: 0x3B32EF0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B32EF8 Offset: 0x3B32EF8 VA: 0x3B32EF8
	private void <SetViewData>b__10_0() { }

	// RVA: 0x3B32F00 Offset: 0x3B32F00 VA: 0x3B32F00
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B32F08 Offset: 0x3B32F08 VA: 0x3B32F08
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3B32F10 Offset: 0x3B32F10 VA: 0x3B32F10
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22507
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILimitedTimeRankTipController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3B32EC4 Offset: 0x3B32EC4 VA: 0x3B32EC4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3B32F18 Offset: 0x3B32F18 VA: 0x3B32F18 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3B32F1C Offset: 0x3B32F1C VA: 0x3B32F1C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3B33120 Offset: 0x3B33120 VA: 0x3B33120 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3B33128 Offset: 0x3B33128 VA: 0x3B33128 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3B33168 Offset: 0x3B33168 VA: 0x3B33168 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
