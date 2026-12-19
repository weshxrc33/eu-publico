// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ECADescriptionData // TypeDefIndex: 13904
{

	// Fields
	private ECADescriptionFile ECADescrFile; // 0x10
	private List<ECAVarTypeDefine> EntityTypeList; // 0x18
	private Dictionary<string, List<ECADefineBase>> EntityPropertyDic; // 0x20
	private HashSet<string> BasicTypeSet; // 0x28
	private List<ECAVarTypeDefine> AllVarType; // 0x30
	private List<ECAEventDefine> AllEvents; // 0x38
	private List<ECAEventDefine> CustomEvents; // 0x40

	// Methods

	// RVA: 0x6D96E40 Offset: 0x6D96E40 VA: 0x6D96E40
	public ECADescriptionFile GetECADescriptionFile() { }

	// RVA: 0x6D96E98 Offset: 0x6D96E98 VA: 0x6D96E98
	public void Init(string sourceText) { }

	// RVA: 0x6D96FF8 Offset: 0x6D96FF8 VA: 0x6D96FF8
	public void InitDescriptionFile() { }

	// RVA: 0x6D97CAC Offset: 0x6D97CAC VA: 0x6D97CAC
	public void Clear(bool unloadMain = false) { }

	// RVA: 0x6D979BC Offset: 0x6D979BC VA: 0x6D979BC
	private void ClearSelf() { }

	// RVA: 0x6D97DFC Offset: 0x6D97DFC VA: 0x6D97DFC
	public void LoadAdditional(string sourceText) { }

	// RVA: 0x6D97D8C Offset: 0x6D97D8C VA: 0x6D97D8C
	public void UnloadAdditionals() { }

	// RVA: 0x6D97E78 Offset: 0x6D97E78 VA: 0x6D97E78
	public UGCVarValueDataV2 ParseValueData(ECADefineBase data, string type) { }

	[IDTag(0)]
	// RVA: 0x6D97F6C Offset: 0x6D97F6C VA: 0x6D97F6C
	public void GetEventLstByOwnerType(ref List<string> eventNames, string owner) { }

	[IDTag(1)]
	// RVA: 0x6D9825C Offset: 0x6D9825C VA: 0x6D9825C
	public List<string> GetEventLstByOwnerType(string owner) { }

	// RVA: 0x6D97B50 Offset: 0x6D97B50 VA: 0x6D97B50
	public ECAVarTypeDefine GetVarTypeDefine(string varName) { }

	// RVA: 0x6D98338 Offset: 0x6D98338 VA: 0x6D98338
	public List<long> ExpandTypeID2ComponentIds(string entityName) { }

	[IDTag(1)]
	// RVA: 0x6D986EC Offset: 0x6D986EC VA: 0x6D986EC
	public List<ECADefineBase> GetEntityProperties(string entityName, bool writablePropertyOnly, bool includeCustomProperty = true) { }

	[IDTag(0)]
	// RVA: 0x6D987EC Offset: 0x6D987EC VA: 0x6D987EC
	public void GetEntityProperties(ref List<ECADefineBase> properties, string entityName, bool writablePropertyOnly, bool includeCustomProperty = true) { }

	// RVA: 0x6D98A8C Offset: 0x6D98A8C VA: 0x6D98A8C
	public List<ECADefineBase> GetCustomEntityProperties(string entityName) { }

	// RVA: 0x6D99218 Offset: 0x6D99218 VA: 0x6D99218
	public bool IsItemDefineObsolete(ECADefineBase def) { }

	// RVA: 0x6D9929C Offset: 0x6D9929C VA: 0x6D9929C
	public ECADefineBase GetPropertyByPropertyIndex(string entityType, long propertyIndex, bool excludeReadOnly) { }

	// RVA: 0x6D99434 Offset: 0x6D99434 VA: 0x6D99434
	public string GetPropertyValueType(string entityType, long propertyIndex, bool excludeReadOnly) { }

	// RVA: 0x6D9953C Offset: 0x6D9953C VA: 0x6D9953C
	public ECADefineBase GetPropertyByName(string entityType, string propertyName, bool excludeReadOnly) { }

	// RVA: 0x6D996E0 Offset: 0x6D996E0 VA: 0x6D996E0
	public string GetPropertyValueTypeByPropertyValue(string propertyValue, bool excludeReadOnly) { }

	// RVA: 0x6D99830 Offset: 0x6D99830 VA: 0x6D99830
	public string GetValueType(ECADefineBase define) { }

	// RVA: 0x6D99768 Offset: 0x6D99768 VA: 0x6D99768
	public ECADefineBase GetPropertyByPropertyValue(string propertyValue, bool excludeReadOnly) { }

	// RVA: 0x6D990B4 Offset: 0x6D990B4 VA: 0x6D990B4
	public ECADefineBase PropertyDataToDefineData(string entityType, NEFHMBFIPBK pData, int idx) { }

	// RVA: 0x6D99ABC Offset: 0x6D99ABC VA: 0x6D99ABC
	public List<ECAVarTypeDefine> GetEntityTypeDefineList() { }

	// RVA: 0x6D99B14 Offset: 0x6D99B14 VA: 0x6D99B14
	public List<ECAVarTypeDefine> GetAllTypeList() { }

	// RVA: 0x6D99B6C Offset: 0x6D99B6C VA: 0x6D99B6C
	public ECAVarTypeDefine GetTypeDefine(long id) { }

	// RVA: 0x6D99C8C Offset: 0x6D99C8C VA: 0x6D99C8C
	public string TypeIdToName(long id) { }

	// RVA: 0x6D99D4C Offset: 0x6D99D4C VA: 0x6D99D4C
	public ECAEventDefine GetCustomEvent(string eventName) { }

	// RVA: 0x6D99E78 Offset: 0x6D99E78 VA: 0x6D99E78
	public List<ECAEventDefine> GetAllCustomEvents() { }

	[IDTag(1)]
	// RVA: 0x6D99ED0 Offset: 0x6D99ED0 VA: 0x6D99ED0
	public bool IsEventObsolete(UGCBlockConfigData configData) { }

	[IDTag(0)]
	// RVA: 0x6D99F58 Offset: 0x6D99F58 VA: 0x6D99F58
	private bool IsEventObsolete(string eventName) { }

	[IDTag(1)]
	// RVA: 0x6D9A09C Offset: 0x6D9A09C VA: 0x6D9A09C
	public bool IsActionObsolete(UGCBlockConfigData configData) { }

	[IDTag(0)]
	// RVA: 0x6D9A124 Offset: 0x6D9A124 VA: 0x6D9A124
	private bool IsActionObsolete(string actionName) { }

	[IDTag(1)]
	// RVA: 0x6D9A25C Offset: 0x6D9A25C VA: 0x6D9A25C
	public bool IsDataObsolete(UGCBlockConfigData configData) { }

	[IDTag(0)]
	// RVA: 0x6D9A2E4 Offset: 0x6D9A2E4 VA: 0x6D9A2E4
	private bool IsDataObsolete(string dataName) { }

	// RVA: 0x6D9A41C Offset: 0x6D9A41C VA: 0x6D9A41C
	public bool IsEnumTypeObsolete(string enumType) { }

	// RVA: 0x6D9A4CC Offset: 0x6D9A4CC VA: 0x6D9A4CC
	private bool IsUGCSelectorResObsolete(string enumType, string enumStrVar, int enumIntVar) { }

	// RVA: 0x6D9AB1C Offset: 0x6D9AB1C VA: 0x6D9AB1C
	public bool IsEnumObsolete(string enumType, string enumStrVal, long enumIntVal, out ECADefineBase enumItemDef) { }

	// RVA: 0x6D998EC Offset: 0x6D998EC VA: 0x6D998EC
	public long GetTypeId(string typeName) { }

	// RVA: 0x6D9AF38 Offset: 0x6D9AF38 VA: 0x6D9AF38
	public bool CheckIsAssignable(string definedType, string assignedType) { }

	// RVA: 0x6D9AFE0 Offset: 0x6D9AFE0 VA: 0x6D9AFE0
	public bool IsList(string valueType) { }

	// RVA: 0x6D9B068 Offset: 0x6D9B068 VA: 0x6D9B068
	public string GetEnumValueType(string enumType) { }

	// RVA: 0x6D9B2D0 Offset: 0x6D9B2D0 VA: 0x6D9B2D0
	public bool IsChildTypeOf(string childType, string baseType) { }

	// RVA: 0x6D9B1E4 Offset: 0x6D9B1E4 VA: 0x6D9B1E4
	public bool IsTypeOf(string targetType, string baseType) { }

	// RVA: 0x6D9B398 Offset: 0x6D9B398 VA: 0x6D9B398
	public string GetGenericElementType(string genericType, int index) { }

	// RVA: 0x6D9B4D8 Offset: 0x6D9B4D8 VA: 0x6D9B4D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 13897
{

	// Fields
	public static readonly ECADescriptionData.<>c <>9; // 0x0
	public static Predicate<ECADefineBase> <>9__20_0; // 0x8

	// Methods

	// RVA: 0x6D9B6A8 Offset: 0x6D9B6A8 VA: 0x6D9B6A8
	private static void .cctor() { }

	// RVA: 0x6D9B70C Offset: 0x6D9B70C VA: 0x6D9B70C
	public void .ctor() { }

	// RVA: 0x6D9B714 Offset: 0x6D9B714 VA: 0x6D9B714
	internal bool <GetEntityProperties>b__20_0(ECADefineBase e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 13898
{

	// Fields
	public long propertyIndex; // 0x10

	// Methods

	// RVA: 0x6D9942C Offset: 0x6D9942C VA: 0x6D9942C
	public void .ctor() { }

	// RVA: 0x6D9B778 Offset: 0x6D9B778 VA: 0x6D9B778
	internal bool <GetPropertyByPropertyIndex>b__0(ECADefineBase e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 13899
{

	// Fields
	public string propertyName; // 0x10

	// Methods

	// RVA: 0x6D996D8 Offset: 0x6D996D8 VA: 0x6D996D8
	public void .ctor() { }

	// RVA: 0x6D9B79C Offset: 0x6D9B79C VA: 0x6D9B79C
	internal bool <GetPropertyByName>b__0(ECADefineBase e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 13900
{

	// Fields
	public long id; // 0x10

	// Methods

	// RVA: 0x6D99C84 Offset: 0x6D99C84 VA: 0x6D99C84
	public void .ctor() { }

	// RVA: 0x6D9B7C0 Offset: 0x6D9B7C0 VA: 0x6D9B7C0
	internal bool <GetTypeDefine>b__0(ECAVarTypeDefine e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 13901
{

	// Fields
	public string eventName; // 0x10

	// Methods

	// RVA: 0x6D99E70 Offset: 0x6D99E70 VA: 0x6D99E70
	public void .ctor() { }

	// RVA: 0x6D9B7E4 Offset: 0x6D9B7E4 VA: 0x6D9B7E4
	internal bool <GetCustomEvent>b__0(ECAEventDefine e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 13902
{

	// Fields
	public string enumStrVar; // 0x10
	public int enumIntVar; // 0x18

	// Methods

	// RVA: 0x6D9AB14 Offset: 0x6D9AB14 VA: 0x6D9AB14
	public void .ctor() { }

	// RVA: 0x6D9B808 Offset: 0x6D9B808 VA: 0x6D9B808
	internal bool <IsUGCSelectorResObsolete>b__0(GNLMCDANCJO x) { }

	// RVA: 0x6D9B82C Offset: 0x6D9B82C VA: 0x6D9B82C
	internal bool <IsUGCSelectorResObsolete>b__1(GNLMCDANCJO x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 13903
{

	// Fields
	public string enumStrVal; // 0x10
	public long enumIntVal; // 0x18

	// Methods

	// RVA: 0x6D9AE98 Offset: 0x6D9AE98 VA: 0x6D9AE98
	public void .ctor() { }

	// RVA: 0x6D9B850 Offset: 0x6D9B850 VA: 0x6D9B850
	internal bool <IsEnumObsolete>b__0(ECADefineBase e) { }

	// RVA: 0x6D9B874 Offset: 0x6D9B874 VA: 0x6D9B874
	internal bool <IsEnumObsolete>b__1(ECADefineBase e) { }
}
