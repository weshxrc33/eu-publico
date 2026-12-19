// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMutiTipsController : UIBaseController // TypeDefIndex: 21703
{

	// Fields
	private UIHudMutiTipsView m_View; // 0xB0
	private Vector3 m_BasePos; // 0xB8
	private Vector3 m_CurrentPos; // 0xC4
	private Vector3 m_Offset; // 0xD0
	private float m_ClipLength; // 0xDC
	private Animation m_Anim; // 0xE0
	private TweenPosition m_ParentTP; // 0xE8
	private float m_HoldOnTime; // 0xF0
	private InGameMutiTipsManager m_Manager; // 0xF8
	private int m_Pos; // 0x100

	// Methods

	// RVA: 0x372368C Offset: 0x372368C VA: 0x372368C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3723740 Offset: 0x3723740 VA: 0x3723740 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37239A0 Offset: 0x37239A0 VA: 0x37239A0
	public void Init(InGameMutiTipsManager manager) { }

	// RVA: 0x3723A08 Offset: 0x3723A08 VA: 0x3723A08
	public void MoveUp(int pos) { }

	// RVA: 0x3723B2C Offset: 0x3723B2C VA: 0x3723B2C
	public void SetDepth(int depth) { }

	// RVA: 0x3723BA0 Offset: 0x3723BA0 VA: 0x3723BA0
	public void ShowTips(string tips, float duration, int color) { }

	[IteratorStateMachine]
	// RVA: 0x3723D80 Offset: 0x3723D80 VA: 0x3723D80
	public IEnumerator OnFinished() { }

	[IteratorStateMachine]
	// RVA: 0x3723CD8 Offset: 0x3723CD8 VA: 0x3723CD8
	public IEnumerator HoldOnAnim() { }

	// RVA: 0x3723E80 Offset: 0x3723E80 VA: 0x3723E80 Slot: 40
	public override void Hide() { }

	// RVA: 0x3723F00 Offset: 0x3723F00 VA: 0x3723F00
	public void .ctor() { }

	// RVA: 0x3723F88 Offset: 0x3723F88 VA: 0x3723F88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3723F90 Offset: 0x3723F90 VA: 0x3723F90
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HoldOnAnim>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21701
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMutiTipsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3723E54 Offset: 0x3723E54 VA: 0x3723E54
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3723F98 Offset: 0x3723F98 VA: 0x3723F98 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3723F9C Offset: 0x3723F9C VA: 0x3723F9C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x372416C Offset: 0x372416C VA: 0x372416C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3724174 Offset: 0x3724174 VA: 0x3724174 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x37241B4 Offset: 0x37241B4 VA: 0x37241B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnFinished>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21702
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMutiTipsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3723E28 Offset: 0x3723E28 VA: 0x3723E28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x37241BC Offset: 0x37241BC VA: 0x37241BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x37241C0 Offset: 0x37241C0 VA: 0x37241C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x37243F8 Offset: 0x37243F8 VA: 0x37243F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3724400 Offset: 0x3724400 VA: 0x3724400 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3724440 Offset: 0x3724440 VA: 0x3724440 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
