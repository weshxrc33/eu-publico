// Dll : Assembly-CSharp.dll
// Namespace: 
public class MaterialLOD : MonoBehaviour // TypeDefIndex: 796
{

	// Fields
	public List<MaterialLOD.MaterialLODInfo> m_materialLODInfoList; // 0x20
	public List<MaterialLOD.TextureLODInfo> m_textureLODInfoList; // 0x28
	private GIEBCJDKJJF m_quality; // 0x30

	// Methods

	// RVA: 0x6FB84CC Offset: 0x6FB84CC VA: 0x6FB84CC
	private void Start() { }

	// RVA: 0x6FB8C80 Offset: 0x6FB8C80 VA: 0x6FB8C80
	private void OnDestroy() { }

	// RVA: 0x6FB9268 Offset: 0x6FB9268 VA: 0x6FB9268
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class TextureLODInfo // TypeDefIndex: 794
{

	// Fields
	public List<Material> m_matList; // 0x10

	// Methods

	// RVA: 0x6FB9348 Offset: 0x6FB9348 VA: 0x6FB9348
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MaterialLODInfo // TypeDefIndex: 795
{

	// Fields
	public Renderer m_renderer; // 0x10
	public List<int> m_matIDList; // 0x18
	public List<string> m_matNameList; // 0x20

	// Methods

	// RVA: 0x6FB93D4 Offset: 0x6FB93D4 VA: 0x6FB93D4
	public void .ctor() { }
}
