// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public static class GraphUpgradeUtil // TypeDefIndex: 33710
{

	// Fields
	private static readonly List<Func<JsonData, bool>> GraphUpgradeFunctions; // 0x0
	private static readonly List<Func<SerializedGraph, bool>> GraphUpgradeFunctionsForSerMap; // 0x8
	public static Func<string, long, string> PropertyIndexToPropertyName; // 0x10

	// Methods

	[IDTag(4)]
	// RVA: 0x5A339D0 Offset: 0x5A339D0 VA: 0x5A339D0
	public static bool UpgradeProjectToCurrent(int editorVersionCode, byte[] sourceProjectData, out byte[] resultProjectData) { }

	[IDTag(2)]
	// RVA: 0x5A34148 Offset: 0x5A34148 VA: 0x5A34148
	public static bool UpgradeProjectToCurrent(int sourceGraphVersionCode, JsonData jsonData) { }

	[IDTag(3)]
	// RVA: 0x5A34488 Offset: 0x5A34488 VA: 0x5A34488
	public static bool UpgradeProjectToCurrent(JsonData jsonData) { }

	[IDTag(1)]
	// RVA: 0x5A349E0 Offset: 0x5A349E0 VA: 0x5A349E0
	public static void PreProcessIgnoreVersion(JsonData jsonData, string key) { }

	[IDTag(1)]
	// RVA: 0x5A35708 Offset: 0x5A35708 VA: 0x5A35708
	public static void MigrateDeprecatedVarType(JsonData jsonData, string key) { }

	[IDTag(0)]
	// RVA: 0x5A35878 Offset: 0x5A35878 VA: 0x5A35878
	public static void MigrateDeprecatedVarType(SerializedGraph serializedMap, string key) { }

	[IDTag(1)]
	// RVA: 0x5A35560 Offset: 0x5A35560 VA: 0x5A35560
	private static void MigrateDefLocalVarTypeEnum(JsonData jsonData) { }

	[IDTag(0)]
	// RVA: 0x5A359B0 Offset: 0x5A359B0 VA: 0x5A359B0
	public static bool UpgradeProjectToCurrent(int sourceGraphVersionCode, SerializedGraph serializedMap) { }

	[IDTag(1)]
	// RVA: 0x5A35CE4 Offset: 0x5A35CE4 VA: 0x5A35CE4
	public static bool UpgradeProjectToCurrent(SerializedGraph serializedMap) { }

	[IDTag(0)]
	// RVA: 0x5A36060 Offset: 0x5A36060 VA: 0x5A36060
	public static void PreProcessIgnoreVersion(SerializedGraph serializedMap, string key) { }

	[IDTag(0)]
	// RVA: 0x5A36C80 Offset: 0x5A36C80 VA: 0x5A36C80
	private static void MigrateDefLocalVarTypeEnum(SerializedGraph serializedMap) { }

	// RVA: -1 Offset: -1
	private static byte[] ToBytes<T>(T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7956030 Offset: 0x7956030 VA: 0x7956030
	|-GraphUpgradeUtil.ToBytes<object>
	|
	|-RVA: 0x79561F4 Offset: 0x79561F4 VA: 0x79561F4
	|-GraphUpgradeUtil.ToBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private static T ToObject<T>(byte[] bytes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79564F0 Offset: 0x79564F0 VA: 0x79564F0
	|-GraphUpgradeUtil.ToObject<object>
	|
	|-RVA: 0x79566F4 Offset: 0x79566F4 VA: 0x79566F4
	|-GraphUpgradeUtil.ToObject<__Il2CppFullySharedGenericType>
	*/

	[IDTag(1)]
	// RVA: 0x5A350F8 Offset: 0x5A350F8 VA: 0x5A350F8
	public static void UpgradePropertyIndexToPropertyValue(JsonData jsonData, int typeSelectorIndex, int propertySelectorIndex) { }

	[IDTag(0)]
	// RVA: 0x5A36914 Offset: 0x5A36914 VA: 0x5A36914
	public static void UpgradePropertyIndexToPropertyValue(SerializedGraph serializedMap, int typeSelectorIndex, int propertySelectorIndex) { }

	// RVA: 0x5A36DD4 Offset: 0x5A36DD4 VA: 0x5A36DD4
	private static void .cctor() { }
}
