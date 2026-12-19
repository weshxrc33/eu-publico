// Dll : ECAPackage.dll
// Namespace: ECAPackage
[Serializable]
public class ECADescriptionFile // TypeDefIndex: 44037
{

	// Fields
	public static ECADescriptionFile CurrentDescriptionFile; // 0x0
	public ECADescriptionTexts Texts; // 0x10
	public ECAPRIDefineMode PRIDefineMode; // 0x18
	public List<ECAPRIDefine> PRIDefines; // 0x20
	private HashSet<string> tempEventSets; // 0x28
	private List<ECAVarTypeDefine> cacheElements; // 0x30
	private static char[] chars; // 0x8
	private static char[] charsFormalLogic; // 0x10
	protected bool allowAccept; // 0x38
	private Dictionary<string, ECAVarTypeDefine> varTypes; // 0x40
	public Dictionary<string, ECAEventDefine> events; // 0x48
	public Dictionary<string, ECAActionDefine> actions; // 0x50
	public Dictionary<string, ECAVariableDefine> variables; // 0x58
	public Dictionary<string, List<string>> event_ownertypes; // 0x60
	public Dictionary<string, List<string>> ownertype_events; // 0x68
	private Dictionary<string, ECAVarTypeDefine> m_typeWithBase; // 0x70
	private Dictionary<string, ECAVarTypeDefine> m_typeNoBase; // 0x78
	private HashSet<string> temp_hashes; // 0x80
	public List<ECAVarTypeDefine> enumTypes; // 0x88
	public List<ECAVarTypeDefine> EntityTypes; // 0x90
	public ECAVarTypeDefine voidType; // 0x98
	public ECAVarTypeDefine unknownType; // 0xA0
	private ECADescriptionFile.Setups setups; // 0xA8
	[CompilerGenerated]
	private ECAVarTypeDefine <nullType>k__BackingField; // 0xB0
	[CompilerGenerated]
	private ECAVarTypeDefine <anyType>k__BackingField; // 0xB8
	[CompilerGenerated]
	private ECAVarTypeDefine <objectType>k__BackingField; // 0xC0
	[CompilerGenerated]
	private ECAVarTypeDefine <entityType>k__BackingField; // 0xC8
	[CompilerGenerated]
	private ECAVarTypeDefine <boolType>k__BackingField; // 0xD0
	[CompilerGenerated]
	private ECAVarTypeDefine <intType>k__BackingField; // 0xD8
	[CompilerGenerated]
	private ECAVarTypeDefine <floatType>k__BackingField; // 0xE0
	[CompilerGenerated]
	private ECAVarTypeDefine <stringType>k__BackingField; // 0xE8
	[CompilerGenerated]
	private ECAVarTypeDefine <arrayType>k__BackingField; // 0xF0
	[CompilerGenerated]
	private ECAVarTypeDefine <numberType>k__BackingField; // 0xF8
	[CompilerGenerated]
	private ECAVarTypeDefine <typeType>k__BackingField; // 0x100
	[CompilerGenerated]
	private ECAVarTypeDefine <listGenericType>k__BackingField; // 0x108
	[CompilerGenerated]
	private ECAVarTypeDefine <GlobalEntityType>k__BackingField; // 0x110
	[CompilerGenerated]
	private ECAVarTypeDefine <vector3Type>k__BackingField; // 0x118
	[CompilerGenerated]
	private ECAVarTypeDefine <vector2Type>k__BackingField; // 0x120
	protected IFormalLogicAdapter m_FormalLogicAdaptor; // 0x128
	protected IAssetGUIDProxy m_FindGraphProxy; // 0x130
	protected ILocalizeProxy m_LocalizeProxy; // 0x138
	protected IDebugProxy m_DebugProxy; // 0x140
	protected IJsonProxy m_JsonProxy; // 0x148

	// Properties
	public Dictionary<string, ECAVarTypeDefine> VarTypes { get; }
	public ECAVarTypeDefine nullType { get; set; }
	public ECAVarTypeDefine anyType { get; set; }
	public ECAVarTypeDefine objectType { get; set; }
	public ECAVarTypeDefine entityType { get; set; }
	public ECAVarTypeDefine boolType { get; set; }
	public ECAVarTypeDefine intType { get; set; }
	public ECAVarTypeDefine floatType { get; set; }
	public ECAVarTypeDefine stringType { get; set; }
	public ECAVarTypeDefine arrayType { get; set; }
	public ECAVarTypeDefine numberType { get; set; }
	public ECAVarTypeDefine typeType { get; set; }
	public ECAVarTypeDefine listGenericType { get; set; }
	public ECAVarTypeDefine GlobalEntityType { get; set; }
	public ECAVarTypeDefine vector3Type { get; set; }
	public ECAVarTypeDefine vector2Type { get; set; }
	public IFormalLogicAdapter FormalLogicAdaptor { get; }

