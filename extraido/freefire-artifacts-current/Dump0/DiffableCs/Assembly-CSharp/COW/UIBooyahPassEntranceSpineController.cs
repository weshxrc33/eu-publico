// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassEntranceSpineController : UINavigationController // TypeDefIndex: 19871
{

	// Fields
	private UIBooyahPassEntranceSpineView m_View; // 0x128
	private UIBooyahPassEntranceSpineController.SpineAnimState m_CurSpineAnimState; // 0x130
	private PlayableDirector m_PlayableDirector; // 0x138
	private PlayableDirector m_PlayableDirector_02; // 0x140
	private UIModelBooyahPass m_ModelBooyahPass; // 0x148
	private ulong m_AccountID; // 0x150
	private Coroutine m_WaitSwitchStateCoroutine; // 0x158

	// Methods

	// RVA: 0x2DE145C Offset: 0x2DE145C VA: 0x2DE145C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DE1508 Offset: 0x2DE1508 VA: 0x2DE1508 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DE1A4C Offset: 0x2DE1A4C VA: 0x2DE1A4C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2DE1AD4 Offset: 0x2DE1AD4 VA: 0x2DE1AD4
	public void ShowNext(string text) { }

	// RVA: 0x2DE1824 Offset: 0x2DE1824 VA: 0x2DE1824
	private void SwitchStateToPlayAnim(UIBooyahPassEntranceSpineController.SpineAnimState nextState) { }

	// RVA: 0x2DE1E20 Offset: 0x2DE1E20 VA: 0x2DE1E20
	private bool CheckSpineAnim(UIBooyahPassEntranceSpineController.SpineAnimState nextState) { }

	// RVA: 0x2DE1C00 Offset: 0x2DE1C00 VA: 0x2DE1C00
	private void ShowSpineAnimByState(UIBooyahPassEntranceSpineController.SpineAnimState nextState) { }

	[IteratorStateMachine]
	// RVA: 0x2DE21D8 Offset: 0x2DE21D8 VA: 0x2DE21D8
	private IEnumerator WaitSecondToSwitchState(UIBooyahPassEntranceSpineController.SpineAnimState curState, UIBooyahPassEntranceSpineController.SpineAnimState nextState) { }

	// RVA: 0x2DE22D8 Offset: 0x2DE22D8 VA: 0x2DE22D8 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2DE24CC Offset: 0x2DE24CC VA: 0x2DE24CC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2DE2530 Offset: 0x2DE2530 VA: 0x2DE2530 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2DE2594 Offset: 0x2DE2594 VA: 0x2DE2594
	private void OnBtnNextStepClick() { }

	// RVA: 0x2DE2604 Offset: 0x2DE2604 VA: 0x2DE2604
	public void .ctor() { }

	// RVA: 0x2DE268C Offset: 0x2DE268C VA: 0x2DE268C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DE2694 Offset: 0x2DE2694 VA: 0x2DE2694
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2DE269C Offset: 0x2DE269C VA: 0x2DE269C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2DE26A4 Offset: 0x2DE26A4 VA: 0x2DE26A4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2DE26AC Offset: 0x2DE26AC VA: 0x2DE26AC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SpineAnimState // TypeDefIndex: 19869
{

	// Fields
	public int value__; // 0x0
	public const UIBooyahPassEntranceSpineController.SpineAnimState State1 = 0;
	public const UIBooyahPassEntranceSpineController.SpineAnimState State2 = 1;
	public const UIBooyahPassEntranceSpineController.SpineAnimState State3 = 2;
	public const UIBooyahPassEntranceSpineController.SpineAnimState State4 = 3;
	public const UIBooyahPassEntranceSpineController.SpineAnimState FallBack = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitSecondToSwitchState>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19870
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPassEntranceSpineController.SpineAnimState curState; // 0x20
	public UIBooyahPassEntranceSpineController <>4__this; // 0x28
	public UIBooyahPassEntranceSpineController.SpineAnimState nextState; // 0x30
	private float <waitBtnTime>5__2; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2DE22AC Offset: 0x2DE22AC VA: 0x2DE22AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2DE26B4 Offset: 0x2DE26B4 VA: 0x2DE26B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2DE26B8 Offset: 0x2DE26B8 VA: 0x2DE26B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2DE29A8 Offset: 0x2DE29A8 VA: 0x2DE29A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2DE29B0 Offset: 0x2DE29B0 VA: 0x2DE29B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2DE29F0 Offset: 0x2DE29F0 VA: 0x2DE29F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
