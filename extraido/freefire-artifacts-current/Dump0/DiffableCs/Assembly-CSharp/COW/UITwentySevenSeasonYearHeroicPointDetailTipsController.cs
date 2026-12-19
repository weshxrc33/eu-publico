// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITwentySevenSeasonYearHeroicPointDetailTipsController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19025
{

	// Fields
	private const string LOC_MATCH_COUNT = "T_12_Q_RANK_SEASONSTATS_MATCHSTATS_ALLMATCHCOUNT";
	private const string LOC_BR_KD = "T_12_Q_RANK_SEASONSTATS_BATTLESTATS_KD";
	private const string LOC_BOOYAH_COUNT = "T_12_Q_RANK_SEASONSTATS_MATCHSTATS_WINCOUNT";
	private const string LOC_CS_KDA = "T_21_S_CS_KDA_RATE";
	private const string LOC_WIN_RATE = "TXT_PROFILE_WINRATE";
	private const string LOC_MEDAL_COUNT = "T_52_TSY_MEDAL_COUNT";
	private const float SCREEN_EDGE_SPACE = 40;
	private UITwentySevenSeasonYearHeroicPointDetailTipsView m_View; // 0xB0
	private UIModelLadderMatch m_ModelBRLadderMatch; // 0xB8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC0
	private SeasonYearRankType m_RankType; // 0xC8
	private uint m_SeasonId; // 0xCC
	private uint m_SeasonYearId; // 0xD0
	private UIRoot m_UIRoot; // 0xD8

	// Methods

	// RVA: 0x29F920C Offset: 0x29F920C VA: 0x29F920C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29F97A0 Offset: 0x29F97A0 VA: 0x29F97A0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x29F9830 Offset: 0x29F9830 VA: 0x29F9830
	public static ResourceID GetResourceID() { }

	// RVA: 0x29F98E4 Offset: 0x29F98E4 VA: 0x29F98E4
	public void SetViewData(SeasonYearRankType rankType, uint seasonId, uint seasonYearId, string seasonName, string seasonTime, Vector3 anchorWorldPos) { }

	// RVA: 0x29F9E98 Offset: 0x29F9E98 VA: 0x29F9E98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29F9C88 Offset: 0x29F9C88 VA: 0x29F9C88
	private void SetPosition(Vector3 anchorWorldPos) { }

	// RVA: 0x29F9AE4 Offset: 0x29F9AE4 VA: 0x29F9AE4
	private void SetDataLabels(string labelKey1, string labelKey2, string labelKey3, string labelKey4) { }

	// RVA: 0x29F9314 Offset: 0x29F9314 VA: 0x29F9314
	private void SetBRDataValues(uint seasonId) { }

	// RVA: 0x29F952C Offset: 0x29F952C VA: 0x29F952C
	private void SetCSDataValues(uint seasonId) { }

	// RVA: 0x29FA238 Offset: 0x29FA238 VA: 0x29FA238
	private void SetDataValues(string matchCount, string kd, string thirdValue, uint goldMedalCnt, uint silverMedalCnt) { }

	// RVA: 0x29FA390 Offset: 0x29FA390 VA: 0x29FA390
	private static float CalcKDA(uint kills, uint assists, uint deaths) { }

	// RVA: 0x29FA41C Offset: 0x29FA41C VA: 0x29FA41C
	private static string FormatPercent(uint numerator, uint denominator) { }

	// RVA: 0x29FA518 Offset: 0x29FA518 VA: 0x29FA518
	private void OnBgBtnClick() { }

	// RVA: 0x29FA688 Offset: 0x29FA688 VA: 0x29FA688
	public void .ctor() { }

	// RVA: 0x29FA710 Offset: 0x29FA710 VA: 0x29FA710
	public void <>iFixBaseProxy_OnUIInit() { }
}
