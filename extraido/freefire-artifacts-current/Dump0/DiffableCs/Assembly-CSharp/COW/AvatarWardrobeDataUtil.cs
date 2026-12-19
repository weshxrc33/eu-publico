// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class AvatarWardrobeDataUtil // TypeDefIndex: 14633
{

	// Fields
	private static Dictionary<int, string> m_SlotNameDic; // 0x0

	// Methods

	// RVA: 0x167484C Offset: 0x167484C VA: 0x167484C
	public static AvatarWardrobeData GetWardrobeData(uint id) { }

	[IDTag(1)]
	// RVA: 0x16748D8 Offset: 0x16748D8 VA: 0x16748D8
	public static string GetSlot(AvatarWardrobeData wData) { }

	[IDTag(0)]
	// RVA: 0x1674A50 Offset: 0x1674A50 VA: 0x1674A50
	public static string GetSlot(UIModelAvatarBase.EWardrobeType t) { }

	// RVA: 0x1674B2C Offset: 0x1674B2C VA: 0x1674B2C
	public static string GetConflictSlot(string selectSlot, Dictionary<string, AvatarWardrobeData> slots, bool isFemale, uint avatarId) { }

	// RVA: 0x1674E74 Offset: 0x1674E74 VA: 0x1674E74
	public static void RemoveConflictSlot(AvatarWardrobeData wData, List<uint> cs, bool isFemale, uint avatarId, bool considerHidingTarget) { }

	// RVA: 0x1674CA8 Offset: 0x1674CA8 VA: 0x1674CA8
	private static string GetPotentialConflictSlot(string slot) { }

	// RVA: 0x1674D78 Offset: 0x1674D78 VA: 0x1674D78
	public static bool IsConflict(AvatarWardrobeData selectData, AvatarWardrobeData targetData, bool considerHidingTarget, bool isFemale, uint avatarId) { }

	// RVA: 0x1675130 Offset: 0x1675130 VA: 0x1675130
	public static bool CheckCanEquipHair(AvatarWardrobeData data) { }

	// RVA: 0x16751B4 Offset: 0x16751B4 VA: 0x16751B4
	public static bool CheckCanEquipFace(AvatarWardrobeData data) { }

	// RVA: 0x1675238 Offset: 0x1675238 VA: 0x1675238
	public static bool DoesLegendClothHaveTip(int legendType) { }

	// RVA: 0x16752D4 Offset: 0x16752D4 VA: 0x16752D4
	public static void SetLegendClothTipCount(int legendType, bool haveNew) { }

	// RVA: 0x16753AC Offset: 0x16753AC VA: 0x16753AC
	private static void .cctor() { }
}
