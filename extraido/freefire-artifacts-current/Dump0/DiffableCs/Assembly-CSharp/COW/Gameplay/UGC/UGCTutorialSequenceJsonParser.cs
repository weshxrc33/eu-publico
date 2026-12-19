// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal static class UGCTutorialSequenceJsonParser // TypeDefIndex: 33241
{

	// Methods

	// RVA: 0x58D4038 Offset: 0x58D4038 VA: 0x58D4038
	public static UGCTutorialSequenceData Parse(UGCTutorialJsonReadContext ctx, JsonData root) { }

	// RVA: 0x58D4334 Offset: 0x58D4334 VA: 0x58D4334
	private static List<UGCTutorialLevelData> ParseLevels(UGCTutorialJsonReadContext ctx, JsonData arr) { }

	// RVA: 0x58D4550 Offset: 0x58D4550 VA: 0x58D4550
	private static UGCTutorialLevelData ParseLevel(UGCTutorialJsonReadContext ctx, JsonData jd) { }

	// RVA: 0x58D48B4 Offset: 0x58D48B4 VA: 0x58D48B4
	private static List<UGCTutorialTaskData> ParseTasks(UGCTutorialJsonReadContext ctx, JsonData arr) { }

	// RVA: 0x58D4AD0 Offset: 0x58D4AD0 VA: 0x58D4AD0
	private static UGCTutorialTaskData ParseTask(UGCTutorialJsonReadContext ctx, JsonData jd) { }

	// RVA: 0x58D51C0 Offset: 0x58D51C0 VA: 0x58D51C0
	private static List<UGCTutorialAtomicTaskData> ParseAtomicTasks(UGCTutorialJsonReadContext ctx, JsonData arr) { }

	// RVA: 0x58D53DC Offset: 0x58D53DC VA: 0x58D53DC
	private static UGCTutorialAtomicTaskData ParseAtomicTask(UGCTutorialJsonReadContext ctx, JsonData jd) { }

	// RVA: 0x58D5D34 Offset: 0x58D5D34 VA: 0x58D5D34
	private static UGCTutorialMaskData ParseMask(UGCTutorialJsonReadContext ctx, JsonData jd) { }

	// RVA: 0x58D5F10 Offset: 0x58D5F10 VA: 0x58D5F10
	private static UGCTutorialRestrictionData ParseRestrictions(JsonData jd) { }

	// RVA: 0x58D4CA8 Offset: 0x58D4CA8 VA: 0x58D4CA8
	private static UGCTutorialCameraPoseData ParseCameraPose(JsonData jd) { }

	// RVA: 0x58D63B0 Offset: 0x58D63B0 VA: 0x58D63B0
	private static JsonData TryGetCameraPoseNode(JsonData jd) { }

	// RVA: 0x58D6624 Offset: 0x58D6624 VA: 0x58D6624
	private static JsonData TryGetAny(JsonData jd, string[] keys) { }

	// RVA: 0x58D6EA0 Offset: 0x58D6EA0 VA: 0x58D6EA0
	private static string GetStringAny(JsonData jd, string[] keys) { }

	// RVA: 0x58D66C8 Offset: 0x58D66C8 VA: 0x58D66C8
	private static bool TryParseVector3(JsonData jd, out Vector3 value) { }

	// RVA: 0x58D6AC4 Offset: 0x58D6AC4 VA: 0x58D6AC4
	private static bool TryParseVector3Fields(JsonData jd, string prefix, out Vector3 value) { }

	// RVA: 0x58D70E8 Offset: 0x58D70E8 VA: 0x58D70E8
	private static bool TryGetFloat(JsonData value, out float result) { }

	// RVA: 0x58D61E0 Offset: 0x58D61E0 VA: 0x58D61E0
	private static List<string> ParseStringArray(JsonData arr) { }

	// RVA: 0x58D584C Offset: 0x58D584C VA: 0x58D584C
	private static List<UGCTutorialDialogueData> ParseDialogues(JsonData arr) { }

	// RVA: 0x58D5B18 Offset: 0x58D5B18 VA: 0x58D5B18
	private static List<UGCTutorialGuideData> ParseGuides(UGCTutorialJsonReadContext ctx, JsonData arr) { }

	// RVA: 0x58D7288 Offset: 0x58D7288 VA: 0x58D7288
	private static UGCTutorialGuideData ParseGuide(UGCTutorialJsonReadContext ctx, JsonData jd) { }

	// RVA: 0x58D6038 Offset: 0x58D6038 VA: 0x58D6038
	private static UGCTutorialContextRefData ParseContextRef(JsonData jd) { }

	// RVA: 0x58D4280 Offset: 0x58D4280 VA: 0x58D4280
	private static JsonData TryGet(JsonData jd, string key) { }

	// RVA: 0x58D4218 Offset: 0x58D4218 VA: 0x58D4218
	private static string GetString(JsonData jd, string key) { }

	// RVA: 0x58D473C Offset: 0x58D473C VA: 0x58D473C
	private static int GetInt(JsonData jd, string key, int defaultValue) { }

	// RVA: 0x58D6F84 Offset: 0x58D6F84 VA: 0x58D6F84
	private static string JsonPrimitiveToString(JsonData value) { }
}
