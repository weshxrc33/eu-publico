// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudIngameHighLightTipController : UIBaseController // TypeDefIndex: 21511
{

	// Fields
	private UIHudIngameHighLightTipView m_View; // 0xB0
	private BoxCollider m_BindBoxCollider; // 0xB8
	private Vector3 m_hintPos; // 0xC0
	private Coroutine m_coroutine; // 0xD0
	private bool m_noHint; // 0xD8

	// Methods

	// RVA: 0x35F03E0 Offset: 0x35F03E0 VA: 0x35F03E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x35F048C Offset: 0x35F048C VA: 0x35F048C Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x35F0784 Offset: 0x35F0784 VA: 0x35F0784
	public void Bind(BoxCollider bindBoxCollider, bool isCircle, string hintTxt, bool noHint = false) { }

	[IDTag(1)]
	// RVA: 0x35F091C Offset: 0x35F091C VA: 0x35F091C
	public void Bind(BoxCollider bindBoxCollider, string hintTxt) { }

	// RVA: 0x35F0A3C Offset: 0x35F0A3C VA: 0x35F0A3C
	public void Show() { }

	// RVA: 0x35F0F78 Offset: 0x35F0F78 VA: 0x35F0F78
	public void ShowTip(float xGap = 80, float yGap = 50) { }

	// RVA: 0x35F11B4 Offset: 0x35F11B4 VA: 0x35F11B4 Slot: 40
	public override void Hide() { }

	// RVA: 0x35F0E38 Offset: 0x35F0E38 VA: 0x35F0E38
	public void HideTip() { }

	[IteratorStateMachine]
	// RVA: 0x35F10B4 Offset: 0x35F10B4 VA: 0x35F10B4
	private IEnumerator DoShowHint(Vector3 targetPos, float xGap, float yGap) { }

	// RVA: 0x35F124C Offset: 0x35F124C VA: 0x35F124C
	public void .ctor() { }

	// RVA: 0x35F12D4 Offset: 0x35F12D4 VA: 0x35F12D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35F12DC Offset: 0x35F12DC VA: 0x35F12DC
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DoShowHint>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21510
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudIngameHighLightTipController <>4__this; // 0x20
	public Vector3 targetPos; // 0x28
	public float xGap; // 0x34
	public float yGap; // 0x38
	private Transform <contentTr>5__2; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35F1220 Offset: 0x35F1220 VA: 0x35F1220
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35F12E4 Offset: 0x35F12E4 VA: 0x35F12E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35F12E8 Offset: 0x35F12E8 VA: 0x35F12E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x35F1594 Offset: 0x35F1594 VA: 0x35F1594 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35F159C Offset: 0x35F159C VA: 0x35F159C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35F15DC Offset: 0x35F15DC VA: 0x35F15DC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
