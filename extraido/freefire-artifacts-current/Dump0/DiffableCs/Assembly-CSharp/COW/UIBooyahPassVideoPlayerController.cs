// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBooyahPassVideoPlayerController : UINavigationController // TypeDefIndex: 16043
{

	// Fields
	private RenderTexture renderTexture; // 0x128
	private UIBooyahPassVideoView m_View; // 0x130
	private UIModelBooyahPass m_ModelBooyahPass; // 0x138
	private ulong m_AccountID; // 0x140

	// Methods

	// RVA: 0x1BEC79C Offset: 0x1BEC79C VA: 0x1BEC79C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BEC840 Offset: 0x1BEC840 VA: 0x1BEC840 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BECBA8 Offset: 0x1BECBA8 VA: 0x1BECBA8
	private void OnVideoMaskBtnClick() { }

	// RVA: 0x1BECC38 Offset: 0x1BECC38 VA: 0x1BECC38
	private void OnVideoSkipBtnClick() { }

	// RVA: 0x1BED068 Offset: 0x1BED068 VA: 0x1BED068
	private void Update() { }

	// RVA: 0x1BECD00 Offset: 0x1BECD00 VA: 0x1BECD00
	public void OnPauseVideo(bool paused) { }

	// RVA: 0x1BED1E4 Offset: 0x1BED1E4 VA: 0x1BED1E4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1BED324 Offset: 0x1BED324 VA: 0x1BED324 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1BED750 Offset: 0x1BED750 VA: 0x1BED750
	private void OnApplicationQuit() { }

	// RVA: 0x1BED938 Offset: 0x1BED938 VA: 0x1BED938
	public void StartPlay() { }

	// RVA: 0x1BEDB14 Offset: 0x1BEDB14 VA: 0x1BEDB14
	public void SetupRenderer() { }

	// RVA: 0x1BEDE20 Offset: 0x1BEDE20 VA: 0x1BEDE20
	public bool IsPrePareSuccess() { }

	// RVA: 0x1BECE1C Offset: 0x1BECE1C VA: 0x1BECE1C
	private void CloseCallBack() { }

	[IteratorStateMachine]
	// RVA: 0x1BED27C Offset: 0x1BED27C VA: 0x1BED27C
	private IEnumerator LoadAndPrepare() { }

	// RVA: 0x1BEDFB8 Offset: 0x1BEDFB8 VA: 0x1BEDFB8
	public void .ctor() { }

	// RVA: 0x1BEE040 Offset: 0x1BEE040 VA: 0x1BEE040
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BEE048 Offset: 0x1BEE048 VA: 0x1BEE048
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1BEE050 Offset: 0x1BEE050 VA: 0x1BEE050
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadAndPrepare>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16042
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBooyahPassVideoPlayerController <>4__this; // 0x20
	private VideoClip <clip>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BEDF8C Offset: 0x1BEDF8C VA: 0x1BEDF8C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BEE058 Offset: 0x1BEE058 VA: 0x1BEE058 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BEE05C Offset: 0x1BEE05C VA: 0x1BEE05C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BEE7AC Offset: 0x1BEE7AC VA: 0x1BEE7AC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BEE7B4 Offset: 0x1BEE7B4 VA: 0x1BEE7B4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BEE7F4 Offset: 0x1BEE7F4 VA: 0x1BEE7F4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
