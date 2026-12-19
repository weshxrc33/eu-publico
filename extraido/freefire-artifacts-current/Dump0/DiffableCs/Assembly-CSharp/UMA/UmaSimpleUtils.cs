// Dll : Assembly-CSharp.dll
// Namespace: UMA
public static class UmaSimpleUtils // TypeDefIndex: 1081
{

	// Fields
	public static Dictionary<string, int> RaceNameToEnums; // 0x0
	public static Dictionary<string, int> BaseSlotNameToEnums; // 0x8
	public static Dictionary<string, int> WardrobeSlotNameToEnums; // 0x10

	// Methods

	// RVA: 0x18B28A8 Offset: 0x18B28A8 VA: 0x18B28A8
	public static void LogErrorNonLive(string msg) { }

	// RVA: 0x18B28AC Offset: 0x18B28AC VA: 0x18B28AC
	public static int StringToBits(List<string> ss, Func<string, int> strToIdx) { }

	// RVA: 0x18B29C4 Offset: 0x18B29C4 VA: 0x18B29C4
	private static int StringToBitsMasked(List<string> ss, Func<string, int> strToIdx, int invalidBits = 1) { }

	// RVA: 0x18B29E8 Offset: 0x18B29E8 VA: 0x18B29E8
	private static Dictionary<string, int> InitNameToEnumMap(string[] ss) { }

	// RVA: 0x18B2AC4 Offset: 0x18B2AC4 VA: 0x18B2AC4
	private static int GetEnumByName(Dictionary<string, int> dic, string s, int default = 0) { }

	// RVA: 0x18B2B58 Offset: 0x18B2B58 VA: 0x18B2B58
	public static string GetRaceName(ERace e) { }

	// RVA: 0x18B2BF8 Offset: 0x18B2BF8 VA: 0x18B2BF8
	public static bool IsFemale(ERace e) { }

	// RVA: 0x18B2C08 Offset: 0x18B2C08 VA: 0x18B2C08
	public static EBaseSlot GetBaseSlot(string s) { }

	// RVA: 0x18B2D54 Offset: 0x18B2D54 VA: 0x18B2D54
	public static string GetWardrobeSlotName(EWardrobeSlot e) { }

	// RVA: 0x18B2DF4 Offset: 0x18B2DF4 VA: 0x18B2DF4
	public static EWardrobeSlot GetWardrobeSlot(string s) { }

	// RVA: 0x18B2F40 Offset: 0x18B2F40 VA: 0x18B2F40
	public static string GetWardrobeSlotName(EAdditiveTargetSlot e) { }

	// RVA: 0x18B1B08 Offset: 0x18B1B08 VA: 0x18B1B08
	public static EWardrobeSlot GetTargetWardrobeSlot(EAdditiveTargetSlot e) { }

	// RVA: 0x18B2FF0 Offset: 0x18B2FF0 VA: 0x18B2FF0
	public static int GetTargetBaseSlots(EAdditiveTargetSlot e) { }

	// RVA: 0x18B3004 Offset: 0x18B3004 VA: 0x18B3004
	public static bool IsPotensialAdditiveSlot(string slotName) { }

	// RVA: 0x18B30C4 Offset: 0x18B30C4 VA: 0x18B30C4
	public static bool IsPotensialAdditiveSrcSlot(string wardrobeSlot) { }

	// RVA: 0x18B3134 Offset: 0x18B3134 VA: 0x18B3134
	public static bool GetRecipe(int recipe, out UMATextRecipe textRecipe, out UmaRecipeSimple simpleRecipe) { }

	// RVA: 0x18B33D0 Offset: 0x18B33D0 VA: 0x18B33D0
	public static bool IsConflict(int selectRecipe, int targetRecipe, bool considerHidingTarget) { }

	// RVA: 0x18B3750 Offset: 0x18B3750 VA: 0x18B3750
	public static bool IsHidenByTarget(UmaRecipeSimple srcRecipe, UmaRecipeSimple targetRecipe) { }

	// RVA: 0x18B381C Offset: 0x18B381C VA: 0x18B381C
	public static bool IsHidenByTarget(UMATextRecipe srcRecipe, UMATextRecipe targetRecipe) { }

	// RVA: 0x18B38D8 Offset: 0x18B38D8 VA: 0x18B38D8
	public static bool HasSuppress(int recipe, EWardrobeSlot slot) { }

	// RVA: 0x18B3BB4 Offset: 0x18B3BB4 VA: 0x18B3BB4
	public static bool HasSuppress(UmaRecipeSimple recipe, EWardrobeSlot slot) { }

	// RVA: 0x18B3A50 Offset: 0x18B3A50 VA: 0x18B3A50
	public static bool HasSuppress(UMATextRecipe recipe, EWardrobeSlot slot) { }

	// RVA: 0x18B3C30 Offset: 0x18B3C30 VA: 0x18B3C30
	public static void MergeAdditiveSlot(SlotData dst, OverlayData srcOverlay, AdditiveInfo srcInfo) { }

	// RVA: 0x18B42C0 Offset: 0x18B42C0 VA: 0x18B42C0
	public static void SortReplaceSlotsInNeed(List<KeyValuePair<SlotData, AdditiveInfo>> additiveSlots) { }

	// RVA: 0x18B43F8 Offset: 0x18B43F8 VA: 0x18B43F8
	public static bool NoClothTextureMerge(List<OverlayData> overlayList) { }

	// RVA: 0x18B488C Offset: 0x18B488C VA: 0x18B488C
	public static bool NoSkinTextureMerge(List<OverlayData> overlayList) { }

	// RVA: 0x18B4AA0 Offset: 0x18B4AA0 VA: 0x18B4AA0
	private static bool ShouldMergeTexAndMeshIgnoreColorMask(UMAData umaData, SlotData slotData) { }

	// RVA: 0x18B4B8C Offset: 0x18B4B8C VA: 0x18B4B8C
	public static bool ShouldUseRt(UMAData umaData, SlotData slotData, UMAMaterial.ChannelType channelType) { }

	// RVA: 0x18B4BD0 Offset: 0x18B4BD0 VA: 0x18B4BD0
	public static bool ShouldMergeTexAndMesh(UMAData umaData, SlotData slotData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 1080
{

	// Fields
	public Func<string, int> strToIdx; // 0x10
	public int ret; // 0x18

	// Methods

	// RVA: 0x18B29BC Offset: 0x18B29BC VA: 0x18B29BC
	public void .ctor() { }

	// RVA: 0x18B4C10 Offset: 0x18B4C10 VA: 0x18B4C10
	internal void <StringToBits>b__0(string s) { }
}
