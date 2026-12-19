// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIVerticleViewGameScene : UIInGameScene // TypeDefIndex: 27761
{

	// Fields
	private UIHudVerticleViewJoystickController m_MoveUI; // 0x1160
	private UIHudVerticleViewFireController m_FireUI; // 0x1168
	private UIHudVerticleSkillController m_SkillUI; // 0x1170
	private UIHudVerticleViewKilledController m_KilledUI; // 0x1178
	private UIHudVerticleViewRevivingTipController m_RevivingTipUI; // 0x1180
	private UIHudVerticleViewCommonTipController m_CommonTipUI; // 0x1188
	private UIHudVerticleViewRoleController m_SelectRole; // 0x1190
	private UIHudVerticleMatchInfoController m_MatchInfoUI; // 0x1198
	private UIHudVerticleIntroInfoController m_IntroInfoUI; // 0x11A0
	private UIHudVerticleViewTeamScoreBoardController m_TeamScoreBoardUI; // 0x11A8
	private UIHudVerticleViewShowTimeController m_MatchEndTimer; // 0x11B0

	// Methods

	// RVA: 0x4F51898 Offset: 0x4F51898 VA: 0x4F51898 Slot: 23
	public override void RegisterGameEventHandler() { }

	[IteratorStateMachine]
	// RVA: 0x4F518FC Offset: 0x4F518FC VA: 0x4F518FC Slot: 25
	public override IEnumerator OpenHud() { }

	[IteratorStateMachine]
	// RVA: 0x4F519D8 Offset: 0x4F519D8 VA: 0x4F519D8 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F51AB4 Offset: 0x4F51AB4 VA: 0x4F51AB4 Slot: 55
	protected override bool IsNeedDirectionRuler() { }

	// RVA: 0x4F51B10 Offset: 0x4F51B10 VA: 0x4F51B10 Slot: 37
	protected override void OnHudSettingChanged() { }

	// RVA: 0x4F51B6C Offset: 0x4F51B6C VA: 0x4F51B6C Slot: 72
	public override ResourceID GetIntroInfoUIResID() { }

	// RVA: 0x4F51C20 Offset: 0x4F51C20 VA: 0x4F51C20
	public bool IsFireBtnPress() { }

	// RVA: 0x4F51CB0 Offset: 0x4F51CB0 VA: 0x4F51CB0
	public float GetDragRatio(bool isSkill) { }

	// RVA: 0x4F51D3C Offset: 0x4F51D3C VA: 0x4F51D3C
	public Vector3 GetFireDirection(ref bool isSkill) { }

	// RVA: 0x4F51DE4 Offset: 0x4F51DE4 VA: 0x4F51DE4 Slot: 40
	protected override void AddTeammateHud(HMGPJFPFGNN id) { }

	// RVA: 0x4F51E58 Offset: 0x4F51E58 VA: 0x4F51E58
	public void ShowKill(int killCount) { }

	// RVA: 0x4F51ECC Offset: 0x4F51ECC VA: 0x4F51ECC
	public UIHudVerticlePlayerHPController GetHudHpCtrl() { }

	// RVA: 0x4F52050 Offset: 0x4F52050 VA: 0x4F52050
	public void ShowIntroInfo() { }

	// RVA: 0x4F52250 Offset: 0x4F52250 VA: 0x4F52250
	public void CloseIntroInfo() { }

	// RVA: 0x4F52328 Offset: 0x4F52328 VA: 0x4F52328
	public void ShowRevivingTip() { }

	// RVA: 0x4F52400 Offset: 0x4F52400 VA: 0x4F52400
	public void ShowRevivedTip() { }

	// RVA: 0x4F524FC Offset: 0x4F524FC VA: 0x4F524FC
	public void ShowReloadingTip() { }

	// RVA: 0x4F525DC Offset: 0x4F525DC VA: 0x4F525DC
	public void ShowTeamScoreBoard() { }

	// RVA: 0x4F52658 Offset: 0x4F52658 VA: 0x4F52658
	public void ShowSelectRole(uint localPlayerId) { }

	// RVA: 0x4F52830 Offset: 0x4F52830 VA: 0x4F52830
	public void RefreshMatchInfoUI() { }

	// RVA: 0x4F52908 Offset: 0x4F52908 VA: 0x4F52908
	public void OnTeammateSelectRole(int roleId) { }

	// RVA: 0x4F529FC Offset: 0x4F529FC VA: 0x4F529FC
	public void CloseSelectRole() { }

	// RVA: 0x4F52AD4 Offset: 0x4F52AD4 VA: 0x4F52AD4
	public void ShowGameStartTips() { }

	// RVA: 0x4F52CE8 Offset: 0x4F52CE8 VA: 0x4F52CE8
	public void ShowFireTutorial() { }

	// RVA: 0x4F52D50 Offset: 0x4F52D50 VA: 0x4F52D50
	public void UpdateFireInput() { }

	// RVA: 0x4F52DC8 Offset: 0x4F52DC8 VA: 0x4F52DC8
	public void DoMatchEnd(bool isWin) { }

	// RVA: 0x4F53078 Offset: 0x4F53078 VA: 0x4F53078
	private void ShowResult() { }

	// RVA: 0x4F53128 Offset: 0x4F53128 VA: 0x4F53128
	public void .ctor() { }

	// RVA: 0x4F531B0 Offset: 0x4F531B0 VA: 0x4F531B0
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F531B8 Offset: 0x4F531B8 VA: 0x4F531B8
	public IEnumerator <>iFixBaseProxy_OpenHud() { }

	// RVA: 0x4F531C0 Offset: 0x4F531C0 VA: 0x4F531C0
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F531C8 Offset: 0x4F531C8 VA: 0x4F531C8
	public bool <>iFixBaseProxy_IsNeedDirectionRuler() { }

	// RVA: 0x4F531D0 Offset: 0x4F531D0 VA: 0x4F531D0
	public void <>iFixBaseProxy_OnHudSettingChanged() { }

	// RVA: 0x4F531D8 Offset: 0x4F531D8 VA: 0x4F531D8
	public ResourceID <>iFixBaseProxy_GetIntroInfoUIResID() { }

	// RVA: 0x4F531E0 Offset: 0x4F531E0 VA: 0x4F531E0
	public void <>iFixBaseProxy_AddTeammateHud(HMGPJFPFGNN P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27759
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVerticleViewGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F51A88 Offset: 0x4F51A88 VA: 0x4F51A88
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F53214 Offset: 0x4F53214 VA: 0x4F53214 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F53218 Offset: 0x4F53218 VA: 0x4F53218 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F53C24 Offset: 0x4F53C24 VA: 0x4F53C24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F53C2C Offset: 0x4F53C2C VA: 0x4F53C2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F53C6C Offset: 0x4F53C6C VA: 0x4F53C6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27760
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVerticleViewGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F519AC Offset: 0x4F519AC VA: 0x4F519AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F53C74 Offset: 0x4F53C74 VA: 0x4F53C74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F53C78 Offset: 0x4F53C78 VA: 0x4F53C78 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F53D04 Offset: 0x4F53D04 VA: 0x4F53D04 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F53D0C Offset: 0x4F53D0C VA: 0x4F53D0C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F53D4C Offset: 0x4F53D4C VA: 0x4F53D4C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
