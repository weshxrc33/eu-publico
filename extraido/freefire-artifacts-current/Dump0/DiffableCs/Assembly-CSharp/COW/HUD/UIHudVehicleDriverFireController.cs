// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudVehicleDriverFireController : UIHudVehicleItemButtonController // TypeDefIndex: 32237
{

	// Fields
	private UIHudVehicleDriverFireView m_View; // 0xF0
	private Player m_LocalPlayer; // 0xF8
	private JBEPLCLMGNM m_Weapon; // 0x100
	private bool m_Active; // 0x108
	private const int AxisKey = 1;
	private const float ENTER_AIMING_TIME = 0.15;
	private float m_ButtonDownTime; // 0x10C
	private int m_RightBoard; // 0x110
	private float m_BGRangeRadius; // 0x114
	private bool m_Aiming; // 0x118
	private UserControlHandler m_Handler; // 0x120
	private UserControlAxisData m_AxisData; // 0x128
	private Vector3 m_DefaultPos; // 0x130
	private bool m_PendingResetIgnore; // 0x13C
	private bool m_TouchingThroughAreaInited; // 0x13D
	private Color m_ActiveNormalColor; // 0x140
	private Color m_ActiveIconColor; // 0x150
	private Color m_DeactiveNormalColor; // 0x160
	private Color m_DeactiveIconColor; // 0x170

	// Properties
	private float GameTime { get; }

	// Methods

	// RVA: 0x55A575C Offset: 0x55A575C VA: 0x55A575C
	public static ResourceID GetResourceID() { }

	// RVA: 0x55A5808 Offset: 0x55A5808 VA: 0x55A5808 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55A5B78 Offset: 0x55A5B78 VA: 0x55A5B78 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x55A5C00 Offset: 0x55A5C00 VA: 0x55A5C00 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x55A5FF8 Offset: 0x55A5FF8 VA: 0x55A5FF8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x55A63E4 Offset: 0x55A63E4 VA: 0x55A63E4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x55A6514 Offset: 0x55A6514 VA: 0x55A6514
	private void OnLocalPlayerAdd() { }

	// RVA: 0x55A5F58 Offset: 0x55A5F58 VA: 0x55A5F58
	private void InitTouchingThroughAreaInNeed() { }

	[IteratorStateMachine]
	// RVA: 0x55A6574 Offset: 0x55A6574 VA: 0x55A6574
	private IEnumerator DelayInitTouchingThroughArea() { }

	// RVA: 0x55A6650 Offset: 0x55A6650 VA: 0x55A6650
	private void InitTouchingThroughArea() { }

	// RVA: 0x55A6A3C Offset: 0x55A6A3C VA: 0x55A6A3C Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x55A6B54 Offset: 0x55A6B54 VA: 0x55A6B54 Slot: 57
	protected override void OnBtnUp() { }

	// RVA: 0x55A6AB0 Offset: 0x55A6AB0 VA: 0x55A6AB0
	private float get_GameTime() { }

	// RVA: 0x55A5D34 Offset: 0x55A5D34 VA: 0x55A5D34
	private void UpdateRefs() { }

	// RVA: 0x55A6BC0 Offset: 0x55A6BC0 VA: 0x55A6BC0 Slot: 63
	protected override void Update() { }

	// RVA: 0x55A6DE4 Offset: 0x55A6DE4 VA: 0x55A6DE4
	private void SetActive(bool e) { }

	// RVA: 0x55A724C Offset: 0x55A724C VA: 0x55A724C
	private void EnterAiming() { }

	// RVA: 0x55A61BC Offset: 0x55A61BC VA: 0x55A61BC
	private void ExitAiming() { }

	// RVA: 0x55A6F44 Offset: 0x55A6F44 VA: 0x55A6F44
	private bool UpdateAiming() { }

	// RVA: 0x55A73F4 Offset: 0x55A73F4 VA: 0x55A73F4
	private void OnStopAiming() { }

	// RVA: 0x55A71D4 Offset: 0x55A71D4 VA: 0x55A71D4
	private void IgnoreNextButtonUp() { }

	// RVA: 0x55A6388 Offset: 0x55A6388 VA: 0x55A6388
	private void ResetIgnoreButtonUpInNeed() { }

	// RVA: 0x55A74CC Offset: 0x55A74CC VA: 0x55A74CC
	public void .ctor() { }

	// RVA: 0x55A7548 Offset: 0x55A7548 VA: 0x55A7548
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55A7550 Offset: 0x55A7550 VA: 0x55A7550
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x55A7558 Offset: 0x55A7558 VA: 0x55A7558
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x55A7560 Offset: 0x55A7560 VA: 0x55A7560
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x55A7568 Offset: 0x55A7568 VA: 0x55A7568
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x55A7570 Offset: 0x55A7570 VA: 0x55A7570
	public void <>iFixBaseProxy_OnBtnUp() { }

	// RVA: 0x55A7578 Offset: 0x55A7578 VA: 0x55A7578
	public void <>iFixBaseProxy_Update() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayInitTouchingThroughArea>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32236
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudVehicleDriverFireController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x55A6624 Offset: 0x55A6624 VA: 0x55A6624
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x55A7580 Offset: 0x55A7580 VA: 0x55A7580 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x55A7584 Offset: 0x55A7584 VA: 0x55A7584 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x55A7614 Offset: 0x55A7614 VA: 0x55A7614 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x55A761C Offset: 0x55A761C VA: 0x55A761C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x55A765C Offset: 0x55A765C VA: 0x55A765C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
