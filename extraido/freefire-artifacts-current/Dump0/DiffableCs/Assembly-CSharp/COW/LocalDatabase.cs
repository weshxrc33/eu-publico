// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class LocalDatabase // TypeDefIndex: 19422
{

	// Fields
	public List<LocalSheetDataEntry> SheetDatas; // 0x10
	private const int MAX_RECURSION_DEPTH = 128;

	// Methods

	[IDTag(1)]
	// RVA: 0x2BA4EB8 Offset: 0x2BA4EB8 VA: 0x2BA4EB8
	public static LocalSheetValue ConvertUGCVarValueToLocalSheetValue(UGCVarValueDataV2 varValue) { }

	[IDTag(0)]
	// RVA: 0x2BA4F1C Offset: 0x2BA4F1C VA: 0x2BA4F1C
	private static LocalSheetValue ConvertUGCVarValueToLocalSheetValue(UGCVarValueDataV2 varValue, int depth) { }

	// RVA: 0x2BA54EC Offset: 0x2BA54EC VA: 0x2BA54EC
	public static bool IsValueEqual(LocalSheetValue value1, LocalSheetValue value2) { }

	// RVA: 0x2BA58E4 Offset: 0x2BA58E4 VA: 0x2BA58E4
	public static bool IsItemDataEqual(LocalSheetItemData item1, LocalSheetItemData item2) { }

	// RVA: 0x2BA5994 Offset: 0x2BA5994 VA: 0x2BA5994
	public static bool IsSheetDataDictEqual(Dictionary<string, Dictionary<string, LocalSheetItemData>> dict1, Dictionary<string, Dictionary<string, LocalSheetItemData>> dict2) { }

	// RVA: 0x2BA5EA0 Offset: 0x2BA5EA0 VA: 0x2BA5EA0
	public static Dictionary<string, Dictionary<string, LocalSheetItemData>> ParseLocalSheetDataFromJson(string jsonString, string targetSheetName) { }

	// RVA: 0x2BA6490 Offset: 0x2BA6490 VA: 0x2BA6490
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19421
{

	// Fields
	public static readonly LocalDatabase.<>c <>9; // 0x0
	public static ImporterFunc<double, float> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x2BA6498 Offset: 0x2BA6498 VA: 0x2BA6498
	private static void .cctor() { }

	// RVA: 0x2BA64FC Offset: 0x2BA64FC VA: 0x2BA64FC
	public void .ctor() { }

	// RVA: 0x2BA6504 Offset: 0x2BA6504 VA: 0x2BA6504
	internal float <ParseLocalSheetDataFromJson>b__7_0(double input) { }
}
