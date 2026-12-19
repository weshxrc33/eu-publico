// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILoginOfflinePlayController : UIBaseController // TypeDefIndex: 22649
{

	// Fields
	private UILoginOfflinePlayView m_View; // 0xB0
	private Coroutine m_AutoHideTipsCoroutine; // 0xB8
	private bool m_HasClicked; // 0xC0
	private float m_TipsShownTime; // 0xC4
	private static readonly string OFFLINE_PLAY_CLICKED_KEY; // 0x0

	// Methods

	// RVA: 0x3BE89F4 Offset: 0x3BE89F4 VA: 0x3BE89F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BE8AA8 Offset: 0x3BE8AA8 VA: 0x3BE8AA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BE8ECC Offset: 0x3BE8ECC VA: 0x3BE8ECC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3BE9078 Offset: 0x3BE9078 VA: 0x3BE9078
	private void OnButtonWithBgClick() { }

	// RVA: 0x3BE8CF4 Offset: 0x3BE8CF4 VA: 0x3BE8CF4
	private void SetViewData() { }

	// RVA: 0x3BE93AC Offset: 0x3BE93AC VA: 0x3BE93AC
	private void ShowTipsWithAutoHide() { }

	[IteratorStateMachine]
	// RVA: 0x3BE94DC Offset: 0x3BE94DC VA: 0x3BE94DC
	private IEnumerator AutoHideTipsCoroutine() { }

	// RVA: 0x3BE8F4C Offset: 0x3BE8F4C VA: 0x3BE8F4C
	private void SetBg() { }

	// RVA: 0x3BE95B8 Offset: 0x3BE95B8 VA: 0x3BE95B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3BE9644 Offset: 0x3BE9644 VA: 0x3BE9644
	public void .ctor() { }

	// RVA: 0x3BE96DC Offset: 0x3BE96DC VA: 0x3BE96DC
	private static void .cctor() { }

	// RVA: 0x3BE9748 Offset: 0x3BE9748 VA: 0x3BE9748
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BE9750 Offset: 0x3BE9750 VA: 0x3BE9750
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3BE9758 Offset: 0x3BE9758 VA: 0x3BE9758
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoHideTipsCoroutine>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22648
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILoginOfflinePlayController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3BE958C Offset: 0x3BE958C VA: 0x3BE958C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3BE9760 Offset: 0x3BE9760 VA: 0x3BE9760 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3BE9764 Offset: 0x3BE9764 VA: 0x3BE9764 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3BE9844 Offset: 0x3BE9844 VA: 0x3BE9844 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3BE984C Offset: 0x3BE984C VA: 0x3BE984C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3BE988C Offset: 0x3BE988C VA: 0x3BE988C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
