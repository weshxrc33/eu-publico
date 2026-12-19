// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCMergeMeshPreprocess // TypeDefIndex: 33112
{

	// Fields
	private List<UGCMergeMeshGenerator.MergeObjectData> m_mergeInputObjects; // 0x10
	public List<NPKFENPENND.FEDELMLOPJN> m_generateObjectList; // 0x18
	private Dictionary<string, SceneEditObjectBase> m_cacheSceneEditObjectMap; // 0x20
	public Dictionary<string, SceneEditObjectBase> m_mergedSceneObjectMap; // 0x28
	public JMJLPHIHEOL m_resPackage; // 0x30
	public List<UGCMergeMeshPreprocess.CreateLevelObjectInfo> m_resultCreateLevelObjectList; // 0x38
	public List<UGCMergeMeshGenerator.MergedObjectResult> m_cacheResult; // 0x40
	public List<OJHNAENLBIO> m_resultEntityDataList; // 0x48

	// Methods

	// RVA: 0x58391AC Offset: 0x58391AC VA: 0x58391AC
	public bool IsSkipEntity(string entityID) { }

	// RVA: 0x5839254 Offset: 0x5839254 VA: 0x5839254
	public void Clear() { }

	// RVA: 0x5839318 Offset: 0x5839318 VA: 0x5839318
	public bool CheckCanMerge(SceneEditObjectBase editObj, List<string> ignoreIds) { }

	[IDTag(1)]
	// RVA: 0x583956C Offset: 0x583956C VA: 0x583956C
	private static bool IsCollidable(SceneEditObjectBase editObj) { }

	[IDTag(0)]
	// RVA: 0x58396B8 Offset: 0x58396B8 VA: 0x58396B8
	private static bool IsCollidable(OJHNAENLBIO logicEntity) { }

	// RVA: 0x58397A0 Offset: 0x58397A0 VA: 0x58397A0
	public void BuildMergeGroup(SceneEditObjectBase group, List<string> ignoreIds) { }

	// RVA: 0x583A4E0 Offset: 0x583A4E0 VA: 0x583A4E0
	public void ProcessMerge() { }

	// RVA: 0x583AA48 Offset: 0x583AA48 VA: 0x583AA48
	public void BuildPackage() { }

	// RVA: 0x583C4AC Offset: 0x583C4AC VA: 0x583C4AC
	public void BuildGenerateInfo(NPKFENPENND.FEDELMLOPJN generateUnitInfo, SceneEditObjectBase objParent, List<ODCPFJOCICM> repItemsCache) { }

	// RVA: 0x583D4AC Offset: 0x583D4AC VA: 0x583D4AC
	public void BuildTemplatePackage(string templateId) { }

	// RVA: 0x583DBD0 Offset: 0x583DBD0 VA: 0x583DBD0
	private SceneEditObjectBase GetSceneEditObject(string entityID) { }

	// RVA: 0x583B730 Offset: 0x583B730 VA: 0x583B730
	private EEFFPNNLOKB BuildUGCRes(UGCMergeMeshGenerator.MergedObjectResult result) { }

	// RVA: 0x5839DA0 Offset: 0x5839DA0 VA: 0x5839DA0
	public void BuildMergeObjForCustomLevelObject(SceneEditObjectCustom editObj, UGCMergeMeshGenerator.MergedObjectResult result) { }

	// RVA: 0x583E47C Offset: 0x583E47C VA: 0x583E47C
	public UGCMergeMeshGenerator.MergeObjectData BuildMergeObj(SceneEditObjectBase editObj) { }

	// RVA: 0x583A3EC Offset: 0x583A3EC VA: 0x583A3EC
	private UGCMergeMeshGenerator.MergeObjectData BuildMergeObjData(SceneEditObjectBase editObj) { }

	// RVA: 0x583DCDC Offset: 0x583DCDC VA: 0x583DCDC
	private UGCMergeMeshGenerator.MergeObjectData buildMergeObjectDataByMeshRenderers(UGCMergeMeshGenerator.MergeObjectData mergeObjData, MeshRenderer[] mrList) { }

	// RVA: 0x583E660 Offset: 0x583E660 VA: 0x583E660
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CreateLevelObjectInfo // TypeDefIndex: 33109
{

	// Fields
	public string m_entityID; // 0x10
	public DDBPKDMLJAE m_resItem; // 0x18
	public PEAFFGEAGMG m_itemProto; // 0x20
	public GGGDEMFCMBD m_itemTransform; // 0x28
	public OJHNAENLBIO m_itemEntityData; // 0x30

	// Methods

	// RVA: 0x587CB8C Offset: 0x587CB8C VA: 0x587CB8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 33110
{

	// Fields
	public ODCPFJOCICM repItem; // 0x10

	// Methods

	// RVA: 0x587CB94 Offset: 0x587CB94 VA: 0x587CB94
	public void .ctor() { }

	// RVA: 0x587CB9C Offset: 0x587CB9C VA: 0x587CB9C
	internal bool <BuildGenerateInfo>b__0(ODCPFJOCICM item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 33111
{

	// Fields
	public UGCMergeMeshGenerator.MergeObjectData obj; // 0x10

	// Methods

	// RVA: 0x587CBCC Offset: 0x587CBCC VA: 0x587CBCC
	public void .ctor() { }

	// RVA: 0x587CBD4 Offset: 0x587CBD4 VA: 0x587CBD4
	internal bool <BuildUGCRes>b__0(NPKFENPENND.FEDELMLOPJN info) { }
}
