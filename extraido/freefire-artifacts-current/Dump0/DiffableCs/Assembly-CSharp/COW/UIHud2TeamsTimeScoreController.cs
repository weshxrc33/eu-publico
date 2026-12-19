// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHud2TeamsTimeScoreController : UIBaseController // TypeDefIndex: 21068
{

	// Fields
	private UIHud2TeamsTimeScoreView m_View; // 0xB0
	private UITimeLabelHelper m_TimeHelper; // 0xB8
	private uint m_ScoreEffectDelayCallIDTeam1; // 0xC0
	private uint m_ScoreEffectDelayCallIDTeam2; // 0xC4

	// Methods

	// RVA: 0x33AEC30 Offset: 0x33AEC30 VA: 0x33AEC30
	public static ResourceID GetResourceID() { }

	// RVA: 0x33AECDC Offset: 0x33AECDC VA: 0x33AECDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33AF380 Offset: 0x33AF380 VA: 0x33AF380 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x33AF68C Offset: 0x33AF68C VA: 0x33AF68C
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x33AF77C Offset: 0x33AF77C VA: 0x33AF77C
	private void OnTDMPhaseChange(uint id) { }

	// RVA: 0x33AF81C Offset: 0x33AF81C VA: 0x33AF81C
	private void OnPhaseTimeChange(UiMatchPhaseTimeChangeContext ctx) { }

	// RVA: 0x33AFA14 Offset: 0x33AFA14 VA: 0x33AFA14
	private void Update() { }

	// RVA: 0x33AFA7C Offset: 0x33AFA7C VA: 0x33AFA7C
	private void OnTeamScoreChange(UiTeamScoreChangeContext ctx) { }

	// RVA: 0x33AFEAC Offset: 0x33AFEAC VA: 0x33AFEAC
	private void OnTargetScoreChange(UiGameTargetscoreChangeContext data) { }

	// RVA: 0x33AFAEC Offset: 0x33AFAEC VA: 0x33AFAEC
	private void UpdateTeamScore(int teamIndex, int score) { }

	// RVA: 0x33AFF80 Offset: 0x33AFF80 VA: 0x33AFF80
	private void OnADSBonusTeamScoreStart(UiAds1v1BonusTeamScoreContext ctx) { }

	// RVA: 0x33B0134 Offset: 0x33B0134 VA: 0x33B0134
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x33B01BC Offset: 0x33B01BC VA: 0x33B01BC
	private void <UpdateTeamScore>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x33B0230 Offset: 0x33B0230 VA: 0x33B0230
	private void <UpdateTeamScore>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x33B02A4 Offset: 0x33B02A4 VA: 0x33B02A4
	private void <OnADSBonusTeamScoreStart>b__14_0() { }

	// RVA: 0x33B0304 Offset: 0x33B0304 VA: 0x33B0304
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33B030C Offset: 0x33B030C VA: 0x33B030C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
