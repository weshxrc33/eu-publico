// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIFlagBattleGameScene : UITeamModeBaseGameScene // TypeDefIndex: 27649
{

	// Fields
	private Dictionary<uint, UIHudEnergyStoneBoxMarkController> m_EnergyStoneBoxMarks; // 0x1180
	private List<UIHudEnergyStoneBoxMarkController> m_CacheEnergyStoneBoxList; // 0x1188
	private Dictionary<HMGPJFPFGNN, UIHudEnergyStoneMarkController> m_EnergyStoneMarks; // 0x1190
	private UIHudChokePointBuffDurationController m_ChokePointBuffDurationCtrl; // 0x1198
	private UIHudGameShowInfoController m_ShowInfoStyle; // 0x11A0
	private uint m_TutorialDelayCallID; // 0x11A8

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4EC0FB0 Offset: 0x4EC0FB0 VA: 0x4EC0FB0 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4EC108C Offset: 0x4EC108C VA: 0x4EC108C Slot: 26
	protected override void ChangeUIFromWaitingToBattleInternal() { }

	// RVA: 0x4EC1400 Offset: 0x4EC1400 VA: 0x4EC1400 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EC1934 Offset: 0x4EC1934 VA: 0x4EC1934 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EC1EA4 Offset: 0x4EC1EA4 VA: 0x4EC1EA4
	private void OnShowInfoStyle(UiFlagbattleShowinfostyleContext ctx) { }

	// RVA: 0x4EC1FA4 Offset: 0x4EC1FA4 VA: 0x4EC1FA4
	private void ShowControlLeaderboard() { }

	// RVA: 0x4EC2090 Offset: 0x4EC2090 VA: 0x4EC2090
	private void OnEnergyStoneBoxStateChange(UiEnergystoneboxStateChangeContext param) { }

	// RVA: 0x4EC2528 Offset: 0x4EC2528 VA: 0x4EC2528
	private void OnPlayerOwnEnergyStoneStateChange(uint id) { }

	// RVA: 0x4EC2858 Offset: 0x4EC2858 VA: 0x4EC2858
	private void OnLocalPlayerRevive() { }

	// RVA: 0x4EC291C Offset: 0x4EC291C VA: 0x4EC291C
	private void OnPlayerDie(Player ctx) { }

	// RVA: 0x4EC2A84 Offset: 0x4EC2A84 VA: 0x4EC2A84
	private void OnChokePointBuffCreate(float lifeTime, float duration) { }

	// RVA: 0x4EC2BE8 Offset: 0x4EC2BE8 VA: 0x4EC2BE8
	private void OnChokePointBuffEnd() { }

	// RVA: 0x4EC2CC0 Offset: 0x4EC2CC0 VA: 0x4EC2CC0
	private void OnIntroInfoDone() { }

	// RVA: 0x4EC3038 Offset: 0x4EC3038 VA: 0x4EC3038 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4EC3100 Offset: 0x4EC3100 VA: 0x4EC3100
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4EC3240 Offset: 0x4EC3240 VA: 0x4EC3240
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	// RVA: 0x4EC3248 Offset: 0x4EC3248 VA: 0x4EC3248
	private void <OnIntroInfoDone>b__18_0() { }

	// RVA: 0x4EC32F4 Offset: 0x4EC32F4 VA: 0x4EC32F4
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4EC32FC Offset: 0x4EC32FC VA: 0x4EC32FC
	public void <>iFixBaseProxy_ChangeUIFromWaitingToBattleInternal() { }

	// RVA: 0x4EC3304 Offset: 0x4EC3304 VA: 0x4EC3304
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EC330C Offset: 0x4EC330C VA: 0x4EC330C
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EC3314 Offset: 0x4EC3314 VA: 0x4EC3314
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27648
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFlagBattleGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EC1060 Offset: 0x4EC1060 VA: 0x4EC1060
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EC331C Offset: 0x4EC331C VA: 0x4EC331C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EC3320 Offset: 0x4EC3320 VA: 0x4EC3320 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EC36CC Offset: 0x4EC36CC VA: 0x4EC36CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EC36D4 Offset: 0x4EC36D4 VA: 0x4EC36D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EC3714 Offset: 0x4EC3714 VA: 0x4EC3714 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