	// Methods

	// RVA: 0x7808340 Offset: 0x7808340 VA: 0x7808340
	public void .ctor() { }

	// RVA: 0x7808BE8 Offset: 0x7808BE8 VA: 0x7808BE8 Slot: 4
	public virtual bool Load(string text) { }

	// RVA: 0x7809BA0 Offset: 0x7809BA0 VA: 0x7809BA0 Slot: 5
	public virtual bool LoadAdditional(string text) { }

	// RVA: 0x7809CF4 Offset: 0x7809CF4 VA: 0x7809CF4 Slot: 6
	public virtual bool UnloadAdditionals() { }

	// RVA: 0x780AD2C Offset: 0x780AD2C VA: 0x780AD2C
	protected void GenerateTypeEnums() { }

	// RVA: 0x780B4BC Offset: 0x780B4BC VA: 0x780B4BC
	protected void VisitBases(ECAVarTypeDefine varType) { }

	// RVA: 0x780BA64 Offset: 0x780BA64 VA: 0x780BA64
	private void addBaseTypeToBases(ECAVarTypeDefine varType, ECAVarTypeDefine baseType) { }

	// RVA: 0x7808E7C Offset: 0x7808E7C VA: 0x7808E7C
	protected void postLoad() { }

	// RVA: 0x780C0CC Offset: 0x780C0CC VA: 0x780C0CC
	public void RefreshCustomPRI(ECAPRIDefine priDefine) { }

	// RVA: 0x780C50C Offset: 0x780C50C VA: 0x780C50C
	public ECAEventDefine GetEventDefine(string eventName) { }

	// RVA: 0x780C588 Offset: 0x780C588 VA: 0x780C588
	public ECAEventDefine FindEventDefine(string eventName, string graphOwnerType) { }

	// RVA: 0x780C820 Offset: 0x780C820 VA: 0x780C820
	public List<ECAEventDefine> GetEventsByOwnerType(string ownerType, bool includeGlobal = true) { }

	// RVA: 0x780C8F0 Offset: 0x780C8F0 VA: 0x780C8F0
	public List<ECAEventDefine> GetEventsByOwnerType(ref List<ECAEventDefine> ret, string ownerType, bool includeGlobal = true) { }

	// RVA: 0x780CB14 Offset: 0x780CB14 VA: 0x780CB14
	private void addEventsToList(List<ECAEventDefine> ret, string owntype) { }

	// RVA: 0x7804F30 Offset: 0x7804F30 VA: 0x7804F30
	public ECAVarTypeDefine getType(string typeName) { }

	// RVA: 0x780CE34 Offset: 0x780CE34 VA: 0x780CE34
	protected ECAVarTypeDefine CheckNextVarType(string typeName, ref int Idx) { }

	// RVA: 0x780D990 Offset: 0x780D990 VA: 0x780D990
	public ECAVarTypeDefine GetGenericVarType(ECAVarTypeDefine generic, ECAVarTypeDefine T0, ECAVarTypeDefine[] Ts) { }

	// RVA: 0x780DF48 Offset: 0x780DF48 VA: 0x780DF48
	public ECAVarTypeDefine GetVarTypeFromWord(string wordVarType) { }

	// RVA: 0x7803F9C Offset: 0x7803F9C VA: 0x7803F9C
	public ECAVarTypeDefine GetVarType(string typeName) { }

	// RVA: 0x780E054 Offset: 0x780E054 VA: 0x780E054
	private string normalizeTypeName(string typeName) { }

	// RVA: 0x780E188 Offset: 0x780E188 VA: 0x780E188
	private ECAVarTypeDefine analyzeGenericType(string typeName) { }

	// RVA: 0x780E534 Offset: 0x780E534 VA: 0x780E534
	public bool TryGetVarType(string typeName, out ECAVarTypeDefine ret) { }

	// RVA: 0x780E570 Offset: 0x780E570 VA: 0x780E570
	public bool CheckFinalSelfAcceptable(ECAVarTypeDefine definedType, ECAVarTypeDefine assignedType) { }

	// RVA: 0x780B3F4 Offset: 0x780B3F4 VA: 0x780B3F4
	public bool CheckIsExtention(ECAVarTypeDefine definedType, ECAVarTypeDefine assignedType) { }

