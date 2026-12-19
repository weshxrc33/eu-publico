// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvopassTipController : UIPopupWindowController // TypeDefIndex: 20456
{

	// Fields
	private UIEvopassTipView m_View; // 0xF0
	private UIModelEvoPass m_ModelEvoPass; // 0xF8
	private UIRoot m_UIRoot; // 0x100
	private const float m_HeightSpace = 40;

	// Methods

	// RVA: 0x30A353C Offset: 0x30A353C VA: 0x30A353C
	public static ResourceID GetResourceID() { }

	// RVA: 0x30A35E8 Offset: 0x30A35E8 VA: 0x30A35E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30A393C Offset: 0x30A393C VA: 0x30A393C Slot: 14
	protected override void Awake() { }

	[IteratorStateMachine]
	// RVA: 0x30A39AC Offset: 0x30A39AC VA: 0x30A39AC
	private IEnumerator SetPosition(Vector3 itemPos) { }

	// RVA: 0x30A3AC0 Offset: 0x30A3AC0 VA: 0x30A3AC0
	public void SetContent(TipEnum type, Vector3 itemPos) { }

	// RVA: 0x30A3C38 Offset: 0x30A3C38 VA: 0x30A3C38
	private void OnEvopassLinkClick() { }

	// RVA: 0x30A3CF8 Offset: 0x30A3CF8 VA: 0x30A3CF8
	private void OnMaskClick() { }

	// RVA: 0x30A3D5C Offset: 0x30A3D5C VA: 0x30A3D5C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30A3DC0 Offset: 0x30A3DC0 VA: 0x30A3DC0
	public void .ctor() { }

	// RVA: 0x30A3DC8 Offset: 0x30A3DC8 VA: 0x30A3DC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30A3DD0 Offset: 0x30A3DD0 VA: 0x30A3DD0
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x30A3DD8 Offset: 0x30A3DD8 VA: 0x30A3DD8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20455
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIEvopassTipController <>4__this; // 0x20
	public Vector3 itemPos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x30A3A94 Offset: 0x30A3A94 VA: 0x30A3A94
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x30A3DE0 Offset: 0x30A3DE0 VA: 0x30A3DE0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x30A3DE4 Offset: 0x30A3DE4 VA: 0x30A3DE4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x30A3FE8 Offset: 0x30A3FE8 VA: 0x30A3FE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x30A3FF0 Offset: 0x30A3FF0 VA: 0x30A3FF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x30A4030 Offset: 0x30A4030 VA: 0x30A4030 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
