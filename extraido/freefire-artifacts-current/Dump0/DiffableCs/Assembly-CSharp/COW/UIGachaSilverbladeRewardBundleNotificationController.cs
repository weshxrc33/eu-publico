// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaSilverbladeRewardBundleNotificationController : UIBaseController // TypeDefIndex: 20789
{

	// Fields
	private UIGachaSilverbladeRewardWndOpenBundleNotificationView m_View; // 0xB0
	private uint m_CloseDelayCall; // 0xB8
	private Action m_OnCloseAction; // 0xC0

	// Methods

	// RVA: 0x327159C Offset: 0x327159C VA: 0x327159C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3271738 Offset: 0x3271738 VA: 0x3271738
	public static ResourceID GetResourceID() { }

	// RVA: 0x32717EC Offset: 0x32717EC VA: 0x32717EC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3271874 Offset: 0x3271874 VA: 0x3271874 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x327192C Offset: 0x327192C VA: 0x327192C
	public void SetData(AutoOpenBoxBundleData autoOpenBoxBundleData) { }

	[IteratorStateMachine]
	// RVA: 0x3271C9C Offset: 0x3271C9C VA: 0x3271C9C
	public IEnumerator OnFinish() { }

	// RVA: 0x3271D70 Offset: 0x3271D70 VA: 0x3271D70
	public void SetOnCloseAction(Action onclose) { }

	// RVA: 0x3271DD8 Offset: 0x3271DD8 VA: 0x3271DD8
	public void .ctor() { }

	// RVA: 0x3271E60 Offset: 0x3271E60 VA: 0x3271E60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3271E68 Offset: 0x3271E68 VA: 0x3271E68
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3271E70 Offset: 0x3271E70 VA: 0x3271E70
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnFinish>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20788
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeRewardBundleNotificationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3271D44 Offset: 0x3271D44 VA: 0x3271D44
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3271E78 Offset: 0x3271E78 VA: 0x3271E78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3271E7C Offset: 0x3271E7C VA: 0x3271E7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3271F70 Offset: 0x3271F70 VA: 0x3271F70 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3271F78 Offset: 0x3271F78 VA: 0x3271F78 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3271FB8 Offset: 0x3271FB8 VA: 0x3271FB8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