	// RVA: 0x7810D58 Offset: 0x7810D58 VA: 0x7810D58
	public bool CheckIsAssignable(ECAVarTypeDefine definedType, ECAVarTypeDefine assignedType, bool optional, bool allowAccept) { }

	// RVA: 0x7810D84 Offset: 0x7810D84 VA: 0x7810D84
	public bool CheckIsAssignable(ECAVarTypeDefine definedType, ECAVarTypeDefine assignedType, bool optional = true) { }

	// RVA: 0x7810E90 Offset: 0x7810E90 VA: 0x7810E90
	public long GetTypeID(ECAVarTypeDefine inType) { }

	// RVA: 0x7811024 Offset: 0x7811024 VA: 0x7811024
	public bool IsArray(ECAVarTypeDefine varType) { }

	// RVA: 0x7803F24 Offset: 0x7803F24 VA: 0x7803F24
	public void DefineType(string name, ECAVarTypeDefine varType) { }

	// RVA: 0x78110B0 Offset: 0x78110B0 VA: 0x78110B0
	public Dictionary<string, ECAVarTypeDefine> get_VarTypes() { }

	// RVA: 0x780E908 Offset: 0x780E908 VA: 0x780E908
	public ECAVarTypeDefine GetFormalLogicNoBases(string typeName) { }

	// RVA: 0x78110B8 Offset: 0x78110B8 VA: 0x78110B8
	private ECAVarTypeDefine hidebasesInAnds(ECAFormalLogic formallogic) { }

	// RVA: 0x780ECCC Offset: 0x780ECCC VA: 0x780ECCC
	public ECAVarTypeDefine GetFormalLogicWithBases(string typeName) { }

	[CompilerGenerated]
	// RVA: 0x78117DC Offset: 0x78117DC VA: 0x78117DC
	public ECAVarTypeDefine get_nullType() { }

	[CompilerGenerated]
	// RVA: 0x78117E4 Offset: 0x78117E4 VA: 0x78117E4
	private void set_nullType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x78117EC Offset: 0x78117EC VA: 0x78117EC
	public ECAVarTypeDefine get_anyType() { }

	[CompilerGenerated]
	// RVA: 0x78117F4 Offset: 0x78117F4 VA: 0x78117F4
	private void set_anyType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x78117FC Offset: 0x78117FC VA: 0x78117FC
	public ECAVarTypeDefine get_objectType() { }

	[CompilerGenerated]
	// RVA: 0x7811804 Offset: 0x7811804 VA: 0x7811804
	private void set_objectType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x781180C Offset: 0x781180C VA: 0x781180C
	public ECAVarTypeDefine get_entityType() { }

	[CompilerGenerated]
	// RVA: 0x7811814 Offset: 0x7811814 VA: 0x7811814
	private void set_entityType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x781181C Offset: 0x781181C VA: 0x781181C
	public ECAVarTypeDefine get_boolType() { }

	[CompilerGenerated]
	// RVA: 0x7811824 Offset: 0x7811824 VA: 0x7811824
	private void set_boolType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x781182C Offset: 0x781182C VA: 0x781182C
	public ECAVarTypeDefine get_intType() { }

	[CompilerGenerated]
	// RVA: 0x7811834 Offset: 0x7811834 VA: 0x7811834
	private void set_intType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x781183C Offset: 0x781183C VA: 0x781183C
	public ECAVarTypeDefine get_floatType() { }

	[CompilerGenerated]
	// RVA: 0x7811844 Offset: 0x7811844 VA: 0x7811844
	private void set_floatType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x781184C Offset: 0x781184C VA: 0x781184C
	public ECAVarTypeDefine get_stringType() { }

	[CompilerGenerated]
	// RVA: 0x7811854 Offset: 0x7811854 VA: 0x7811854
	private void set_stringType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x781185C Offset: 0x781185C VA: 0x781185C
	public ECAVarTypeDefine get_arrayType() { }

	[CompilerGenerated]
	// RVA: 0x7811864 Offset: 0x7811864 VA: 0x7811864
	private void set_arrayType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x781186C Offset: 0x781186C VA: 0x781186C
	public ECAVarTypeDefine get_numberType() { }

	[CompilerGenerated]
	// RVA: 0x7811874 Offset: 0x7811874 VA: 0x7811874
	private void set_numberType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x781187C Offset: 0x781187C VA: 0x781187C
	public ECAVarTypeDefine get_typeType() { }

	[CompilerGenerated]
	// RVA: 0x7811884 Offset: 0x7811884 VA: 0x7811884
	private void set_typeType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x7811890 Offset: 0x7811890 VA: 0x7811890
	public ECAVarTypeDefine get_listGenericType() { }

