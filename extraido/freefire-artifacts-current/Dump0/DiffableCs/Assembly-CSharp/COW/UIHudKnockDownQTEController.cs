// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudKnockDownQTEController : UIBaseController // TypeDefIndex: 16759
{

	// Fields
	private UIHudKnockDownQTEView m_View; // 0xB0
	private bool IsPendingRequest; // 0xB8
	private bool IsPlayBreaking; // 0xB9
	private int ClickCnt; // 0xBC
	private List<uint> BuffEcaIdList; // 0xC0
	private float m_TotalTime; // 0xC8
	private float m_CurrentTime; // 0xCC
	private int m_MaxQteNum; // 0xD0
	private float m_QtePerTime; // 0xD4
	private VisualInstanceHolder m_AnimVFXForInHolder; // 0xD8
	private VisualInstanceHolder m_AnimVFXForClickHolder; // 0xE0
	private VisualInstanceHolder m_AnimVFXForBrokenHolder; // 0xE8
	private Coroutine m_Coroutine; // 0xF0

	// Methods

	// RVA: 0x1F24B60 Offset: 0x1F24B60 VA: 0x1F24B60
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F24C0C Offset: 0x1F24C0C VA: 0x1F24C0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F2519C Offset: 0x1F2519C VA: 0x1F2519C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1F24F14 Offset: 0x1F24F14 VA: 0x1F24F14
	private void AsyncInitAnimVFX() { }

	// RVA: 0x1F2526C Offset: 0x1F2526C VA: 0x1F2526C
	private void OnBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x1F25438 Offset: 0x1F25438 VA: 0x1F25438
	private IEnumerator HideClickVFX() { }

	// RVA: 0x1F25514 Offset: 0x1F25514 VA: 0x1F25514
	private void ReqestUnFreeze() { }

	// RVA: 0x1F25704 Offset: 0x1F25704 VA: 0x1F25704
	public void EnterFreezeView(List<uint> ecaList, Vector3 pos, float totalTime, float qteMaxNum, float qtePerTime) { }

	// RVA: 0x1F25988 Offset: 0x1F25988 VA: 0x1F25988
	private void FixedUpdate() { }

	// RVA: 0x1F25AB0 Offset: 0x1F25AB0 VA: 0x1F25AB0
	public void OnUnFreeze() { }

	[IteratorStateMachine]
	// RVA: 0x1F25B50 Offset: 0x1F25B50 VA: 0x1F25B50
	private IEnumerator PlayEffect() { }

	// RVA: 0x1F25C24 Offset: 0x1F25C24 VA: 0x1F25C24
	private void OnEventHide() { }

	// RVA: 0x1F25C98 Offset: 0x1F25C98 VA: 0x1F25C98
	private void OnMatchEndV() { }

	// RVA: 0x1F25D0C Offset: 0x1F25D0C VA: 0x1F25D0C
	public void .ctor() { }

	// RVA: 0x1F25D94 Offset: 0x1F25D94 VA: 0x1F25D94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F25D9C Offset: 0x1F25D9C VA: 0x1F25D9C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HideClickVFX>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16757
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudKnockDownQTEController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1F254E8 Offset: 0x1F254E8 VA: 0x1F254E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1F25DA4 Offset: 0x1F25DA4 VA: 0x1F25DA4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1F25DA8 Offset: 0x1F25DA8 VA: 0x1F25DA8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1F25EA0 Offset: 0x1F25EA0 VA: 0x1F25EA0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1F25EA8 Offset: 0x1F25EA8 VA: 0x1F25EA8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1F25EE8 Offset: 0x1F25EE8 VA: 0x1F25EE8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayEffect>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16758
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudKnockDownQTEController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1F25BF8 Offset: 0x1F25BF8 VA: 0x1F25BF8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1F25EF0 Offset: 0x1F25EF0 VA: 0x1F25EF0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1F25EF4 Offset: 0x1F25EF4 VA: 0x1F25EF4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1F2602C Offset: 0x1F2602C VA: 0x1F2602C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1F26034 Offset: 0x1F26034 VA: 0x1F26034 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1F26074 Offset: 0x1F26074 VA: 0x1F26074 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
