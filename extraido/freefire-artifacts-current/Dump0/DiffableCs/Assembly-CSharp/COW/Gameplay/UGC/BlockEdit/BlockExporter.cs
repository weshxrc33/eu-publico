// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public static class BlockExporter // TypeDefIndex: 33690
{

	// Fields
	private static readonly Dictionary<long, long> m_ArithmeticSignPriority; // 0x0
	private static readonly Dictionary<long, long> m_LogicalOperatorPriority; // 0x8
	private static Dictionary<int, Dictionary<string, long>> m_UserCustomEventIdDic; // 0x10
	private static long m_UserCustomEventIdCurIndex; // 0x18

	// Methods

	// RVA: 0x5A24180 Offset: 0x5A24180 VA: 0x5A24180
	public static bool TakeOverExportArithmetic(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A24CDC Offset: 0x5A24CDC VA: 0x5A24CDC
	public static bool TakeOverExportLogicalOperation(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A24410 Offset: 0x5A24410 VA: 0x5A24410
	private static bool ExportExpressionWithOperator(BlockData source, HJOMBGEIKCP result, int startIndex, int endIndex, Dictionary<long, long> priorityMap) { }

	// RVA: 0x5A25100 Offset: 0x5A25100 VA: 0x5A25100
	private static bool ExportCalculationFuncCallerData(HJOMBGEIKCP source, UGCVarValueDataV2 left, UGCVarValueDataV2 op, UGCVarValueDataV2 right) { }

	// RVA: 0x5A25410 Offset: 0x5A25410 VA: 0x5A25410
	public static bool TakeOverExportStrConcat(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A25A30 Offset: 0x5A25A30 VA: 0x5A25A30
	public static bool TakeOverExportGetEntityProperty(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A26050 Offset: 0x5A26050 VA: 0x5A26050
	public static bool TakeOverExportDefFuncWithoutReturn(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A269D8 Offset: 0x5A269D8 VA: 0x5A269D8
	public static bool TakeOverExportDefFuncWithReturn(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A26CA4 Offset: 0x5A26CA4 VA: 0x5A26CA4
	public static bool OverrideExportCallFunc(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A274E4 Offset: 0x5A274E4 VA: 0x5A274E4
	public static bool TakeOverExportGetSelfOrGlobalGraphProperty(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A27968 Offset: 0x5A27968 VA: 0x5A27968
	public static bool TakeOverExportSetSelfOrGlobalGraphProperty(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A27DE4 Offset: 0x5A27DE4 VA: 0x5A27DE4
	public static bool ExportIfElse(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A27F44 Offset: 0x5A27F44 VA: 0x5A27F44
	public static long GetUserCustomEventId(EUGCUserCustomEventSource eventSource, string eventUid) { }

	// RVA: 0x5A2815C Offset: 0x5A2815C VA: 0x5A2815C
	public static void RegisterUserCustomEventId(EUGCUserCustomEventSource eventSource, string eventUid, long id) { }

	// RVA: 0x5A28334 Offset: 0x5A28334 VA: 0x5A28334
	public static bool OverrideExportUserCustomEvent(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A288E4 Offset: 0x5A288E4 VA: 0x5A288E4
	public static bool OverrideExportDispatchUserCustomEvent(BlockData source, HJOMBGEIKCP result) { }

	// RVA: 0x5A28D84 Offset: 0x5A28D84 VA: 0x5A28D84
	private static void .cctor() { }
}
