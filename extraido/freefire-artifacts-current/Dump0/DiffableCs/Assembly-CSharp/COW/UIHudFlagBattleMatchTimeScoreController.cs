// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudFlagBattleMatchTimeScoreController : UIBaseController // TypeDefIndex: 27790
{

	// Fields
	private UIHudFlagBattleMatchTimeScoreView m_View; // 0xB0
	private UITimeLabelHelper m_TimeHelper; // 0xB8
	private int targetScore; // 0xC0
	private int m_ShowEffectScore; // 0xC4
	private UIModelMatch m_ModelMatch; // 0xC8
	private List<GameObject> m_MyTeamEnergyStoneList; // 0xD0
	private List<GameObject> m_OppoTeamEnergyStoneList; // 0xD8

	// Methods

	// RVA: 0x4F85C74 Offset: 0x4F85C74 VA: 0x4F85C74
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F85D20 Offset: 0x4F85D20 VA: 0x4F85D20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F864AC Offset: 0x4F864AC VA: 0x4F864AC
	private void InitScoreUI() { }

	// RVA: 0x4F8671C Offset: 0x4F8671C VA: 0x4F8671C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4F8690C Offset: 0x4F8690C VA: 0x4F8690C
	private void OnPhaseTimeChange(UiMatchPhaseTimeChangeContext ctx) { }

	// RVA: 0x4F86B04 Offset: 0x4F86B04 VA: 0x4F86B04
	private void OnEnergyStoneCountChange(UiFlagbattleEnergystonecountChangeContext ctx) { }

	// RVA: 0x4F86C48 Offset: 0x4F86C48 VA: 0x4F86C48
	private void OnShowWinGOalTutorial() { }

	// RVA: 0x4F86D34 Offset: 0x4F86D34 VA: 0x4F86D34
	private void Update() { }

	// RVA: 0x4F86D9C Offset: 0x4F86D9C VA: 0x4F86D9C
	private void OnLeaderBoardClick() { }

	// RVA: 0x4F86E8C Offset: 0x4F86E8C VA: 0x4F86E8C
	private void OnTeamScoreChange(UiTeamScoreChangeContext ctx) { }

	// RVA: 0x4F865E0 Offset: 0x4F865E0 VA: 0x4F865E0
	private void ClearUIShow() { }

	// RVA: 0x4F87054 Offset: 0x4F87054 VA: 0x4F87054
	private void PlayLocalOccupyEffect() { }

	// RVA: 0x4F87104 Offset: 0x4F87104 VA: 0x4F87104
	private void PlayOppOccupyEffect() { }

	// RVA: 0x4F871B4 Offset: 0x4F871B4 VA: 0x4F871B4
	public void .ctor() { }

	// RVA: 0x4F87290 Offset: 0x4F87290 VA: 0x4F87290
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4F87298 Offset: 0x4F87298 VA: 0x4F87298
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
