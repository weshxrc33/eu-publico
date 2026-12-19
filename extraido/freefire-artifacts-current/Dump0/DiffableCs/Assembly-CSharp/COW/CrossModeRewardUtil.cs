// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class CrossModeRewardUtil // TypeDefIndex: 24432
{

	// Fields
	public const string NameKey = "T_47_TSY_MULTIMODE_NAME";
	public const string BRHeroicCrossModeBonusIconResourceName = "FF_UI_Rank_new01_CS_heroic_01";
	public const string BRMasterCrossModeBonusIconResourceName = "FF_UI_Rank_new01_CS_masger_01";
	public const string CSHeroicCrossModeBonusIconResourceName = "FF_UI_Rank_new01_BR_heroic_01";
	public const string CSMasterCrossModeBonusIconResourceName = "FF_UI_Rank_new01_BR_masger_01";

	// Methods

	// RVA: 0x43A5278 Offset: 0x43A5278 VA: 0x43A5278
	public static bool IsCrossModeReward(ESpecialItemWithoutDataType type) { }

	// RVA: 0x43A5420 Offset: 0x43A5420 VA: 0x43A5420
	public static ESpecialItemWithoutDataType GetRewardType(JAOINJHFCPM sourceMode, LadderLevelData rankData) { }

	// RVA: 0x43A52E0 Offset: 0x43A52E0 VA: 0x43A52E0
	public static string GetIconResourceName(ESpecialItemWithoutDataType type) { }

	// RVA: 0x43A5AEC Offset: 0x43A5AEC VA: 0x43A5AEC
	public static void ShowTips(ESpecialItemWithoutDataType type, Vector3 position) { }

	// RVA: 0x43A5C5C Offset: 0x43A5C5C VA: 0x43A5C5C
	public static string GetDescription(ESpecialItemWithoutDataType type) { }

	// RVA: 0x43A5DAC Offset: 0x43A5DAC VA: 0x43A5DAC
	private static string GetCSBonusDescription(ELadderRankStages sourceStage, string descriptionKey) { }

	// RVA: 0x43A5584 Offset: 0x43A5584 VA: 0x43A5584
	private static CSRankingMultiModeBonusDesc GetCSBonus(ELadderRankStages sourceStage) { }

	// RVA: 0x43A5F44 Offset: 0x43A5F44 VA: 0x43A5F44
	private static string GetBRBonusDescription(ELadderRankStages sourceStage, string descriptionKey) { }

	// RVA: 0x43A5838 Offset: 0x43A5838 VA: 0x43A5838
	private static RankingMultiModeBonusDesc GetBRBonus(ELadderRankStages sourceStage) { }
}
