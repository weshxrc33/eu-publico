// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICommonRewardBundleNotificationController : UIBaseController // TypeDefIndex: 16212
{

	// Fields
	private UICommonRewardBundleNotificationView m_View; // 0xB0
	private uint m_CloseDelayCall; // 0xB8
	private Action m_OnCloseAction; // 0xC0

	// Methods

	// RVA: 0x1C89830 Offset: 0x1C89830 VA: 0x1C89830 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C899C4 Offset: 0x1C899C4 VA: 0x1C899C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C89A68 Offset: 0x1C89A68 VA: 0x1C89A68 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C89AE8 Offset: 0x1C89AE8 VA: 0x1C89AE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C89B98 Offset: 0x1C89B98 VA: 0x1C89B98
	public void SetData(AutoOpenBoxBundleData autoOpenBoxBundleData) { }

	[IteratorStateMachine]
	// RVA: 0x1C89F08 Offset: 0x1C89F08 VA: 0x1C89F08
	public IEnumerator OnFinish() { }

	// RVA: 0x1C89FDC Offset: 0x1C89FDC VA: 0x1C89FDC
	public void SetOnCloseAction(Action onclose) { }

	// RVA: 0x1C8A044 Offset: 0x1C8A044 VA: 0x1C8A044
	public void .ctor() { }

	// RVA: 0x1C8A0CC Offset: 0x1C8A0CC VA: 0x1C8A0CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C8A0D4 Offset: 0x1C8A0D4 VA: 0x1C8A0D4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C8A0DC Offset: 0x1C8A0DC VA: 0x1C8A0DC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnFinish>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16211
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICommonRewardBundleNotificationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C89FB0 Offset: 0x1C89FB0 VA: 0x1C89FB0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C8A0E4 Offset: 0x1C8A0E4 VA: 0x1C8A0E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C8A0E8 Offset: 0x1C8A0E8 VA: 0x1C8A0E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C8A1DC Offset: 0x1C8A1DC VA: 0x1C8A1DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C8A1E4 Offset: 0x1C8A1E4 VA: 0x1C8A1E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C8A224 Offset: 0x1C8A224 VA: 0x1C8A224 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
