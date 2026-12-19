// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCommonTipsInRightPosController : UIPopupWindowController // TypeDefIndex: 21253
{

	// Fields
	private UIHudCommonTipsInRightPosView m_View; // 0xF0
	private Vector3 m_RPos; // 0xF8
	private Vector3 m_LPos; // 0x104
	private Coroutine m_Coroutine; // 0x110
	private uint m_DelayHideId; // 0x118
	private float m_DelayHideTime; // 0x11C

	// Methods

	// RVA: 0x349BB54 Offset: 0x349BB54 VA: 0x349BB54
	public static ResourceID GetResourceID() { }

	// RVA: 0x349BC08 Offset: 0x349BC08 VA: 0x349BC08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x349BDA4 Offset: 0x349BDA4 VA: 0x349BDA4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x349BE8C Offset: 0x349BE8C VA: 0x349BE8C Slot: 40
	public override void Hide() { }

	// RVA: 0x349BF78 Offset: 0x349BF78 VA: 0x349BF78 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x349BFD8 Offset: 0x349BFD8 VA: 0x349BFD8 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x349C044 Offset: 0x349C044 VA: 0x349C044
	public void SetData(Vector3 rPos, Vector3 lPos, string tipsLabel) { }

	[IteratorStateMachine]
	// RVA: 0x349C2C0 Offset: 0x349C2C0 VA: 0x349C2C0
	private IEnumerator SetRealPosition() { }

	// RVA: 0x349C394 Offset: 0x349C394 VA: 0x349C394
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x349C3A4 Offset: 0x349C3A4 VA: 0x349C3A4
	private void <SetData>b__12_0() { }

	// RVA: 0x349C3D8 Offset: 0x349C3D8 VA: 0x349C3D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x349C3E0 Offset: 0x349C3E0 VA: 0x349C3E0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x349C3E8 Offset: 0x349C3E8 VA: 0x349C3E8
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x349C3F0 Offset: 0x349C3F0 VA: 0x349C3F0
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x349C3F8 Offset: 0x349C3F8 VA: 0x349C3F8
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetRealPosition>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21252
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCommonTipsInRightPosController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x349C368 Offset: 0x349C368 VA: 0x349C368
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x349C400 Offset: 0x349C400 VA: 0x349C400 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x349C404 Offset: 0x349C404 VA: 0x349C404 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x349C6C4 Offset: 0x349C6C4 VA: 0x349C6C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x349C6CC Offset: 0x349C6CC VA: 0x349C6CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x349C70C Offset: 0x349C70C VA: 0x349C70C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
