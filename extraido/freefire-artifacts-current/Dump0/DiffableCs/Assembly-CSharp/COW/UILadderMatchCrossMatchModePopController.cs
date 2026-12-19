// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchCrossMatchModePopController : UIPopupWindowController // TypeDefIndex: 22421
{

	// Fields
	private UILadderMatchCrossMatchModePopView m_View; // 0xF0
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0xF8
	private UIModelCSLadderMatch m_ModelLadderCS; // 0x100
	private UIModelLadderMatch m_ModelLadderBR; // 0x108
	private UICrossMatchModeRankInfoController m_HeroicCrossModeInfoCtrl; // 0x110
	private UICrossMatchModeRankInfoController m_MasterCrossModeInfoCtrl; // 0x118

	// Methods

	// RVA: 0x3AB3F8C Offset: 0x3AB3F8C VA: 0x3AB3F8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AB4038 Offset: 0x3AB4038 VA: 0x3AB4038 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AB4358 Offset: 0x3AB4358 VA: 0x3AB4358 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3AB43BC Offset: 0x3AB43BC VA: 0x3AB43BC Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3AB441C Offset: 0x3AB441C VA: 0x3AB441C
	public void SetViewData(uint curRank, JAOINJHFCPM ladderMatchType, Vector3 itempos) { }

	[IteratorStateMachine]
	// RVA: 0x3AB4B98 Offset: 0x3AB4B98 VA: 0x3AB4B98
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x3AB4CAC Offset: 0x3AB4CAC VA: 0x3AB4CAC
	public void .ctor() { }

	// RVA: 0x3AB4CB4 Offset: 0x3AB4CB4 VA: 0x3AB4CB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AB4CBC Offset: 0x3AB4CBC VA: 0x3AB4CBC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3AB4CC4 Offset: 0x3AB4CC4 VA: 0x3AB4CC4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22420
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILadderMatchCrossMatchModePopController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3AB4C80 Offset: 0x3AB4C80 VA: 0x3AB4C80
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3AB4CCC Offset: 0x3AB4CCC VA: 0x3AB4CCC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3AB4CD0 Offset: 0x3AB4CD0 VA: 0x3AB4CD0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3AB4EE4 Offset: 0x3AB4EE4 VA: 0x3AB4EE4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3AB4EEC Offset: 0x3AB4EEC VA: 0x3AB4EEC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3AB4F2C Offset: 0x3AB4F2C VA: 0x3AB4F2C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
