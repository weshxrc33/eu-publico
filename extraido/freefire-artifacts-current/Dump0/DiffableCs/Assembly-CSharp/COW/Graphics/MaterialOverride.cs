// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[ExecuteInEditMode]
public class MaterialOverride : MonoBehaviour // TypeDefIndex: 32589
{

	// Fields
	public MaterialOverride.MaterialOverrideType type; // 0x20
	public bool useMultiMaterials; // 0x24
	public string materialPath; // 0x28
	public string materialOverridePath; // 0x30
	public string[] materialPaths; // 0x38
	public string[] materialOverridePaths; // 0x40
	public List<MaterialOverride.OverrideMode> extraModes; // 0x48
	private MeshRenderer renderer; // 0x50

	// Methods

	// RVA: 0x566E140 Offset: 0x566E140 VA: 0x566E140
	private void Start() { }

	// RVA: 0x566E778 Offset: 0x566E778 VA: 0x566E778
	public int GetModeCount() { }

	// RVA: 0x566E814 Offset: 0x566E814 VA: 0x566E814
	private MaterialOverride.OverrideMode GetExtraMode(int modeIndex) { }

	// RVA: 0x566E8EC Offset: 0x566E8EC VA: 0x566E8EC
	public MaterialOverride.MaterialOverrideType GetModeType(int modeIndex) { }

	// RVA: 0x566E988 Offset: 0x566E988 VA: 0x566E988
	public void SetModeType(int modeIndex, MaterialOverride.MaterialOverrideType modeType) { }

	// RVA: 0x566EA2C Offset: 0x566EA2C VA: 0x566EA2C
	public string GetModeOverridePath(int modeIndex) { }

	// RVA: 0x566EAB8 Offset: 0x566EAB8 VA: 0x566EAB8
	public void SetModeOverridePath(int modeIndex, string path) { }

	// RVA: 0x566EB78 Offset: 0x566EB78 VA: 0x566EB78
	public string[] GetModeOverridePaths(int modeIndex) { }

	// RVA: 0x566EC04 Offset: 0x566EC04 VA: 0x566EC04
	public void SetModeOverridePaths(int modeIndex, string[] paths) { }

	// RVA: 0x566ECC4 Offset: 0x566ECC4 VA: 0x566ECC4
	public int FindModeByType(MaterialOverride.MaterialOverrideType modeType) { }

	// RVA: 0x566EEB8 Offset: 0x566EEB8 VA: 0x566EEB8
	public int FindDynamicMode() { }

	// RVA: 0x566E6C0 Offset: 0x566E6C0 VA: 0x566E6C0
	public bool HasDynamicMode() { }

	// RVA: 0x566EF1C Offset: 0x566EF1C VA: 0x566EF1C
	public int FindActiveStaticMode() { }

	// RVA: 0x566F108 Offset: 0x566F108 VA: 0x566F108
	private static bool IsStaticTypeActive(MaterialOverride.MaterialOverrideType modeType) { }

	// RVA: 0x566E5C0 Offset: 0x566E5C0 VA: 0x566E5C0
	public Material ApplyOverrideMaterial() { }

	[IDTag(0)]
	// RVA: 0x566F3C4 Offset: 0x566F3C4 VA: 0x566F3C4
	private Material SetOverrideMaterial(string overrideMatPath) { }

	// RVA: 0x566E2AC Offset: 0x566E2AC VA: 0x566E2AC
	public Material[] ApplyOverrideMaterials() { }

	[IDTag(1)]
	// RVA: 0x566F624 Offset: 0x566F624 VA: 0x566F624
	private Material[] SetOverrideMaterial(string[] overrideMatPaths) { }

	// RVA: 0x566F94C Offset: 0x566F94C VA: 0x566F94C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MaterialOverrideType // TypeDefIndex: 32587
{

	// Fields
	public int value__; // 0x0
	public const MaterialOverride.MaterialOverrideType Type_Snow = 0;
	public const MaterialOverride.MaterialOverrideType Type_Sand = 1;
	public const MaterialOverride.MaterialOverrideType Type_None = 2;
	public const MaterialOverride.MaterialOverrideType Type_Dynamic = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class OverrideMode // TypeDefIndex: 32588
{

	// Fields
	public MaterialOverride.MaterialOverrideType type; // 0x10
	public string materialOverridePath; // 0x18
	public string[] materialOverridePaths; // 0x20

	// Methods

	// RVA: 0x566F9D8 Offset: 0x566F9D8 VA: 0x566F9D8
	public void .ctor() { }
}
