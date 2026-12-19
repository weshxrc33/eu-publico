// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudInfiniteAirDropInfoController : UIBaseController // TypeDefIndex: 21504
{

	// Fields
	private const uint VISIBILITY_STATE_DETECTIVE_SCAN_WARNING = 67108864;
	private UIHudInfiniteAirDropInfoView m_View; // 0xB0
	private bool m_PlayerIn; // 0xB8
	private int m_currTime; // 0xBC
	private uint m_BindId; // 0xC0
	private InteractiveState m_CurrentState; // 0xC4
	private int m_CurrentStep; // 0xC8

	// Methods

	// RVA: 0x35E40F8 Offset: 0x35E40F8 VA: 0x35E40F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x35E41A4 Offset: 0x35E41A4 VA: 0x35E41A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35E49B8 Offset: 0x35E49B8 VA: 0x35E49B8
	private void OnDetectiveScanWarningStateChanged(bool showing) { }

	// RVA: 0x35E4A2C Offset: 0x35E4A2C VA: 0x35E4A2C
	private void OnLeftDropChanged(UiHudInfiniteairdropInteractDropChangedLeftContext ctx) { }

	// RVA: 0x35E4FF8 Offset: 0x35E4FF8 VA: 0x35E4FF8
	private void OnMiddleDropChanged(UiHudInfiniteairdropInteractDropChangedMiddleContext ctx) { }

	// RVA: 0x35E5234 Offset: 0x35E5234 VA: 0x35E5234
	private void OnRightDropChanged(UiHudInfiniteairdropInteractDropChangedRightContext ctx) { }

	[IteratorStateMachine]
	// RVA: 0x35E4D4C Offset: 0x35E4D4C VA: 0x35E4D4C
	private IEnumerator PlayDropEffect(UISprite dropIcon, GameObject lockObj, GameObject vfxObj, GameObject refreshObj, int dropId) { }

	// RVA: 0x35E4E8C Offset: 0x35E4E8C VA: 0x35E4E8C
	private void SetDropIcon(UISprite dropIcon, int DropId) { }

	// RVA: 0x35E4BDC Offset: 0x35E4BDC VA: 0x35E4BDC
	private void PlayGetDropTip(int dropId) { }

	[IteratorStateMachine]
	// RVA: 0x35E5410 Offset: 0x35E5410 VA: 0x35E5410
	private IEnumerator DoPlayTip() { }

	// RVA: 0x35E54EC Offset: 0x35E54EC VA: 0x35E54EC
	private void OnStepChanged(uint id, int step) { }

	[IteratorStateMachine]
	// RVA: 0x35E583C Offset: 0x35E583C VA: 0x35E583C
	private IEnumerator PlayStepChange() { }

	// RVA: 0x35E5608 Offset: 0x35E5608 VA: 0x35E5608
	private void ChangeStep(int step) { }

	// RVA: 0x35E5918 Offset: 0x35E5918 VA: 0x35E5918
	private void OnTimeChanged(uint id, int time) { }

	// RVA: 0x35E5678 Offset: 0x35E5678 VA: 0x35E5678
	private void SetTime(int time) { }

	// RVA: 0x35E59C4 Offset: 0x35E59C4 VA: 0x35E59C4
	private void OnPlayerActiveChanged(uint id, bool flag1) { }

	// RVA: 0x35E5A4C Offset: 0x35E5A4C VA: 0x35E5A4C
	private void OnPlayerCountChanged(uint id, int value) { }

	// RVA: 0x35E5AE8 Offset: 0x35E5AE8 VA: 0x35E5AE8
	private void PlayerCountChange(int value) { }

	// RVA: 0x35E5C7C Offset: 0x35E5C7C VA: 0x35E5C7C
	private void OnStateChanged(uint id, int stateValue) { }

	// RVA: 0x35E5D1C Offset: 0x35E5D1C VA: 0x35E5D1C
	private void OnVisibleChanged(GEvent param) { }

	// RVA: 0x35E6078 Offset: 0x35E6078 VA: 0x35E6078 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35E474C Offset: 0x35E474C VA: 0x35E474C
	private void ResetView() { }

	// RVA: 0x35E6258 Offset: 0x35E6258 VA: 0x35E6258 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35E62BC Offset: 0x35E62BC VA: 0x35E62BC
	public void .ctor() { }

	// RVA: 0x35E6344 Offset: 0x35E6344 VA: 0x35E6344
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35E634C Offset: 0x35E634C VA: 0x35E634C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x35E6354 Offset: 0x35E6354 VA: 0x35E6354
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DoPlayTip>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21501
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudInfiniteAirDropInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35E54C0 Offset: 0x35E54C0 VA: 0x35E54C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35E635C Offset: 0x35E635C VA: 0x35E635C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35E6360 Offset: 0x35E6360 VA: 0x35E6360 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x35E649C Offset: 0x35E649C VA: 0x35E649C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35E64A4 Offset: 0x35E64A4 VA: 0x35E64A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35E64E4 Offset: 0x35E64E4 VA: 0x35E64E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayDropEffect>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21502
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameObject lockObj; // 0x20
	public GameObject refreshObj; // 0x28
	public GameObject vfxObj; // 0x30
	public UIHudInfiniteAirDropInfoController <>4__this; // 0x38
	public UISprite dropIcon; // 0x40
	public int dropId; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35E53E4 Offset: 0x35E53E4 VA: 0x35E53E4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35E64EC Offset: 0x35E64EC VA: 0x35E64EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35E64F0 Offset: 0x35E64F0 VA: 0x35E64F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x35E66C4 Offset: 0x35E66C4 VA: 0x35E66C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35E66CC Offset: 0x35E66CC VA: 0x35E66CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35E670C Offset: 0x35E670C VA: 0x35E670C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayStepChange>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21503
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudInfiniteAirDropInfoController <>4__this; // 0x20
	private GameObject <stepEffect>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x35E58EC Offset: 0x35E58EC VA: 0x35E58EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x35E6714 Offset: 0x35E6714 VA: 0x35E6714 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x35E6718 Offset: 0x35E6718 VA: 0x35E6718 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x35E6898 Offset: 0x35E6898 VA: 0x35E6898 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x35E68A0 Offset: 0x35E68A0 VA: 0x35E68A0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x35E68E0 Offset: 0x35E68E0 VA: 0x35E68E0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
