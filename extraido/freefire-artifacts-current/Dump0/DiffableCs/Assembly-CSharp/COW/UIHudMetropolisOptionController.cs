// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisOptionController : UIBaseController // TypeDefIndex: 17981
{

	// Fields
	private UIHudMetropolisOptionView m_View; // 0xB0
	private Dictionary<int, int> m_FactionCount; // 0xB8
	private bool m_NeedShowWeaponTutorial; // 0xC0
	private bool m_HasShowWeaponTutorial; // 0xC1
	private bool m_NeedShowVehicleTutorial; // 0xC2
	private bool m_HasShowVehicleTutorial; // 0xC3
	private Coroutine m_VehicleUnlockCoroutine; // 0xC8
	private Coroutine m_WeaponUnlockCoroutine; // 0xD0

	// Methods

	// RVA: 0x253AEC8 Offset: 0x253AEC8 VA: 0x253AEC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x253AF74 Offset: 0x253AF74 VA: 0x253AF74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x253B4B4 Offset: 0x253B4B4 VA: 0x253B4B4
	private void OnClickCallVehicleBtn() { }

	// RVA: 0x253B578 Offset: 0x253B578 VA: 0x253B578
	private void OnClickLeaderboardBtn() { }

	// RVA: 0x253B638 Offset: 0x253B638 VA: 0x253B638 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x253B6E8 Offset: 0x253B6E8 VA: 0x253B6E8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x253BF00 Offset: 0x253BF00 VA: 0x253BF00
	private void OnClickCallWeaponBtn() { }

	// RVA: 0x253BFC4 Offset: 0x253BFC4 VA: 0x253BFC4
	private void OnAddCoin(int delta) { }

	// RVA: 0x253C034 Offset: 0x253C034 VA: 0x253C034
	private void OnLocalPlayerFactionChange(int value) { }

	// RVA: 0x253C2EC Offset: 0x253C2EC VA: 0x253C2EC
	private void OnAddLocalPlayer() { }

	// RVA: 0x253C34C Offset: 0x253C34C VA: 0x253C34C
	private void OnFactionCountUpdate(UiMetropolisFactionCountUpdateContext ctx) { }

	// RVA: 0x253C404 Offset: 0x253C404 VA: 0x253C404
	private void OnHypeLevelChange(uint playerId) { }

	// RVA: 0x253C09C Offset: 0x253C09C VA: 0x253C09C
	private void RefreshFactionInfo() { }

	// RVA: 0x253B928 Offset: 0x253B928 VA: 0x253B928
	public void ShowOpenWeaponStoreTutorial() { }

	// RVA: 0x253BC14 Offset: 0x253BC14 VA: 0x253BC14
	public void ShowOpenVehicleStoreTutorial() { }

	[IteratorStateMachine]
	// RVA: 0x253C5F4 Offset: 0x253C5F4 VA: 0x253C5F4
	private IEnumerator WaitVehicleUnlockAnimation() { }

	// RVA: 0x253B7F0 Offset: 0x253B7F0 VA: 0x253B7F0
	private void StopVehicleUnlockAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x253C544 Offset: 0x253C544 VA: 0x253C544
	private IEnumerator WaitWeaponUnlockAnimation() { }

	// RVA: 0x253B88C Offset: 0x253B88C VA: 0x253B88C
	private void StopWeaponUnlockAnimation() { }

	// RVA: 0x253C6FC Offset: 0x253C6FC VA: 0x253C6FC
	public void .ctor() { }

	// RVA: 0x253C7B4 Offset: 0x253C7B4 VA: 0x253C7B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x253C7BC Offset: 0x253C7BC VA: 0x253C7BC
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }

	// RVA: 0x253C7C4 Offset: 0x253C7C4 VA: 0x253C7C4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitVehicleUnlockAnimation>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17979
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMetropolisOptionController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x253C6A4 Offset: 0x253C6A4 VA: 0x253C6A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x253C7CC Offset: 0x253C7CC VA: 0x253C7CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x253C7D0 Offset: 0x253C7D0 VA: 0x253C7D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x253C89C Offset: 0x253C89C VA: 0x253C89C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x253C8A4 Offset: 0x253C8A4 VA: 0x253C8A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x253C8E4 Offset: 0x253C8E4 VA: 0x253C8E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitWeaponUnlockAnimation>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17980
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMetropolisOptionController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x253C6D0 Offset: 0x253C6D0 VA: 0x253C6D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x253C8EC Offset: 0x253C8EC VA: 0x253C8EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x253C8F0 Offset: 0x253C8F0 VA: 0x253C8F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x253C9BC Offset: 0x253C9BC VA: 0x253C9BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x253C9C4 Offset: 0x253C9C4 VA: 0x253C9C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x253CA04 Offset: 0x253CA04 VA: 0x253CA04 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
