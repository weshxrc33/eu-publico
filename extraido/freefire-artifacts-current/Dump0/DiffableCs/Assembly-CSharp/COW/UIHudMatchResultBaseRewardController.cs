// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultBaseRewardController : UIBaseController // TypeDefIndex: 17873
{

	// Fields
	private UIHudMatchResultBaseRewardView m_View; // 0xB0
	private MatchIncome m_MatchIncome; // 0xB8
	private MatchStats m_MatchStats; // 0xC0
	private ulong m_MatchEndTimeStamp; // 0xC8
	private Action<Transform, MatchIncome, MatchStats, ulong> m_OnShowDetail; // 0xD0

	// Methods

	// RVA: 0x24A0F1C Offset: 0x24A0F1C VA: 0x24A0F1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x24A0FC8 Offset: 0x24A0FC8 VA: 0x24A0FC8
	public void SetDetailCallback(Action<Transform, MatchIncome, MatchStats, ulong> callback) { }

	// RVA: 0x24A1030 Offset: 0x24A1030 VA: 0x24A1030
	public void ShowRewardData(MatchIncome income, MatchStats stats, ulong timeStamp) { }

	[IteratorStateMachine]
	// RVA: 0x24A20BC Offset: 0x24A20BC VA: 0x24A20BC
	private IEnumerator ScrollCount(List<uint> targetCounts, List<UILabel> targetLabels, List<GameObject> vfxs, List<TweenColor> tweenColors, List<TweenScale> tweenScales) { }

	// RVA: 0x24A222C Offset: 0x24A222C VA: 0x24A222C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24A2488 Offset: 0x24A2488 VA: 0x24A2488 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x24A2514 Offset: 0x24A2514 VA: 0x24A2514 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x24A25A0 Offset: 0x24A25A0 VA: 0x24A25A0
	private void OnClickDetailBtn() { }

	// RVA: 0x24A2630 Offset: 0x24A2630 VA: 0x24A2630
	public void .ctor() { }

	// RVA: 0x24A26B8 Offset: 0x24A26B8 VA: 0x24A26B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24A26C0 Offset: 0x24A26C0 VA: 0x24A26C0
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x24A26C8 Offset: 0x24A26C8 VA: 0x24A26C8
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollCount>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17872
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public List<uint> targetCounts; // 0x20
	public List<UILabel> targetLabels; // 0x28
	public UIHudMatchResultBaseRewardController <>4__this; // 0x30
	public List<TweenScale> tweenScales; // 0x38
	public List<TweenColor> tweenColors; // 0x40
	public List<GameObject> vfxs; // 0x48
	private int <scrollCount>5__2; // 0x50
	private StringBuilder[] <sb>5__3; // 0x58
	private string[] <oldValue>5__4; // 0x60
	private string[] <newValue>5__5; // 0x68
	private int[] <curNum>5__6; // 0x70
	private float <lerpValue>5__7; // 0x78

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24A2200 Offset: 0x24A2200 VA: 0x24A2200
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24A26D0 Offset: 0x24A26D0 VA: 0x24A26D0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24A26D4 Offset: 0x24A26D4 VA: 0x24A26D4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24A31A8 Offset: 0x24A31A8 VA: 0x24A31A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24A31B0 Offset: 0x24A31B0 VA: 0x24A31B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24A31F0 Offset: 0x24A31F0 VA: 0x24A31F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
