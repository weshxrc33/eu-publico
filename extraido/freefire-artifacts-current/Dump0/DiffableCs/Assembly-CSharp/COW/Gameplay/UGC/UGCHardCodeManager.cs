// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCHardCodeManager // TypeDefIndex: 33435
{

	// Fields
	private readonly OCFCHPGPLOO m_OwnerGame; // 0x10
	private readonly UGCEntityDataStore m_EntityModule; // 0x18
	private readonly IUGCModuleArchTypeMgr m_ArchTypeManager; // 0x20
	private readonly UGCLevelParamsHelper m_LevelParamsHelper; // 0x28
	private int m_GSModeTemplateId; // 0x30
	private bool m_LocalPlayerAimNeedHighlight; // 0x34
	private const string HIDER_TAG = "HIDER";
	private const string MORPH_TAG = "MORPH";
	private const string HIGHLIGHT_TAG = "HIGHLIGHT";

	// Methods

	// RVA: 0x594D1B4 Offset: 0x594D1B4 VA: 0x594D1B4
	public void .ctor(OCFCHPGPLOO game, UGCEntityDataStore entityModule, UGCLevelParamsHelper levelParamsHelper) { }

	// RVA: 0x594D43C Offset: 0x594D43C VA: 0x594D43C
	private void OnAddEntity(string archTypeID, string ugcEntityID) { }

	// RVA: 0x594D4B4 Offset: 0x594D4B4 VA: 0x594D4B4
	private void OnRemoveEntity(string archTypeID, string ugcEntityID) { }

	// RVA: 0x594D330 Offset: 0x594D330 VA: 0x594D330
	private void ParseParams() { }

	// RVA: 0x594D52C Offset: 0x594D52C VA: 0x594D52C
	public void HandleAimHighLight(List<object> tagList, string prevEntity, string curEntity) { }

	// RVA: 0x594DEA4 Offset: 0x594DEA4 VA: 0x594DEA4
	public bool HandleCanWeaponHitEntity(string entityID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33434
{

	// Fields
	public static readonly UGCHardCodeManager.<>c <>9; // 0x0
	public static Converter<object, string> <>9__13_0; // 0x8
	public static Converter<object, string> <>9__13_1; // 0x10

	// Methods

	// RVA: 0x594DFB4 Offset: 0x594DFB4 VA: 0x594DFB4
	private static void .cctor() { }

	// RVA: 0x594E018 Offset: 0x594E018 VA: 0x594E018
	public void .ctor() { }

	// RVA: 0x594E020 Offset: 0x594E020 VA: 0x594E020
	internal string <HandleAimHighLight>b__13_0(object e) { }

	// RVA: 0x594E084 Offset: 0x594E084 VA: 0x594E084
	internal string <HandleAimHighLight>b__13_1(object e) { }
}
