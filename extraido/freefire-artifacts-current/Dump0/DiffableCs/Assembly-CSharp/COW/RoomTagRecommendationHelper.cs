// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class RoomTagRecommendationHelper // TypeDefIndex: 25049
{

	// Methods

	// RVA: 0x458E2FC Offset: 0x458E2FC VA: 0x458E2FC
	public static List<RoomTagRecommendationHelper.RecommendedTag> GetRecommendations(uint gameMode, RoomRuleSnapshot ruleSnapshot) { }

	// RVA: 0x458E91C Offset: 0x458E91C VA: 0x458E91C
	private static bool MatchesEventExpression(RoomRecommendTagDesc config, RoomRuleSnapshot ruleSnapshot) { }

	// RVA: 0x458EE38 Offset: 0x458EE38 VA: 0x458EE38
	private static bool TryGetOnlyWeaponType(RoomRuleSnapshot ruleSnapshot, uint weaponType, out bool onlyWeaponType) { }

	// RVA: 0x458F3B4 Offset: 0x458F3B4 VA: 0x458F3B4
	public static bool IsRecommendedTagSelected(IList<RoomPresetTag> selectedTags, RoomTagRecommendationHelper.RecommendedTag recommended) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RecommendTagRuleType // TypeDefIndex: 25047
{

	// Fields
	public int value__; // 0x0
	public const RoomTagRecommendationHelper.RecommendTagRuleType Setting = 1;
	public const RoomTagRecommendationHelper.RecommendTagRuleType Round = 2;
	public const RoomTagRecommendationHelper.RecommendTagRuleType WeaponType = 4;
	public const RoomTagRecommendationHelper.RecommendTagRuleType CustomSkillRestriction = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RecommendedTag // TypeDefIndex: 25048
{

	// Fields
	public string Text; // 0x10
	public ERoomPresetTagColor Color; // 0x18
	public string LocKey; // 0x20

	// Methods

	// RVA: 0x458F35C Offset: 0x458F35C VA: 0x458F35C
	public void .ctor(string text, ERoomPresetTagColor color, string locKey) { }
}
