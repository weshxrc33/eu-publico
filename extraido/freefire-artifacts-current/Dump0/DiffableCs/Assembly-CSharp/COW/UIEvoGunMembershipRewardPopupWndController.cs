// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvoGunMembershipRewardPopupWndController : UIPopupWindowController // TypeDefIndex: 20449
{

	// Fields
	private UIEvoGunMembershipRewardPopupWndView m_View; // 0xF0
	private Vector3 PrivilegeItemSize; // 0xF8
	private UITable2.Margin PrivilegeItemMargin; // 0x108
	private UIModelEvoPass m_ModelEvoPass; // 0x110
	private Coroutine m_ShowVFXCoroutine; // 0x118
	private Animation m_VFXAnimation; // 0x120

	// Methods

	// RVA: 0x309F908 Offset: 0x309F908 VA: 0x309F908
	public static ResourceID GetResourceID() { }

	// RVA: 0x309F9B4 Offset: 0x309F9B4 VA: 0x309F9B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x309FC38 Offset: 0x309FC38 VA: 0x309FC38 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x309FCF8 Offset: 0x309FCF8 VA: 0x309FCF8
	private void InitTemplate() { }

	// RVA: 0x309FE2C Offset: 0x309FE2C VA: 0x309FE2C
	private void RefreshEvoPassAwardList() { }

	// RVA: 0x30A037C Offset: 0x30A037C VA: 0x30A037C
	private void StartVFX() { }

	[IteratorStateMachine]
	// RVA: 0x30A0460 Offset: 0x30A0460 VA: 0x30A0460
	private IEnumerator ShowVFXCoroutine() { }

	// RVA: 0x30A053C Offset: 0x30A053C VA: 0x30A053C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x30A05D4 Offset: 0x30A05D4 VA: 0x30A05D4
	private UITable2.IUITable2Item <InitTemplate>b__9_0() { }

	[CompilerGenerated]
	// RVA: 0x30A0688 Offset: 0x30A0688 VA: 0x30A0688
	private UITable2.IUITable2Item <InitTemplate>b__9_1() { }

	// RVA: 0x30A073C Offset: 0x30A073C VA: 0x30A073C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30A0744 Offset: 0x30A0744 VA: 0x30A0744
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20447
{

	// Fields
	public static readonly UIEvoGunMembershipRewardPopupWndController.<>c <>9; // 0x0
	public static Comparison<MembershipAwardDesc> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x30A074C Offset: 0x30A074C VA: 0x30A074C
	private static void .cctor() { }

	// RVA: 0x30A07B0 Offset: 0x30A07B0 VA: 0x30A07B0
	public void .ctor() { }

	// RVA: 0x30A07B8 Offset: 0x30A07B8 VA: 0x30A07B8
	internal int <RefreshEvoPassAwardList>b__10_0(MembershipAwardDesc x, MembershipAwardDesc y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowVFXCoroutine>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20448
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIEvoGunMembershipRewardPopupWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x30A0510 Offset: 0x30A0510 VA: 0x30A0510
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x30A0854 Offset: 0x30A0854 VA: 0x30A0854 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x30A0858 Offset: 0x30A0858 VA: 0x30A0858 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x30A0A60 Offset: 0x30A0A60 VA: 0x30A0A60 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x30A0A68 Offset: 0x30A0A68 VA: 0x30A0A68 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x30A0AA8 Offset: 0x30A0AA8 VA: 0x30A0AA8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
