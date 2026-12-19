// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonTweenTipsController : UIBaseController // TypeDefIndex: 19354
{

	// Fields
	private UICommonTweenTipsView m_View; // 0xB0
	private Vector3 m_BasePos; // 0xB8
	private Vector3 m_CurrentPos; // 0xC4
	private Vector3 m_Offset; // 0xD0
	private float m_ClipLength; // 0xDC
	private Animation m_Anim; // 0xE0
	private TweenPosition m_ParentTP; // 0xE8
	private float m_HoldOnTime; // 0xF0

	// Methods

	// RVA: 0x2B8569C Offset: 0x2B8569C VA: 0x2B8569C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B85748 Offset: 0x2B85748 VA: 0x2B85748 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B84800 Offset: 0x2B84800 VA: 0x2B84800
	public void MoveUp() { }

	// RVA: 0x2B848AC Offset: 0x2B848AC VA: 0x2B848AC
	public void SetDepth(int depth) { }

	[IDTag(0)]
	// RVA: 0x2B84CA0 Offset: 0x2B84CA0 VA: 0x2B84CA0
	public void ShowTips(string tips, float holdOnTime = 0, string broadcastKey) { }

	[IDTag(2)]
	// RVA: 0x2B85018 Offset: 0x2B85018 VA: 0x2B85018
	public void ShowTips(BaseItemInfo itemInfo) { }

	[IDTag(1)]
	// RVA: 0x2B85AB4 Offset: 0x2B85AB4 VA: 0x2B85AB4
	public void ShowTips(ResourceID resId, uint cnt) { }

	[IDTag(3)]
	// RVA: 0x2B85294 Offset: 0x2B85294 VA: 0x2B85294
	public void ShowTips(string text, List<ResourceID> iconResList) { }

	[IteratorStateMachine]
	// RVA: 0x2B85FBC Offset: 0x2B85FBC VA: 0x2B85FBC
	public IEnumerator OnFinished() { }

	[IteratorStateMachine]
	// RVA: 0x2B85A0C Offset: 0x2B85A0C VA: 0x2B85A0C
	public IEnumerator HoldOnAnim() { }

	// RVA: 0x2B860C4 Offset: 0x2B860C4 VA: 0x2B860C4 Slot: 40
	public override void Hide() { }

	// RVA: 0x2B86144 Offset: 0x2B86144 VA: 0x2B86144
	public void .ctor() { }

	// RVA: 0x2B861CC Offset: 0x2B861CC VA: 0x2B861CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B861D4 Offset: 0x2B861D4 VA: 0x2B861D4
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 19351
{

	// Fields
	public UICommonTweenTipsController <>4__this; // 0x10
	public uint cnt; // 0x18

	// Methods

	// RVA: 0x2B85FB4 Offset: 0x2B85FB4 VA: 0x2B85FB4
	public void .ctor() { }

	// RVA: 0x2B861DC Offset: 0x2B861DC VA: 0x2B861DC
	internal void <ShowTips>b__0(bool downloadResult, string spriteResult, bool haspengding) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HoldOnAnim>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19352
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICommonTweenTipsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B86098 Offset: 0x2B86098 VA: 0x2B86098
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B8643C Offset: 0x2B8643C VA: 0x2B8643C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B86440 Offset: 0x2B86440 VA: 0x2B86440 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B8658C Offset: 0x2B8658C VA: 0x2B8658C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B86594 Offset: 0x2B86594 VA: 0x2B86594 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B865D4 Offset: 0x2B865D4 VA: 0x2B865D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnFinished>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19353
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICommonTweenTipsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B8606C Offset: 0x2B8606C VA: 0x2B8606C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B865DC Offset: 0x2B865DC VA: 0x2B865DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B865E0 Offset: 0x2B865E0 VA: 0x2B865E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B867D8 Offset: 0x2B867D8 VA: 0x2B867D8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B867E0 Offset: 0x2B867E0 VA: 0x2B867E0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B86820 Offset: 0x2B86820 VA: 0x2B86820 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
