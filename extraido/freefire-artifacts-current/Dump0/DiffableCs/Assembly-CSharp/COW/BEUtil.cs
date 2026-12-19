// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class BEUtil // TypeDefIndex: 13912
{

	// Fields
	public static bool DEBUGMODE; // 0x0
	public static readonly FNGEONIPDOK TypeMapping; // 0x8
	private static Dictionary<string, List<BEEnumData>> BEEnumDic; // 0x10
	public static MacroCommand SetDataBlockToSlotCommand; // 0x18
	public static bool EnableUpdateValueForTypeChanged; // 0x20
	public static bool EnableDebugOverrideOptimizedStrategy; // 0x21
	public static EBlockEditDebugOptimizingStrategy DebugOverrideOptimizedStrategy; // 0x24

	// Properties
	public static EBlockEditDebugOptimizingStrategy BlockOptimizingStrategy { get; }

	// Methods

	// RVA: 0x6D9ED98 Offset: 0x6D9ED98 VA: 0x6D9ED98
	public static void ExecuteChangeConstValueCommand(Command command) { }

	// RVA: 0x6D9EF84 Offset: 0x6D9EF84 VA: 0x6D9EF84
	public static BEEnumData GetEnum(List<BEEnumData> enumList, ValueData valueData) { }

	// RVA: 0x6D9F084 Offset: 0x6D9F084 VA: 0x6D9F084
	public static List<BEEnumData> GetBasicEnumList(string enumType) { }

	// RVA: 0x6D9F1BC Offset: 0x6D9F1BC VA: 0x6D9F1BC
	private static void InitBEEnumDic() { }

	// RVA: 0x6DA0694 Offset: 0x6DA0694 VA: 0x6DA0694
	public static string InputValToDecimal(string val) { }

	// RVA: 0x6DA083C Offset: 0x6DA083C VA: 0x6DA083C
	public static EBlockEditDebugOptimizingStrategy get_BlockOptimizingStrategy() { }

	// RVA: 0x6DA0940 Offset: 0x6DA0940 VA: 0x6DA0940
	public static float LogTimeByOptimizingStrategy(EBlockEditDebugOptimizingStrategy strategy, string processName, ref float startTime) { }

	// RVA: 0x6DA0B80 Offset: 0x6DA0B80 VA: 0x6DA0B80
	private static int CalculateSameTextCount(string input, string target) { }

	// RVA: 0x6DA0C9C Offset: 0x6DA0C9C VA: 0x6DA0C9C
	public static float CalculateFinalScore(string input, string target, float utilizationFactor, float utilizationFactorWeight) { }

	// RVA: 0x6DA0DA0 Offset: 0x6DA0DA0 VA: 0x6DA0DA0
	private static void .cctor() { }
}
