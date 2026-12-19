// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BEDataManager : SingletonModule<BEDataManager> // TypeDefIndex: 13905
{

	// Fields
	public static bool DebugShowUnsafeBlock; // 0x0
	private static string m_DebugSourceText; // 0x8
	private ECADescriptionData m_DescriptionData; // 0x18
	public readonly List<string> BasicVarType; // 0x20
	public static HashSet<string> TweenableTypes; // 0x10
	public static readonly HashSet<string> PropertyFactorAPI; // 0x18
	public static readonly HashSet<string> RefTypeBlockName; // 0x20
	public static readonly HashSet<string> SupportContinuousOperationArithmeticType; // 0x28
	public static readonly HashSet<string> ResourceSelectEnumType; // 0x30
	private static bool m_IsLoadManually; // 0x38

	// Properties
	public static string DebugSourceText { get; }
	public ECADescriptionData DescriptionData { get; }

	// Methods

	// RVA: 0x6D9B898 Offset: 0x6D9B898 VA: 0x6D9B898
	public static string get_DebugSourceText() { }

	// RVA: 0x6D9B93C Offset: 0x6D9B93C VA: 0x6D9B93C
	public ECADescriptionData get_DescriptionData() { }

	// RVA: 0x6D9B994 Offset: 0x6D9B994 VA: 0x6D9B994
	public static void LoadManually(string sourceTxt) { }

	// RVA: 0x6D9BF14 Offset: 0x6D9BF14 VA: 0x6D9BF14 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x6D9BF9C Offset: 0x6D9BF9C VA: 0x6D9BF9C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x6D9BA64 Offset: 0x6D9BA64 VA: 0x6D9BA64
	public void LoadMainDescriptionData(string sourceStr = "", bool buildImmediately = true) { }

	// RVA: 0x6D9C070 Offset: 0x6D9C070 VA: 0x6D9C070
	public void InitDescriptionFile() { }

	// RVA: 0x6D9C0CC Offset: 0x6D9C0CC VA: 0x6D9C0CC
	public void LoadAdditionalDescription(string sourceTxt) { }

	// RVA: 0x6D9C1CC Offset: 0x6D9C1CC VA: 0x6D9C1CC
	public UGCVarValueDataV2 ParseValueData(ECADefineBase data, string type) { }

	// RVA: 0x6D9C27C Offset: 0x6D9C27C VA: 0x6D9C27C
	public void GetEventLstByOwnerType(ref List<string> eventNames, string owner) { }

	// RVA: 0x6D9AEA0 Offset: 0x6D9AEA0 VA: 0x6D9AEA0
	public ECAVarTypeDefine GetVarTypeDefine(string varName) { }

	// RVA: 0x6D9C32C Offset: 0x6D9C32C VA: 0x6D9C32C
	public List<ECADefineBase> GetEntityProperties(string entityName, bool writablePropertyOnly, bool includeCustomProperty = true) { }

	// RVA: 0x6D9C3E8 Offset: 0x6D9C3E8 VA: 0x6D9C3E8
	public string GetPropertyValueType(string entityType, long propertyIndex, bool excludeReadOnly) { }

	// RVA: 0x6D9C4A4 Offset: 0x6D9C4A4 VA: 0x6D9C4A4
	public ECADefineBase PropertyDataToDefineData(string entityType, NEFHMBFIPBK pData, int idx) { }

	// RVA: 0x6D9C560 Offset: 0x6D9C560 VA: 0x6D9C560
	public List<ECAVarTypeDefine> GetEntityTypeDefineList() { }

	// RVA: 0x6D9C618 Offset: 0x6D9C618 VA: 0x6D9C618
	public List<ECAVarTypeDefine> GetAllTypeList() { }

	// RVA: 0x6D9C6D0 Offset: 0x6D9C6D0 VA: 0x6D9C6D0
	public ECAVarTypeDefine GetTypeDefine(long id) { }

	// RVA: 0x6D9C768 Offset: 0x6D9C768 VA: 0x6D9C768
	public ECAEventDefine GetCustomEvent(string eventName) { }

	// RVA: 0x6D9C800 Offset: 0x6D9C800 VA: 0x6D9C800
	public List<ECAEventDefine> GetAllCustomEvents() { }

	// RVA: 0x6D9C8B8 Offset: 0x6D9C8B8 VA: 0x6D9C8B8
	public bool IsEventObsolete(UGCBlockConfigData configData) { }

	// RVA: 0x6D9C9A0 Offset: 0x6D9C9A0 VA: 0x6D9C9A0
	public bool IsActionObsolete(UGCBlockConfigData configData) { }

	// RVA: 0x6D9CA88 Offset: 0x6D9CA88 VA: 0x6D9CA88
	public bool IsDataObsolete(UGCBlockConfigData configData) { }

	// RVA: 0x6D9CB70 Offset: 0x6D9CB70 VA: 0x6D9CB70
	public bool IsEnumTypeObsolete(string enumType) { }

	// RVA: 0x6D9CC08 Offset: 0x6D9CC08 VA: 0x6D9CC08
	public bool IsEnumObsolete(string enumType, string enumStrVal, long enumIntVal, out ECADefineBase enumItemDef) { }

	// RVA: 0x6D9CCDC Offset: 0x6D9CCDC VA: 0x6D9CCDC
	public long GetTypeId(string typeName) { }

	// RVA: 0x6D9CD74 Offset: 0x6D9CD74 VA: 0x6D9CD74
	public bool CheckIsAssignable(string definedType, string assignedType) { }

	// RVA: 0x6D9CE24 Offset: 0x6D9CE24 VA: 0x6D9CE24
	public bool IsList(string valueType) { }

	// RVA: 0x6D9CEBC Offset: 0x6D9CEBC VA: 0x6D9CEBC
	public string GetEnumValueType(string enumType) { }

	// RVA: 0x6D9CF54 Offset: 0x6D9CF54 VA: 0x6D9CF54
	public bool IsChildTypeOf(string childType, string baseType) { }

	// RVA: 0x6D9D004 Offset: 0x6D9D004 VA: 0x6D9D004
	public bool IsTypeOf(string targetType, string baseType) { }

	// RVA: 0x6D9D0B4 Offset: 0x6D9D0B4 VA: 0x6D9D0B4
	public string GetGenericElementType(string genericType, int index) { }

	// RVA: 0x6D9D164 Offset: 0x6D9D164 VA: 0x6D9D164
	public bool IsItemDefineObsolete(ECADefineBase def) { }

	// RVA: 0x6D9D248 Offset: 0x6D9D248 VA: 0x6D9D248
	public bool IsItemPropertyReadOnly(ECADefineBase def) { }

	// RVA: 0x6D9D300 Offset: 0x6D9D300 VA: 0x6D9D300
	public static string PropertyIndexToPropertyName(string entityType, long propertyIndex) { }

	// RVA: 0x6D9D58C Offset: 0x6D9D58C VA: 0x6D9D58C
	public void .ctor() { }

	// RVA: 0x6D9DB78 Offset: 0x6D9DB78 VA: 0x6D9DB78
	private static void .cctor() { }
}
