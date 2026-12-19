// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITwentySevenSeasonYearCertificationTipsController : UIBaseController // TypeDefIndex: 19023
{

	// Fields
	private const float SCREEN_EDGE_SPACE = 40;
	private UITwentySevenSeasonYearCertificationTipsView m_View; // 0xB0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xB8
	private UIModelSeasonYear m_ModelSeasonYear; // 0xC0
	private UIRoot m_UIRoot; // 0xC8
	private readonly List<UILadderMatchSeasonCertificationMedalController> m_MedalCtrls; // 0xD0

	// Methods

	// RVA: 0x29F7198 Offset: 0x29F7198 VA: 0x29F7198
	public static ResourceID GetResourceID() { }

	// RVA: 0x29F724C Offset: 0x29F724C VA: 0x29F724C
	public void SetViewData(SeasonYearRankType rankType, uint seasonId, bool isCurrentSeason, Vector3 anchorWorldPos) { }

	// RVA: 0x29F7A20 Offset: 0x29F7A20 VA: 0x29F7A20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29F7350 Offset: 0x29F7350 VA: 0x29F7350
	private void RefreshDesc() { }

	// RVA: 0x29F74E4 Offset: 0x29F74E4 VA: 0x29F74E4
	private void RefreshMedals(SeasonYearRankType rankType, uint seasonId, bool isCurrentSeason, JAOINJHFCPM matchMode) { }

	// RVA: 0x29F7D34 Offset: 0x29F7D34 VA: 0x29F7D34
	private bool SetMedal(int index, uint rank, JAOINJHFCPM matchMode, ERatingLevel level, float peakRating, bool certified) { }

	// RVA: 0x29F7810 Offset: 0x29F7810 VA: 0x29F7810
	private void SetPosition(Vector3 anchorWorldPos) { }

	// RVA: 0x29F8014 Offset: 0x29F8014 VA: 0x29F8014
	public void .ctor() { }

	// RVA: 0x29F80CC Offset: 0x29F80CC VA: 0x29F80CC
	public void <>iFixBaseProxy_OnUIInit() { }
}
