// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaELS_TT53RewardBundleNotificationController : UIBaseController // TypeDefIndex: 20651
{

	// Fields
	private UIGachaELS_TT53RewardWndOpenBundleNotificationView m_View; // 0xB0
	private uint m_CloseDelayCall; // 0xB8
	private Action m_OnCloseAction; // 0xC0

	// Methods

	// RVA: 0x319CEC4 Offset: 0x319CEC4 VA: 0x319CEC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x319D060 Offset: 0x319D060 VA: 0x319D060
	public static ResourceID GetResourceID() { }

	// RVA: 0x319D114 Offset: 0x319D114 VA: 0x319D114 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x319D19C Offset: 0x319D19C VA: 0x319D19C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x319D254 Offset: 0x319D254 VA: 0x319D254
	public void SetData(AutoOpenBoxBundleData autoOpenBoxBundleData) { }

	[IteratorStateMachine]
	// RVA: 0x319D5CC Offset: 0x319D5CC VA: 0x319D5CC
	public IEnumerator OnFinish() { }

	// RVA: 0x319D6A8 Offset: 0x319D6A8 VA: 0x319D6A8
	public void SetOnCloseAction(Action onclose) { }

	// RVA: 0x319D718 Offset: 0x319D718 VA: 0x319D718
	public void .ctor() { }

	// RVA: 0x319D7A0 Offset: 0x319D7A0 VA: 0x319D7A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x319D7A8 Offset: 0x319D7A8 VA: 0x319D7A8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x319D7B0 Offset: 0x319D7B0 VA: 0x319D7B0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnFinish>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20650
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53RewardBundleNotificationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x319D67C Offset: 0x319D67C VA: 0x319D67C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x319D7B8 Offset: 0x319D7B8 VA: 0x319D7B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x319D7BC Offset: 0x319D7BC VA: 0x319D7BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x319D8B0 Offset: 0x319D8B0 VA: 0x319D8B0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x319D8B8 Offset: 0x319D8B8 VA: 0x319D8B8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x319D8F8 Offset: 0x319D8F8 VA: 0x319D8F8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
