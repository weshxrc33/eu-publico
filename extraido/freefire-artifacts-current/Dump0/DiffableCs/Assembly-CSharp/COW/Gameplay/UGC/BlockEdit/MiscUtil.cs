// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public static class MiscUtil // TypeDefIndex: 33700
{

	// Fields
	public static Dictionary<int, int> BlockCountByTypeCache; // 0x0

	// Methods

	// RVA: 0x5A2C1D4 Offset: 0x5A2C1D4 VA: 0x5A2C1D4
	public static void AddCustomString(EditorMiscData miscData, GraphData graph, string ID, string content, EWorkshop.WordFilterType type) { }

	[IDTag(1)]
	// RVA: 0x5A2C2BC Offset: 0x5A2C2BC VA: 0x5A2C2BC
	public static void AddErrorEntry(EditorMiscData miscData, BlockData blockData, LEFBKCKAHIG.FBICKHGDLIC errorCode, List<string> extraParams) { }

	[IDTag(0)]
	// RVA: 0x5A2C3B0 Offset: 0x5A2C3B0 VA: 0x5A2C3B0
	public static void AddErrorEntry(EditorMiscData miscData, GraphData graph, LEFBKCKAHIG.FBICKHGDLIC errorCode, string blockID = "", List<string> extraParams) { }

	[IDTag(2)]
	// RVA: 0x5A2C494 Offset: 0x5A2C494 VA: 0x5A2C494
	public static void AddErrorEntry(EditorMiscData miscData, LEFBKCKAHIG.FBICKHGDLIC errorCode, List<string> extraParams) { }

	// RVA: 0x5A2C580 Offset: 0x5A2C580 VA: 0x5A2C580
	public static void AddTypeMismatchErrorEntry(EditorMiscData miscData, BlockData blockData) { }

	// RVA: 0x5A2C8A0 Offset: 0x5A2C8A0 VA: 0x5A2C8A0
	public static void CollectLogRequestInfo(BlockEditContext context, EventLogger.EventTypeUGCCustomModeMapContent source, bool outDebugLog = false) { }

	// RVA: 0x5A2D7CC Offset: 0x5A2D7CC VA: 0x5A2D7CC
	private static void .cctor() { }
}
