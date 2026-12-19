// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class EditorEntityData // TypeDefIndex: 32971
{

	// Fields
	public const string ENTITYID_FOR_TYPE = "forType";
	private readonly Dictionary<int, List<OJHNAENLBIO>> m_EntityData; // 0x10
	public bool IsLoadTemplate; // 0x18
	public List<OJHNAENLBIO> TemplateEntityData; // 0x20
	public Dictionary<string, string> TemplateEntityMapping; // 0x28
	public HashSet<string> TempEntityIDs; // 0x30
	public HashSet<string> DeletedEntityIDs; // 0x38

	// Methods

	// RVA: 0x57B9968 Offset: 0x57B9968 VA: 0x57B9968
	public void .ctor() { }

	// RVA: 0x57B9B08 Offset: 0x57B9B08 VA: 0x57B9B08
	public bool ImportAllEntityDataForEditor(List<OJHNAENLBIO> dataToImport) { }

	// RVA: 0x57BA1B8 Offset: 0x57BA1B8 VA: 0x57BA1B8
	public void ClearGraphBinding(Func<string, bool> containsFunc) { }

	// RVA: 0x57BA5B8 Offset: 0x57BA5B8 VA: 0x57BA5B8
	public List<OJHNAENLBIO> ExportAllEntityDataForEditor() { }

	// RVA: 0x57BA96C Offset: 0x57BA96C VA: 0x57BA96C
	public List<HDDHALKMFOB> ExportAllEntityDataForRuntime() { }

	// RVA: 0x57BAF08 Offset: 0x57BAF08 VA: 0x57BAF08
	public bool AddEntity(string entityType, string entityID) { }

	// RVA: 0x57BB7D8 Offset: 0x57BB7D8 VA: 0x57BB7D8
	public bool RemoveEntity(string entityID) { }

	// RVA: 0x57BBBCC Offset: 0x57BBBCC VA: 0x57BBBCC
	public void MarkForDelete(string entityID) { }

	// RVA: 0x57BBCC4 Offset: 0x57BBCC4 VA: 0x57BBCC4
	public void MarkForUnDelete(string entityID) { }

	// RVA: 0x57BB9A8 Offset: 0x57BB9A8 VA: 0x57BB9A8
	private bool RemoveEntityInternal(List<OJHNAENLBIO> entityList, Func<OJHNAENLBIO, bool> selector) { }

	// RVA: 0x57BBEE4 Offset: 0x57BBEE4 VA: 0x57BBEE4
	public bool HasEntityOfType(string entityType) { }

	[IDTag(0)]
	// RVA: 0x57BB42C Offset: 0x57BB42C VA: 0x57BB42C
	public bool HasEntity(string entityType, string entityID) { }

	[IDTag(1)]
	// RVA: 0x57BC034 Offset: 0x57BC034 VA: 0x57BC034
	public bool HasEntity(string entityID) { }

	// RVA: 0x57B9DB4 Offset: 0x57B9DB4 VA: 0x57B9DB4
	public bool AddEntityData(OJHNAENLBIO entityData) { }

	// RVA: 0x57BB608 Offset: 0x57BB608 VA: 0x57BB608
	private void ExpandTypeID2Components(OJHNAENLBIO entityData) { }

	// RVA: 0x57BC200 Offset: 0x57BC200 VA: 0x57BC200
	public long[] GetExpandComponentsID(long[] typeIDs) { }

	// RVA: 0x57BC558 Offset: 0x57BC558 VA: 0x57BC558
	public OJHNAENLBIO GetEntityData(string entityID) { }

	// RVA: 0x57BC748 Offset: 0x57BC748 VA: 0x57BC748
	public List<OJHNAENLBIO> GetInstanceEntityData(string entityType) { }

	// RVA: 0x57BC89C Offset: 0x57BC89C VA: 0x57BC89C
	public List<OJHNAENLBIO> GetInstanceEntityDataByComponetID(long componentID) { }

	// RVA: 0x57BC9EC Offset: 0x57BC9EC VA: 0x57BC9EC
	public OJHNAENLBIO GetEntityDataOnType(string entityType) { }

	// RVA: 0x57BCB68 Offset: 0x57BCB68 VA: 0x57BCB68
	public List<OJHNAENLBIO> GetAllInstanceEntityDataForInstance() { }

	// RVA: 0x57B9C04 Offset: 0x57B9C04 VA: 0x57B9C04
	public void RemoveAllEntityData() { }

	// RVA: 0x57BBDBC Offset: 0x57BBDBC VA: 0x57BBDBC
	private int FindEntityInternal(List<OJHNAENLBIO> entityList, Func<OJHNAENLBIO, bool> selector) { }

	// RVA: 0x57BCC04 Offset: 0x57BCC04 VA: 0x57BCC04
	public bool AddBindingOnType(string entityType, string graphID) { }

	// RVA: 0x57BCD78 Offset: 0x57BCD78 VA: 0x57BCD78
	public bool AddBinding(string entityID, string graphID) { }

	// RVA: 0x57BCEEC Offset: 0x57BCEEC VA: 0x57BCEEC
	public bool RemoveBindingOnType(string entityType, string graphID) { }

	// RVA: 0x57BCFB4 Offset: 0x57BCFB4 VA: 0x57BCFB4
	public bool RemoveBinding(string entityID, string graphID) { }

	// RVA: 0x57BD07C Offset: 0x57BD07C VA: 0x57BD07C
	public bool HasAnyBinding(string entityID) { }

	// RVA: 0x57BD130 Offset: 0x57BD130 VA: 0x57BD130
	public OJHNAENLBIO GetTemplateEntityData(string graphID) { }

	// RVA: 0x57BD300 Offset: 0x57BD300 VA: 0x57BD300
	public OJHNAENLBIO GetOwnerEntityData(string graphID) { }

	// RVA: 0x57BD568 Offset: 0x57BD568 VA: 0x57BD568
	public List<ODCPFJOCICM> GetEntityCustomAttributes(string entityID) { }

	// RVA: 0x57BD6E8 Offset: 0x57BD6E8 VA: 0x57BD6E8
	public List<ODCPFJOCICM> GetInstanceEntityCustomAttributesByConfig(string entityID, HKGAMAIHOJG config) { }

	// RVA: 0x57BDAF8 Offset: 0x57BDAF8 VA: 0x57BDAF8
	public static string GetLevelObjectLogicEntityType(SceneEditPrefabConfigData prefabConfigData) { }

	// RVA: 0x57BDC84 Offset: 0x57BDC84 VA: 0x57BDC84
	public static string GetUniqueLogicEntityID() { }

	// RVA: 0x57BDE48 Offset: 0x57BDE48 VA: 0x57BDE48
	public static HDDHALKMFOB CloneEntityData(HDDHALKMFOB entityData) { }

	// RVA: 0x57BDF40 Offset: 0x57BDF40 VA: 0x57BDF40
	public void RemoveReduntEntities() { }

	// RVA: 0x57BE250 Offset: 0x57BE250 VA: 0x57BE250
	public bool AddComponent(string entityID, long componentID) { }

	// RVA: 0x57BE8F8 Offset: 0x57BE8F8 VA: 0x57BE8F8
	public bool RemoveComponent(string entityID, long componentID) { }

	// RVA: 0x57BE5BC Offset: 0x57BE5BC VA: 0x57BE5BC
	private void InitializeComponentRepDataItem(OJHNAENLBIO entityData, long componentID) { }

	// RVA: 0x57BEFD0 Offset: 0x57BEFD0 VA: 0x57BEFD0
	private SceneEditObjectBase CreateTemporaryObjectForInitialization(OJHNAENLBIO entityData) { }

	// RVA: 0x57BEC70 Offset: 0x57BEC70 VA: 0x57BEC70
	private void RemoveComponentRepDataItem(OJHNAENLBIO entityData, long componentID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ECategory // TypeDefIndex: 32960
{

	// Fields
	public int value__; // 0x0
	public const EditorEntityData.ECategory ForInstance = 0;
	public const EditorEntityData.ECategory ForType = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32961
{

	// Fields
	public static readonly EditorEntityData.<>c <>9; // 0x0
	public static Predicate<ODCPFJOCICM> <>9__38_0; // 0x8
	public static Func<NEFHMBFIPBK, long> <>9__39_0; // 0x10

	// Methods

	// RVA: 0x57BF0F4 Offset: 0x57BF0F4 VA: 0x57BF0F4
	private static void .cctor() { }

	// RVA: 0x57BF158 Offset: 0x57BF158 VA: 0x57BF158
	public void .ctor() { }

	// RVA: 0x57BF160 Offset: 0x57BF160 VA: 0x57BF160
	internal bool <GetEntityCustomAttributes>b__38_0(ODCPFJOCICM rep) { }

	// RVA: 0x57BF180 Offset: 0x57BF180 VA: 0x57BF180
	internal long <GetInstanceEntityCustomAttributesByConfig>b__39_0(NEFHMBFIPBK item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 32962
{

	// Fields
	public string entityID; // 0x10

	// Methods

	// RVA: 0x57BB9A0 Offset: 0x57BB9A0 VA: 0x57BB9A0
	public void .ctor() { }

	// RVA: 0x57BF198 Offset: 0x57BF198 VA: 0x57BF198
	internal bool <RemoveEntity>b__0(OJHNAENLBIO x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 32963
{

	// Fields
	public string entityType; // 0x10

	// Methods

	// RVA: 0x57BC024 Offset: 0x57BC024 VA: 0x57BC024
	public void .ctor() { }

	// RVA: 0x57BF1BC Offset: 0x57BF1BC VA: 0x57BF1BC
	internal bool <HasEntityOfType>b__0(OJHNAENLBIO x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 32964
{

	// Fields
	public string entityID; // 0x10
	public string entityType; // 0x18

	// Methods

	// RVA: 0x57BC02C Offset: 0x57BC02C VA: 0x57BC02C
	public void .ctor() { }

	// RVA: 0x57BF1E0 Offset: 0x57BF1E0 VA: 0x57BF1E0
	internal bool <HasEntity>b__0(OJHNAENLBIO x) { }

	// RVA: 0x57BF234 Offset: 0x57BF234 VA: 0x57BF234
	internal bool <HasEntity>b__1(OJHNAENLBIO x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 32965
{

	// Fields
	public string entityID; // 0x10

	// Methods

	// RVA: 0x57BC1F8 Offset: 0x57BC1F8 VA: 0x57BC1F8
	public void .ctor() { }

	// RVA: 0x57BF258 Offset: 0x57BF258 VA: 0x57BF258
	internal bool <HasEntity>b__0(OJHNAENLBIO x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 32966
{

	// Fields
	public string entityID; // 0x10

	// Methods

	// RVA: 0x57BC740 Offset: 0x57BC740 VA: 0x57BC740
	public void .ctor() { }

	// RVA: 0x57BF27C Offset: 0x57BF27C VA: 0x57BF27C
	internal bool <GetEntityData>b__0(OJHNAENLBIO x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 32967
{

	// Fields
	public string entityType; // 0x10

	// Methods

	// RVA: 0x57BC894 Offset: 0x57BC894 VA: 0x57BC894
	public void .ctor() { }

	// RVA: 0x57BF2A0 Offset: 0x57BF2A0 VA: 0x57BF2A0
	internal bool <GetInstanceEntityData>b__0(OJHNAENLBIO data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 32968
{

	// Fields
	public long componentID; // 0x10

	// Methods

	// RVA: 0x57BC9E4 Offset: 0x57BC9E4 VA: 0x57BC9E4
	public void .ctor() { }

	// RVA: 0x57BF2C4 Offset: 0x57BF2C4 VA: 0x57BF2C4
	internal bool <GetInstanceEntityDataByComponetID>b__0(OJHNAENLBIO data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 32969
{

	// Fields
	public string entityType; // 0x10

	// Methods

	// RVA: 0x57BCB60 Offset: 0x57BCB60 VA: 0x57BCB60
	public void .ctor() { }

	// RVA: 0x57BF33C Offset: 0x57BF33C VA: 0x57BF33C
	internal bool <GetEntityDataOnType>b__0(OJHNAENLBIO x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 32970
{

	// Fields
	public Func<OJHNAENLBIO, bool> selector; // 0x10

	// Methods

	// RVA: 0x57BCBFC Offset: 0x57BCBFC VA: 0x57BCBFC
	public void .ctor() { }

	// RVA: 0x57BF360 Offset: 0x57BF360 VA: 0x57BF360
	internal bool <FindEntityInternal>b__0(OJHNAENLBIO x) { }
}
