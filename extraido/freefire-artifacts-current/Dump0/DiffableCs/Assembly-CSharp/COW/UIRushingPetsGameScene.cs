// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIRushingPetsGameScene : UIInGameScene // TypeDefIndex: 27728
{

	// Fields
	public const uint VISIBILITY_STATE_EnabelDash = 268435456;
	protected PKMHEDHEFEB m_CurPhaseType; // 0x1160
	protected UIHUDRushingPetsLevelEndShowController m_CurLevelEndShowCtrl; // 0x1168
	protected UIHudSpeedupAreaController m_RushingSpeedUI; // 0x1170
	protected UIHUDRushingPetsJumpController m_RushingJumpUI; // 0x1178
	protected UIHudMovingJoystickController m_RushingPetsMoveUI; // 0x1180

	// Methods

	// RVA: 0x4F0F98C Offset: 0x4F0F98C VA: 0x4F0F98C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F0FB9C Offset: 0x4F0FB9C VA: 0x4F0FB9C Slot: 13
	protected override void OnDestory() { }

	[IteratorStateMachine]
	// RVA: 0x4F0FDAC Offset: 0x4F0FDAC VA: 0x4F0FDAC Slot: 25
	public override IEnumerator OpenHud() { }

	[IteratorStateMachine]
	// RVA: 0x4F0FE88 Offset: 0x4F0FE88 VA: 0x4F0FE88 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F0FF64 Offset: 0x4F0FF64 VA: 0x4F0FF64 Slot: 55
	protected override bool IsNeedDirectionRuler() { }

	// RVA: 0x4F0FFC0 Offset: 0x4F0FFC0 VA: 0x4F0FFC0 Slot: 72
	public override ResourceID GetIntroInfoUIResID() { }

	// RVA: 0x4F10074 Offset: 0x4F10074 VA: 0x4F10074 Slot: 89
	public virtual void OpenSpeedUpHUD() { }

	// RVA: 0x4F10224 Offset: 0x4F10224 VA: 0x4F10224 Slot: 90
	public virtual void OpenJumpBtn() { }

	// RVA: 0x4F103BC Offset: 0x4F103BC VA: 0x4F103BC
	protected void OpenCountDownTip() { }

	// RVA: 0x4F104E0 Offset: 0x4F104E0 VA: 0x4F104E0 Slot: 91
	public virtual void OpenMatchResult() { }

	// RVA: 0x4F10680 Offset: 0x4F10680 VA: 0x4F10680 Slot: 92
	public virtual void OpenLevelEndShowUI(JEIINENILOF msg) { }

	// RVA: 0x4F10AF0 Offset: 0x4F10AF0 VA: 0x4F10AF0 Slot: 93
	protected virtual void OpenMatchInfo() { }

	// RVA: 0x4F10C14 Offset: 0x4F10C14 VA: 0x4F10C14 Slot: 94
	protected virtual void OpenMoveJoyStick() { }

	// RVA: 0x4F10904 Offset: 0x4F10904 VA: 0x4F10904
	protected void ShowMovementUI(bool isShow) { }

	// RVA: 0x4F10DAC Offset: 0x4F10DAC VA: 0x4F10DAC Slot: 95
	protected virtual void OnNewPhase(uint id) { }

	// RVA: 0x4F110C0 Offset: 0x4F110C0 VA: 0x4F110C0
	protected void OnPhaseEndTimeCome(float value) { }

	// RVA: 0x4F11130 Offset: 0x4F11130 VA: 0x4F11130 Slot: 96
	protected virtual void OpenIntroInfo() { }

	// RVA: 0x4F11240 Offset: 0x4F11240 VA: 0x4F11240
	public void OnIntroInfoDone() { }

	// RVA: 0x4F112C0 Offset: 0x4F112C0 VA: 0x4F112C0 Slot: 37
	protected override void OnHudSettingChanged() { }

	// RVA: 0x4F1131C Offset: 0x4F1131C VA: 0x4F1131C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4F113A4 Offset: 0x4F113A4 VA: 0x4F113A4
	private void <OpenIntroInfo>b__22_0() { }

	// RVA: 0x4F11534 Offset: 0x4F11534 VA: 0x4F11534
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F1153C Offset: 0x4F1153C VA: 0x4F1153C
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F11544 Offset: 0x4F11544 VA: 0x4F11544
	public IEnumerator <>iFixBaseProxy_OpenHud() { }

	// RVA: 0x4F1154C Offset: 0x4F1154C VA: 0x4F1154C
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F11554 Offset: 0x4F11554 VA: 0x4F11554
	public bool <>iFixBaseProxy_IsNeedDirectionRuler() { }

	// RVA: 0x4F1155C Offset: 0x4F1155C VA: 0x4F1155C
	public ResourceID <>iFixBaseProxy_GetIntroInfoUIResID() { }

	// RVA: 0x4F11564 Offset: 0x4F11564 VA: 0x4F11564
	public void <>iFixBaseProxy_OnHudSettingChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27726
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRushingPetsGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F0FF38 Offset: 0x4F0FF38 VA: 0x4F0FF38
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F1156C Offset: 0x4F1156C VA: 0x4F1156C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F11570 Offset: 0x4F11570 VA: 0x4F11570 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F117C4 Offset: 0x4F117C4 VA: 0x4F117C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F117CC Offset: 0x4F117CC VA: 0x4F117CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F1180C Offset: 0x4F1180C VA: 0x4F1180C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27727
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRushingPetsGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F0FE5C Offset: 0x4F0FE5C VA: 0x4F0FE5C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F11814 Offset: 0x4F11814 VA: 0x4F11814 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F11818 Offset: 0x4F11818 VA: 0x4F11818 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F119A4 Offset: 0x4F119A4 VA: 0x4F119A4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F119AC Offset: 0x4F119AC VA: 0x4F119AC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F119EC Offset: 0x4F119EC VA: 0x4F119EC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
