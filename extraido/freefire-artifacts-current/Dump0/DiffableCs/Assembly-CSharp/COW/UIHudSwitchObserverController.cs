// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSwitchObserverController : UIBaseController // TypeDefIndex: 22103
{

	// Fields
	private UIHudSwitchObserverView m_View; // 0xB0
	private Coroutine m_ReviveTips; // 0xB8

	// Methods

	// RVA: 0x3926DFC Offset: 0x3926DFC VA: 0x3926DFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3926EA8 Offset: 0x3926EA8 VA: 0x3926EA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3927618 Offset: 0x3927618 VA: 0x3927618 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3927854 Offset: 0x3927854 VA: 0x3927854
	private void RefreshSwitchSprite() { }

	// RVA: 0x3927BC0 Offset: 0x3927BC0 VA: 0x3927BC0
	private void OnSwitchPrevBtnClick() { }

	// RVA: 0x392744C Offset: 0x392744C VA: 0x392744C
	private void ShowReviveTips() { }

	// RVA: 0x3927E20 Offset: 0x3927E20 VA: 0x3927E20
	private void ShowNormalReviveTips() { }

	[IteratorStateMachine]
	// RVA: 0x3928158 Offset: 0x3928158 VA: 0x3928158
	private IEnumerator RefreshReviveTipsEffect() { }

	// RVA: 0x3928234 Offset: 0x3928234 VA: 0x3928234
	private void OnSwitchNextBtnClick() { }

	// RVA: 0x3928494 Offset: 0x3928494 VA: 0x3928494
	private void RefreshSpeceatorTipsKey() { }

	// RVA: 0x392852C Offset: 0x392852C VA: 0x392852C
	private void OnObserverInfoListVisibleChanged(bool flag) { }

	// RVA: 0x3928634 Offset: 0x3928634 VA: 0x3928634
	private void OnAdminAbusePanelVisibleChanged(bool visible) { }

	// RVA: 0x3928598 Offset: 0x3928598 VA: 0x3928598
	private void RefreshObserverInfoListVisibility(bool visible) { }

	// RVA: 0x39286C8 Offset: 0x39286C8 VA: 0x39286C8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3928768 Offset: 0x3928768 VA: 0x3928768
	public void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x3928850 Offset: 0x3928850 VA: 0x3928850
	private void OnQuitRevive(uint id) { }

	// RVA: 0x3927A10 Offset: 0x3927A10 VA: 0x3927A10
	private bool CanSwitch() { }

	// RVA: 0x3928970 Offset: 0x3928970 VA: 0x3928970
	public void ChangeLocalPosition(Vector3 pos) { }

	// RVA: 0x3928B84 Offset: 0x3928B84 VA: 0x3928B84
	public void .ctor() { }

	// RVA: 0x3928C0C Offset: 0x3928C0C VA: 0x3928C0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3928C14 Offset: 0x3928C14 VA: 0x3928C14
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3928C1C Offset: 0x3928C1C VA: 0x3928C1C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshReviveTipsEffect>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22102
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSwitchObserverController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3928208 Offset: 0x3928208 VA: 0x3928208
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3928C24 Offset: 0x3928C24 VA: 0x3928C24 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3928C28 Offset: 0x3928C28 VA: 0x3928C28 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3928EC0 Offset: 0x3928EC0 VA: 0x3928EC0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3928EC8 Offset: 0x3928EC8 VA: 0x3928EC8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3928F08 Offset: 0x3928F08 VA: 0x3928F08 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
