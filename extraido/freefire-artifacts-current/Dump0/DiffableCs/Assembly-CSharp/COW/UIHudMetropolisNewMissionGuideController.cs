// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMetropolisNewMissionGuideController : UIBaseController // TypeDefIndex: 17976
{

	// Fields
	private UIHudMetropolisGuideView m_View; // 0xB0
	private GNHDFAMHMPH m_NewMission; // 0xB8
	private UIHudMetropolisGuideController m_Parent; // 0xC0

	// Methods

	// RVA: 0x2537CCC Offset: 0x2537CCC VA: 0x2537CCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2537D78 Offset: 0x2537D78 VA: 0x2537D78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2538020 Offset: 0x2538020 VA: 0x2538020 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x2538154 Offset: 0x2538154 VA: 0x2538154 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2538270 Offset: 0x2538270 VA: 0x2538270
	private void OnClickGuideBtn() { }

	// RVA: 0x253840C Offset: 0x253840C VA: 0x253840C
	private void OnShowNewGuideMission(uint missionId) { }

	[IteratorStateMachine]
	// RVA: 0x25388E4 Offset: 0x25388E4 VA: 0x25388E4
	private IEnumerator PlayAnim() { }

	// RVA: 0x25389C0 Offset: 0x25389C0 VA: 0x25389C0
	public void .ctor() { }

	// RVA: 0x2538A48 Offset: 0x2538A48 VA: 0x2538A48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2538A50 Offset: 0x2538A50 VA: 0x2538A50
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x2538A58 Offset: 0x2538A58 VA: 0x2538A58
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnim>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17975
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMetropolisNewMissionGuideController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2538994 Offset: 0x2538994 VA: 0x2538994
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2538A60 Offset: 0x2538A60 VA: 0x2538A60 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2538A64 Offset: 0x2538A64 VA: 0x2538A64 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2538BEC Offset: 0x2538BEC VA: 0x2538BEC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2538BF4 Offset: 0x2538BF4 VA: 0x2538BF4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2538C34 Offset: 0x2538C34 VA: 0x2538C34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
