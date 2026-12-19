// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRankSeasonScheduleDetailTipsController : UIPopupWindowController // TypeDefIndex: 23217
{

	// Fields
	private UIRankSeasonScheduleDetailTipsView m_View; // 0xF0
	private UIRoot m_UIRoot; // 0xF8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x100
	private UIModelLadderMatch m_ModelBRLadderMatch; // 0x108
	private const float m_HeightSpace = 40;
	private uint m_MatchMode; // 0x110

	// Methods

	// RVA: 0x3E9F9B8 Offset: 0x3E9F9B8 VA: 0x3E9F9B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E9FA64 Offset: 0x3E9FA64 VA: 0x3E9FA64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E9FD80 Offset: 0x3E9FD80 VA: 0x3E9FD80 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3E9FDE0 Offset: 0x3E9FDE0 VA: 0x3E9FDE0
	public void SetViewData(uint matchMode, Vector3 itempos) { }

	[IteratorStateMachine]
	// RVA: 0x3E9FEF0 Offset: 0x3E9FEF0 VA: 0x3E9FEF0
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x3E9FFD8 Offset: 0x3E9FFD8 VA: 0x3E9FFD8
	private void SetView(ulong openTime, ulong endTime) { }

	// RVA: 0x3EA0330 Offset: 0x3EA0330 VA: 0x3EA0330
	public void .ctor() { }

	// RVA: 0x3EA0338 Offset: 0x3EA0338 VA: 0x3EA0338
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EA0340 Offset: 0x3EA0340 VA: 0x3EA0340
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23216
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRankSeasonScheduleDetailTipsController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3EA0304 Offset: 0x3EA0304 VA: 0x3EA0304
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3EA0348 Offset: 0x3EA0348 VA: 0x3EA0348 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3EA034C Offset: 0x3EA034C VA: 0x3EA034C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3EA0560 Offset: 0x3EA0560 VA: 0x3EA0560 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3EA0568 Offset: 0x3EA0568 VA: 0x3EA0568 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3EA05A8 Offset: 0x3EA05A8 VA: 0x3EA05A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
