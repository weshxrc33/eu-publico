// Dll : Assembly-CSharp.dll
// Namespace: 
public class MaterialLODManager : MonoSingleton<MaterialLODManager> // TypeDefIndex: 799
{

	// Fields
	public List<MaterialLODManager.TextureLODInfoManager> m_TextureLODList; // 0x20
	private Dictionary<string, MaterialLODManager.TextureLODInfoManager> m_textureLODDict; // 0x28
	private Dictionary<string, int> m_loadedMatDict; // 0x30
	private Dictionary<string, MaterialLODManager.MaterialLODInfoManager> m_materialLOD; // 0x38
	private string m_materialLODResPath; // 0x40

	// Methods

	// RVA: 0x6FB94B4 Offset: 0x6FB94B4 VA: 0x6FB94B4
	private void Start() { }

	// RVA: 0x6FB86D8 Offset: 0x6FB86D8 VA: 0x6FB86D8
	public void ApplyMaterial(Renderer render, List<int> matIDList, List<string> matNameList) { }

	// RVA: 0x6FB97BC Offset: 0x6FB97BC VA: 0x6FB97BC
	private Material CreateMaterial(string matName) { }

	// RVA: 0x6FB8964 Offset: 0x6FB8964 VA: 0x6FB8964
	public void ApplyTexture(List<Material> matList) { }

	// RVA: 0x6FB8F8C Offset: 0x6FB8F8C VA: 0x6FB8F8C
	public void UnloadMaterial(string matName) { }

	// RVA: 0x6FB9084 Offset: 0x6FB9084 VA: 0x6FB9084
	public void UnloadTexture(List<Material> matList) { }

	// RVA: 0x6FB99E4 Offset: 0x6FB99E4 VA: 0x6FB99E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class TextureLODInfoManager // TypeDefIndex: 797
{

	// Fields
	public string m_matName; // 0x10
	public List<string> m_texNameList; // 0x18
	public List<string> m_texPathList; // 0x20

	// Methods

	// RVA: 0x6FB9BA4 Offset: 0x6FB9BA4 VA: 0x6FB9BA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MaterialLODInfoManager // TypeDefIndex: 798
{

	// Fields
	public Material m_material; // 0x10
	public int m_refCount; // 0x18

	// Methods

	// RVA: 0x6FB99DC Offset: 0x6FB99DC VA: 0x6FB99DC
	public void .ctor() { }
}
