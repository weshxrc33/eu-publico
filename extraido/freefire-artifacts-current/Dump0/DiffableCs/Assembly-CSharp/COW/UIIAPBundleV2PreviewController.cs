// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIIAPBundleV2PreviewController : UIPopupWindowController // TypeDefIndex: 17089
{

	// Fields
	private UIIAPBundleV2PreviewView m_View; // 0xF0
	private uint m_PlayVFXDelayCall; // 0xF8
	private List<GameObject> m_VFXObjList; // 0x100

	// Methods

	// RVA: 0x2098A30 Offset: 0x2098A30 VA: 0x2098A30
	public static ResourceID GetResourceID() { }

	// RVA: 0x2098ADC Offset: 0x2098ADC VA: 0x2098ADC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2099110 Offset: 0x2099110 VA: 0x2099110 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2098E64 Offset: 0x2098E64 VA: 0x2098E64
	private bool CheckIsChoose1From3() { }

	[IteratorStateMachine]
	// RVA: 0x20991D8 Offset: 0x20991D8 VA: 0x20991D8
	private IEnumerator DelayInstantVFXObj(ResourceID resId, bool isChoose1From3) { }

	// RVA: 0x209959C Offset: 0x209959C VA: 0x209959C
	private void PlayVFX(bool isChoose1From3) { }

	// RVA: 0x20992AC Offset: 0x20992AC VA: 0x20992AC
	private void InstantVFXObj(Transform parent, ResourceID resId) { }

	// RVA: 0x2099860 Offset: 0x2099860 VA: 0x2099860
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x20998EC Offset: 0x20998EC VA: 0x20998EC
	private void <PlayVFX>b__8_0() { }

	// RVA: 0x20998F4 Offset: 0x20998F4 VA: 0x20998F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20998FC Offset: 0x20998FC VA: 0x20998FC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayInstantVFXObj>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17088
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIIAPBundleV2PreviewController <>4__this; // 0x20
	public ResourceID resId; // 0x28
	public bool isChoose1From3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2099834 Offset: 0x2099834 VA: 0x2099834
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2099904 Offset: 0x2099904 VA: 0x2099904 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2099908 Offset: 0x2099908 VA: 0x2099908 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2099A84 Offset: 0x2099A84 VA: 0x2099A84 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2099A8C Offset: 0x2099A8C VA: 0x2099A8C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2099ACC Offset: 0x2099ACC VA: 0x2099ACC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
