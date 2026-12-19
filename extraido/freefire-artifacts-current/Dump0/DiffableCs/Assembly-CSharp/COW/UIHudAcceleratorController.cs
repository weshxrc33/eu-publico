// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAcceleratorController : UIHudVehicleButtonBaseController // TypeDefIndex: 21072
{

	// Fields
	private UIHudAcceleratorView m_View; // 0xD0

	// Methods

	// RVA: 0x33C50F0 Offset: 0x33C50F0 VA: 0x33C50F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x33C5194 Offset: 0x33C5194 VA: 0x33C5194 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33C53D8 Offset: 0x33C53D8 VA: 0x33C53D8 Slot: 36
	protected override void OnVisibilityChanged() { }

	[IteratorStateMachine]
	// RVA: 0x33C5488 Offset: 0x33C5488 VA: 0x33C5488
	private IEnumerator CheckInputTouch() { }

	// RVA: 0x33C5564 Offset: 0x33C5564 VA: 0x33C5564 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x33C55EC Offset: 0x33C55EC VA: 0x33C55EC Slot: 63
	protected override bool CanLockInput() { }

	// RVA: 0x33C564C Offset: 0x33C564C VA: 0x33C564C Slot: 60
	protected override EControlMode ShowInControlMode() { }

	// RVA: 0x33C56A8 Offset: 0x33C56A8 VA: 0x33C56A8 Slot: 39
	public override void Show() { }

	// RVA: 0x33C57EC Offset: 0x33C57EC VA: 0x33C57EC
	public void SetButtonState(Player.FDPFGOFGNMI status) { }

	// RVA: 0x33C5A20 Offset: 0x33C5A20 VA: 0x33C5A20
	public void .ctor() { }

	// RVA: 0x33C5A28 Offset: 0x33C5A28 VA: 0x33C5A28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33C5A30 Offset: 0x33C5A30 VA: 0x33C5A30
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x33C5A38 Offset: 0x33C5A38 VA: 0x33C5A38
	public bool <>iFixBaseProxy_CanLockInput() { }

	// RVA: 0x33C5A40 Offset: 0x33C5A40 VA: 0x33C5A40
	public void <>iFixBaseProxy_Show() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CheckInputTouch>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21071
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudAcceleratorController <>4__this; // 0x20
	private bool <needFinish>5__2; // 0x28
	private bool <pressed>5__3; // 0x29

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x33C5538 Offset: 0x33C5538 VA: 0x33C5538
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x33C5A48 Offset: 0x33C5A48 VA: 0x33C5A48 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x33C5A4C Offset: 0x33C5A4C VA: 0x33C5A4C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x33C5FBC Offset: 0x33C5FBC VA: 0x33C5FBC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x33C5FC4 Offset: 0x33C5FC4 VA: 0x33C5FC4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x33C6004 Offset: 0x33C6004 VA: 0x33C6004 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