	[CompilerGenerated]
	// RVA: 0x7811898 Offset: 0x7811898 VA: 0x7811898
	private void set_listGenericType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x78118A4 Offset: 0x78118A4 VA: 0x78118A4
	public ECAVarTypeDefine get_GlobalEntityType() { }

	[CompilerGenerated]
	// RVA: 0x78118AC Offset: 0x78118AC VA: 0x78118AC
	private void set_GlobalEntityType(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x78118B8 Offset: 0x78118B8 VA: 0x78118B8
	public ECAVarTypeDefine get_vector3Type() { }

	[CompilerGenerated]
	// RVA: 0x78118C0 Offset: 0x78118C0 VA: 0x78118C0
	private void set_vector3Type(ECAVarTypeDefine value) { }

	[CompilerGenerated]
	// RVA: 0x78118CC Offset: 0x78118CC VA: 0x78118CC
	public ECAVarTypeDefine get_vector2Type() { }

	[CompilerGenerated]
	// RVA: 0x78118D4 Offset: 0x78118D4 VA: 0x78118D4
	private void set_vector2Type(ECAVarTypeDefine value) { }

	// RVA: 0x7808E6C Offset: 0x7808E6C VA: 0x7808E6C
	private void InitDefaultTypes() { }

	// RVA: 0x780BC74 Offset: 0x780BC74 VA: 0x780BC74
	private void FinalizeDefaultType() { }

	// RVA: 0x78118E0 Offset: 0x78118E0 VA: 0x78118E0
	private ECAVarTypeDefine finalizeDefaultType(string setupKey) { }

	// RVA: 0x7804DB4 Offset: 0x7804DB4 VA: 0x7804DB4
	public void Setup(ECADefineBase defineBase) { }

	// RVA: 0x7811C84 Offset: 0x7811C84 VA: 0x7811C84
	public IFormalLogicAdapter get_FormalLogicAdaptor() { }

	// RVA: 0x7811C8C Offset: 0x7811C8C VA: 0x7811C8C
	public void Log(string s) { }

	// RVA: 0x780E450 Offset: 0x780E450 VA: 0x780E450
	public void LogError(string s, Exception exception) { }

	// RVA: 0x7811D58 Offset: 0x7811D58 VA: 0x7811D58
	public void Assert(bool condition, string message) { }

	// RVA: 0x7811E3C Offset: 0x7811E3C VA: 0x7811E3C
	public void SetDebugProxy(IDebugProxy proxy) { }

	// RVA: 0x7811E48 Offset: 0x7811E48 VA: 0x7811E48
	public void SetAssetGUIDProxy(IAssetGUIDProxy proxy) { }

	// RVA: 0x7811E54 Offset: 0x7811E54 VA: 0x7811E54
	public void SetLocalizeProxy(ILocalizeProxy proxy) { }

	// RVA: 0x7811E60 Offset: 0x7811E60 VA: 0x7811E60
	public void SetJsonProxy(IJsonProxy proxy) { }

	// RVA: 0x7811E6C Offset: 0x7811E6C VA: 0x7811E6C
	public IECAAsset FindAsset(string guid) { }

	// RVA: 0x7811F3C Offset: 0x7811F3C VA: 0x7811F3C
	public string GetGUID(IECAAsset asset) { }

	// RVA: -1 Offset: -1
	public T JsonParse<T>(string json) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FD684 Offset: 0x78FD684 VA: 0x78FD684
	|-ECADescriptionFile.JsonParse<object>
	|
	|-RVA: 0x78FD7A0 Offset: 0x78FD7A0 VA: 0x78FD7A0
	|-ECADescriptionFile.JsonParse<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public string JsonStringify<T>(T obj, int option) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FD974 Offset: 0x78FD974 VA: 0x78FD974
	|-ECADescriptionFile.JsonStringify<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x7812010 Offset: 0x7812010 VA: 0x7812010
	public string Localize(string str) { }

	// RVA: 0x78052C4 Offset: 0x78052C4 VA: 0x78052C4
	public string Localize(StringSlice str) { }

	// RVA: 0x7812364 Offset: 0x7812364 VA: 0x7812364
	private static void .cctor() { }
}

// Dll : ECAPackage.dll
// Namespace: 
private class Setups : Dictionary<string, string> // TypeDefIndex: 44036
{

	// Methods

	// RVA: 0x78088A0 Offset: 0x78088A0 VA: 0x78088A0
	public void .ctor() { }
}
