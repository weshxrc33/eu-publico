// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchNextRankInfoPopController : UIPopupWindowController // TypeDefIndex: 22427
{

	// Fields
	private UILadderMatchNextRankInfoPopView m_View; // 0xF0
	private UIRoot m_UIRoot; // 0xF8
	private const float m_HeightSpace = 40;
	private UIModelLadderMatch m_ModelLadderBR; // 0x100
	private UIModelCSLadderMatch m_ModelLadderCS; // 0x108
	private UIModelHippoCrisisLadderMatch m_ModelHippoCrisis; // 0x110
	private LadderConfigDataManager m_LadderConfigDataManager; // 0x118

	// Methods

	// RVA: 0x3AB7004 Offset: 0x3AB7004 VA: 0x3AB7004
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AB70B0 Offset: 0x3AB70B0 VA: 0x3AB70B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AB7490 Offset: 0x3AB7490 VA: 0x3AB7490 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3AB74F4 Offset: 0x3AB74F4 VA: 0x3AB74F4 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3AB7554 Offset: 0x3AB7554 VA: 0x3AB7554
	public void SetViewData(uint curRank, uint curPeakRankPos, JAOINJHFCPM ladderMatchType, Vector3 itempos) { }

	// RVA: 0x3AB7698 Offset: 0x3AB7698 VA: 0x3AB7698
	private void RefreshBRData(uint curRank, uint curPeakRankPos) { }

	// RVA: 0x3AB7E3C Offset: 0x3AB7E3C VA: 0x3AB7E3C
	private void RefreshCSData(uint curRank, uint curPeakRankPos) { }

	// RVA: 0x3AB885C Offset: 0x3AB885C VA: 0x3AB885C
	private void RefreshHippoCrisisData(uint curRank) { }

	// RVA: 0x3AB8D94 Offset: 0x3AB8D94 VA: 0x3AB8D94
	private void OnRankInfoBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x3AB8C6C Offset: 0x3AB8C6C VA: 0x3AB8C6C
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x3AB8FC0 Offset: 0x3AB8FC0 VA: 0x3AB8FC0
	public void .ctor() { }

	// RVA: 0x3AB8FC8 Offset: 0x3AB8FC8 VA: 0x3AB8FC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AB8FD0 Offset: 0x3AB8FD0 VA: 0x3AB8FD0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3AB8FD8 Offset: 0x3AB8FD8 VA: 0x3AB8FD8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22426
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILadderMatchNextRankInfoPopController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3AB8F94 Offset: 0x3AB8F94 VA: 0x3AB8F94
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3AB8FE0 Offset: 0x3AB8FE0 VA: 0x3AB8FE0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3AB8FE4 Offset: 0x3AB8FE4 VA: 0x3AB8FE4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3AB91F8 Offset: 0x3AB91F8 VA: 0x3AB91F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3AB9200 Offset: 0x3AB9200 VA: 0x3AB9200 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3AB9240 Offset: 0x3AB9240 VA: 0x3AB9240 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
