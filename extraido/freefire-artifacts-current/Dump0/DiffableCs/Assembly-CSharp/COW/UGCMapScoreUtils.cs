// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class UGCMapScoreUtils // TypeDefIndex: 19514
{

	// Methods

	// RVA: 0x2C0B0FC Offset: 0x2C0B0FC VA: 0x2C0B0FC
	public static int RecalculateMapScore(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2C0B9F0 Offset: 0x2C0B9F0 VA: 0x2C0B9F0
	public static int GetCheckItemMaxScore(int itemId) { }

	// RVA: 0x2C0BB9C Offset: 0x2C0BB9C VA: 0x2C0BB9C
	public static int GetCheckItemScore(int itemId, SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2C0B48C Offset: 0x2C0B48C VA: 0x2C0B48C
	public static bool CheckMapName(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2C0B500 Offset: 0x2C0B500 VA: 0x2C0B500
	public static bool CheckMapDescription(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2C0B574 Offset: 0x2C0B574 VA: 0x2C0B574
	public static bool CheckMapCover(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2C0B5E8 Offset: 0x2C0B5E8 VA: 0x2C0B5E8
	public static bool CheckMapDesigned(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2C0B720 Offset: 0x2C0B720 VA: 0x2C0B720
	public static bool CheckMapTested(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2C0B79C Offset: 0x2C0B79C VA: 0x2C0B79C
	public static bool CheckMapGenreID(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2C0B820 Offset: 0x2C0B820 VA: 0x2C0B820
	public static bool CheckMapTags(SceneEditSlotInfo slotInfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECheckItem // TypeDefIndex: 19513
{

	// Fields
	public int value__; // 0x0
	public const UGCMapScoreUtils.ECheckItem MapName = 1;
	public const UGCMapScoreUtils.ECheckItem MapDescription = 2;
	public const UGCMapScoreUtils.ECheckItem MapCover = 3;
	public const UGCMapScoreUtils.ECheckItem MapDesigned = 4;
	public const UGCMapScoreUtils.ECheckItem MapTested = 5;
	public const UGCMapScoreUtils.ECheckItem MapGenre = 6;
	public const UGCMapScoreUtils.ECheckItem MapTags = 7;
}
