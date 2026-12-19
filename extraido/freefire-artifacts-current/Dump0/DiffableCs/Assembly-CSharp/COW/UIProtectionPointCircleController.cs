// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProtectionPointCircleController : UIBaseController // TypeDefIndex: 23167
{

	// Fields
	private UIProtectionPointCircleView m_View; // 0xB0
	private UIModelPeriodicLadderMatch m_ModelLadderPeriodic; // 0xB8
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xC0
	private float m_OnePointAngle; // 0xC8
	private uint m_MatchMode; // 0xCC
	private uint m_BaseScore; // 0xD0
	private uint m_ExtraScore; // 0xD4
	public string TipsDesc; // 0xD8
	public uint ProtectPointBef; // 0xE0
	public uint ProtectPointNow; // 0xE4
	private uint m_BreakPointNum; // 0xE8
	private bool m_IsMatchResultPage; // 0xEC
	private Color m_ExtraPointColor; // 0xF0
	private Color m_MinusPointColor; // 0x100
	private Color m_ExtraCircleColor; // 0x110
	private uint m_AnimStartPoint; // 0x120
	private uint m_AnimEndPoint; // 0x124
	private EProtectionState m_ProtectionState; // 0x128

	// Properties
	public uint BaseScore { get; }
	public uint ExtraScore { get; }

	// Methods

	// RVA: 0x3E65D5C Offset: 0x3E65D5C VA: 0x3E65D5C
	public uint get_BaseScore() { }

	// RVA: 0x3E65DBC Offset: 0x3E65DBC VA: 0x3E65DBC
	public uint get_ExtraScore() { }

	// RVA: 0x3E65E1C Offset: 0x3E65E1C VA: 0x3E65E1C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E65EC8 Offset: 0x3E65EC8 VA: 0x3E65EC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E66138 Offset: 0x3E66138 VA: 0x3E66138 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E6619C Offset: 0x3E6619C VA: 0x3E6619C
	private void SetProtectTitleTipDesc() { }

	// RVA: 0x3E66604 Offset: 0x3E66604 VA: 0x3E66604
	private void SetProtectionState() { }

	// RVA: 0x3E66810 Offset: 0x3E66810 VA: 0x3E66810
	private void SetBefCirclePercentAndNum(uint protectPointBefore) { }

	// RVA: 0x3E66A2C Offset: 0x3E66A2C VA: 0x3E66A2C
	public void SetNowCirclePercentAndNum(uint protectPointNow, bool isMatchResultPage) { }

	// RVA: 0x3E66F68 Offset: 0x3E66F68 VA: 0x3E66F68
	public void SetViewData(uint rank, uint protectPointBefore, uint protectPointNow, uint gameMode, uint matchMode, bool isMatchResultPage = false) { }

	// RVA: 0x3E671AC Offset: 0x3E671AC VA: 0x3E671AC
	public void DoProtectPointAnimation(uint startPoint, uint endPoint) { }

	[IteratorStateMachine]
	// RVA: 0x3E67270 Offset: 0x3E67270 VA: 0x3E67270
	public IEnumerator StartProtectPointAnimation() { }

	// RVA: 0x3E6734C Offset: 0x3E6734C VA: 0x3E6734C
	public void .ctor() { }

	// RVA: 0x3E673EC Offset: 0x3E673EC VA: 0x3E673EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E673F4 Offset: 0x3E673F4 VA: 0x3E673F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartProtectPointAnimation>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23166
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIProtectionPointCircleController <>4__this; // 0x20
	private float <lerpValue>5__2; // 0x28
	private float <speed>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3E67320 Offset: 0x3E67320 VA: 0x3E67320
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3E673FC Offset: 0x3E673FC VA: 0x3E673FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3E67400 Offset: 0x3E67400 VA: 0x3E67400 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3E67530 Offset: 0x3E67530 VA: 0x3E67530 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3E67538 Offset: 0x3E67538 VA: 0x3E67538 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3E67578 Offset: 0x3E67578 VA: 0x3E67578 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
