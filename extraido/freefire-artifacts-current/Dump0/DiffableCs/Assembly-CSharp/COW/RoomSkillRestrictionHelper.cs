// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class RoomSkillRestrictionHelper // TypeDefIndex: 25046
{

	// Fields
	private const int HalfPopulationDenominator = 2;

	// Methods

	// RVA: 0x458C7A0 Offset: 0x458C7A0 VA: 0x458C7A0
	public static void ConvertProfileIdsToRestrictedSkills(IList<uint> profileIds, List<uint> outputSkills, List<uint> invalidProfileIds) { }

	// RVA: 0x458B5E8 Offset: 0x458B5E8 VA: 0x458B5E8
	public static void CollectSelectableSkills(List<uint> output) { }

	// RVA: 0x458CCE8 Offset: 0x458CCE8 VA: 0x458CCE8
	public static bool AreAllSelectableSkillsSelected(IList<uint> skillIds, out int candidateCount) { }

	// RVA: 0x458BDCC Offset: 0x458BDCC VA: 0x458BDCC
	public static List<uint> FilterSkillsByTagAndSearch(IList<uint> candidates, uint tag, Predicate<uint> searchMatcher) { }

	// RVA: 0x4589F98 Offset: 0x4589F98 VA: 0x4589F98
	public static bool ContainsEquivalentSkill(IList<uint> skills, uint skillId) { }

	// RVA: 0x458CEFC Offset: 0x458CEFC VA: 0x458CEFC
	public static bool IsSkillRestricted(IList<uint> configuredSkills, bool allowMode, uint skillId) { }

	// RVA: 0x458D094 Offset: 0x458D094 VA: 0x458D094
	public static ERoomCharacterSkillOption GetOption(uint setting, uint setting3) { }

	// RVA: 0x458D1A0 Offset: 0x458D1A0 VA: 0x458D1A0
	public static void ApplyOption(ERoomCharacterSkillOption option, ref uint setting, ref uint setting3) { }

	// RVA: 0x458D298 Offset: 0x458D298 VA: 0x458D298
	public static void BuildSkillRestrictionIds(RoomSkillRestriction restriction, List<uint> output) { }

	// RVA: 0x458D384 Offset: 0x458D384 VA: 0x458D384
	public static void BuildFinalBannedSkillIds(RoomSkillRestriction restriction, List<uint> output) { }

	// RVA: 0x458A890 Offset: 0x458A890 VA: 0x458A890
	public static RoomSkillRestriction FromSkillRestrictionIds(IList<uint> skillIds, uint setting, uint setting3) { }

	[IDTag(1)]
	// RVA: 0x458D40C Offset: 0x458D40C VA: 0x458D40C
	public static RoomSkillRestrictionDisplay BuildDisplay(RoomSkillRestriction restriction) { }

	[IDTag(0)]
	// RVA: 0x458D4CC Offset: 0x458D4CC VA: 0x458D4CC
	public static RoomSkillRestrictionDisplay BuildDisplay(RoomSkillRestriction restriction, IList<uint> candidates) { }

	// RVA: 0x458DBC0 Offset: 0x458DBC0 VA: 0x458DBC0
	public static string GetSummary(RoomSkillRestriction restriction) { }

	// RVA: 0x458DE88 Offset: 0x458DE88 VA: 0x458DE88
	public static string GetCountSummary(ERoomCharacterSkillOption option, int bannedCount) { }

	// RVA: 0x458E150 Offset: 0x458E150 VA: 0x458E150
	public static string GetOptionText(ERoomCharacterSkillOption option) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25045
{

	// Fields
	public static readonly RoomSkillRestrictionHelper.<>c <>9; // 0x0
	public static Comparison<AvatarProfile> <>9__1_0; // 0x8

	// Methods

	// RVA: 0x458E264 Offset: 0x458E264 VA: 0x458E264
	private static void .cctor() { }

	// RVA: 0x458E2C8 Offset: 0x458E2C8 VA: 0x458E2C8
	public void .ctor() { }

	// RVA: 0x458E2D0 Offset: 0x458E2D0 VA: 0x458E2D0
	internal int <CollectSelectableSkills>b__1_0(AvatarProfile left, AvatarProfile right) { }
}
