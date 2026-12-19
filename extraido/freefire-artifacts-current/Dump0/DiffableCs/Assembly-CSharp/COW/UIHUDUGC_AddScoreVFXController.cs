// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_AddScoreVFXController : UIHUDUGC_InternalHudController // TypeDefIndex: 22209
{

	// Fields
	private UIHUDUGC_AddScoreVFXView m_View; // 0xC8
	private UGCAddScoreVFXHudRepItem m_ViewData; // 0xD0
	private GameObject m_VFX; // 0xD8

	// Methods

	// RVA: 0x39B6F9C Offset: 0x39B6F9C VA: 0x39B6F9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x39B7048 Offset: 0x39B7048 VA: 0x39B7048 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39B71E4 Offset: 0x39B71E4 VA: 0x39B71E4 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x39B7378 Offset: 0x39B7378 VA: 0x39B7378 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39B73F8 Offset: 0x39B73F8 VA: 0x39B73F8 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x39B751C Offset: 0x39B751C VA: 0x39B751C
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x39B75A8 Offset: 0x39B75A8 VA: 0x39B75A8
	private void OnScoreNumChanged(int cur) { }

	[IteratorStateMachine]
	// RVA: 0x39B79E8 Offset: 0x39B79E8 VA: 0x39B79E8
	private IEnumerator ShowVfxArc() { }

	[IteratorStateMachine]
	// RVA: 0x39B7A98 Offset: 0x39B7A98 VA: 0x39B7A98
	private IEnumerator HideScores() { }

	// RVA: 0x39B7BA0 Offset: 0x39B7BA0 VA: 0x39B7BA0
	public void .ctor() { }

	// RVA: 0x39B7BA8 Offset: 0x39B7BA8 VA: 0x39B7BA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39B7BB0 Offset: 0x39B7BB0 VA: 0x39B7BB0
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x39B7BB8 Offset: 0x39B7BB8 VA: 0x39B7BB8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x39B7BC0 Offset: 0x39B7BC0 VA: 0x39B7BC0
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HideScores>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22207
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDUGC_AddScoreVFXController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x39B7B74 Offset: 0x39B7B74 VA: 0x39B7B74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39B7BC8 Offset: 0x39B7BC8 VA: 0x39B7BC8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39B7BCC Offset: 0x39B7BCC VA: 0x39B7BCC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39B7CC4 Offset: 0x39B7CC4 VA: 0x39B7CC4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39B7CCC Offset: 0x39B7CCC VA: 0x39B7CCC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x39B7D0C Offset: 0x39B7D0C VA: 0x39B7D0C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowVfxArc>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22208
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDUGC_AddScoreVFXController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x39B7B48 Offset: 0x39B7B48 VA: 0x39B7B48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x39B7D14 Offset: 0x39B7D14 VA: 0x39B7D14 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x39B7D18 Offset: 0x39B7D18 VA: 0x39B7D18 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x39B7E24 Offset: 0x39B7E24 VA: 0x39B7E24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x39B7E2C Offset: 0x39B7E2C VA: 0x39B7E2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x39B7E6C Offset: 0x39B7E6C VA: 0x39B7E6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
