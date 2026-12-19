// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIGiantGameScene : UIInGameScene // TypeDefIndex: 27685
{

	// Fields
	private UIHudGiantMatchInfoController m_GiantMatchInfoCtrl; // 0x1160
	private UIHudEscortVehicleInfoController m_VehicleInfoCtrl; // 0x1168
	private UIHudEscortBossNameController m_EscortBossNameCtrl; // 0x1170
	private UIHudEscortVehicleProgressController m_VehicleProgressCtrl; // 0x1178
	private UIHudEscortMaskController m_MaskCtrl; // 0x1180
	private UIHudGameShowInfoController m_ShowInfoCtrl; // 0x1188
	private const string Attack_StartGameKey = "T_23_GG_ESCORT_TUTORIAL_ATTACK_DES";
	private const string Denfence_StartGameKey = "T_23_GG_ESCORT_TUTORIAL_DEFENCE_DES";
	private UIHudEscortEquipSetSelectionController m_EquipCtrl; // 0x1190
	private UIHudFeedZoneController m_FeedCtrl; // 0x1198
	private UIHudEscortTipsController m_EscortTipCtrl; // 0x11A0
	private uint m_DelayCallId; // 0x11A8
	private bool m_IntroShowed; // 0x11AC

	// Methods

	// RVA: 0x4EEC968 Offset: 0x4EEC968 VA: 0x4EEC968
	public bool JudgeOpenSelection() { }

	// RVA: 0x4EECA24 Offset: 0x4EECA24 VA: 0x4EECA24
	public void OpenEquipSetSelection() { }

	// RVA: 0x4EED0D4 Offset: 0x4EED0D4 VA: 0x4EED0D4
	public void OnCloseEquipSetSelection() { }

	[IteratorStateMachine]
	// RVA: 0x4EED1C0 Offset: 0x4EED1C0 VA: 0x4EED1C0 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4EED29C Offset: 0x4EED29C VA: 0x4EED29C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EED5D8 Offset: 0x4EED5D8 VA: 0x4EED5D8 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EED9C8 Offset: 0x4EED9C8 VA: 0x4EED9C8 Slot: 24
	protected override void OnMaskClosed() { }

	// RVA: 0x4EEDA34 Offset: 0x4EEDA34 VA: 0x4EEDA34
	public void OnEnterPregame() { }

	// RVA: 0x4EEDD70 Offset: 0x4EEDD70 VA: 0x4EEDD70 Slot: 43
	protected override void OnPlayerGodBegin(float godEndTime) { }

	// RVA: 0x4EEDFA0 Offset: 0x4EEDFA0 VA: 0x4EEDFA0
	public void OnIntroEnd() { }

	// RVA: 0x4EEE15C Offset: 0x4EEE15C VA: 0x4EEE15C
	private void OnShowEscortInfo(UiHudShowEscortInfoContext ctx) { }

	// RVA: 0x4EEE2C4 Offset: 0x4EEE2C4 VA: 0x4EEE2C4
	private void OnShowEscortMask() { }

	// RVA: 0x4EEE4F0 Offset: 0x4EEE4F0 VA: 0x4EEE4F0
	private void OnNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x4EEEC68 Offset: 0x4EEEC68 VA: 0x4EEEC68
	private void OnStartMatchEndShow() { }

	// RVA: 0x4EEECE0 Offset: 0x4EEECE0 VA: 0x4EEECE0 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4EEEDA8 Offset: 0x4EEEDA8 VA: 0x4EEEDA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4EEEE30 Offset: 0x4EEEE30 VA: 0x4EEEE30
	private void <OpenEquipSetSelection>b__14_0() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4EEEFE0 Offset: 0x4EEEFE0 VA: 0x4EEEFE0
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	// RVA: 0x4EEEFE8 Offset: 0x4EEEFE8 VA: 0x4EEEFE8
	private void <OnEnterPregame>b__20_0() { }

	// RVA: 0x4EEF0C4 Offset: 0x4EEF0C4 VA: 0x4EEF0C4
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4EEF0CC Offset: 0x4EEF0CC VA: 0x4EEF0CC
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EEF0D4 Offset: 0x4EEF0D4 VA: 0x4EEF0D4
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EEF0DC Offset: 0x4EEF0DC VA: 0x4EEF0DC
	public void <>iFixBaseProxy_OnMaskClosed() { }

	// RVA: 0x4EEF0E4 Offset: 0x4EEF0E4 VA: 0x4EEF0E4
	public void <>iFixBaseProxy_OnPlayerGodBegin(float P0) { }

	// RVA: 0x4EEF0EC Offset: 0x4EEF0EC VA: 0x4EEF0EC
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27684
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGiantGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EED270 Offset: 0x4EED270 VA: 0x4EED270
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EEF0F4 Offset: 0x4EEF0F4 VA: 0x4EEF0F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EEF0F8 Offset: 0x4EEF0F8 VA: 0x4EEF0F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EEF844 Offset: 0x4EEF844 VA: 0x4EEF844 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EEF84C Offset: 0x4EEF84C VA: 0x4EEF84C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EEF88C Offset: 0x4EEF88C VA: 0x4EEF88C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
