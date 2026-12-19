// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHippoCrisisTutorialGameScene : UIWeRunGameScene // TypeDefIndex: 27688
{

	// Fields
	private FDCCCNCBBIP m_CurPhase; // 0x1198
	private UIHudHippoCrisisTutorialOpeningController m_OpeningController; // 0x11A0
	private UIHudTutorialMainTaskGuideController m_BannerGuideController; // 0x11A8

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4EEF89C Offset: 0x4EEF89C VA: 0x4EEF89C Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4EEF978 Offset: 0x4EEF978 VA: 0x4EEF978 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EEFB74 Offset: 0x4EEFB74 VA: 0x4EEFB74 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EEFD70 Offset: 0x4EEFD70 VA: 0x4EEFD70
	private void OnSearchBox() { }

	// RVA: 0x4EEFED4 Offset: 0x4EEFED4 VA: 0x4EEFED4
	private void OnGamePhaseChanged(uint id) { }

	// RVA: 0x4EF0048 Offset: 0x4EF0048 VA: 0x4EF0048
	private void OnGuidePhaseChanged() { }

	// RVA: 0x4EF014C Offset: 0x4EF014C VA: 0x4EF014C
	public UIHudTutorialMainTaskGuideController GetBannerGuideCtrl() { }

	// RVA: 0x4EEFDD0 Offset: 0x4EEFDD0 VA: 0x4EEFDD0
	private void StartSearchBoxGuide() { }

	// RVA: 0x4EF033C Offset: 0x4EF033C VA: 0x4EF033C
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4EF0344 Offset: 0x4EF0344 VA: 0x4EF0344
	private IEnumerator <>n__0() { }

	// RVA: 0x4EF034C Offset: 0x4EF034C VA: 0x4EF034C
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4EF0354 Offset: 0x4EF0354 VA: 0x4EF0354
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EF035C Offset: 0x4EF035C VA: 0x4EF035C
	public void <>iFixBaseProxy_OnDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__3 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27687
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHippoCrisisTutorialGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EEF94C Offset: 0x4EEF94C VA: 0x4EEF94C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EF0364 Offset: 0x4EF0364 VA: 0x4EF0364 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EF0368 Offset: 0x4EF0368 VA: 0x4EF0368 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EF0650 Offset: 0x4EF0650 VA: 0x4EF0650 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EF0658 Offset: 0x4EF0658 VA: 0x4EF0658 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EF0698 Offset: 0x4EF0698 VA: 0x4EF0698 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
