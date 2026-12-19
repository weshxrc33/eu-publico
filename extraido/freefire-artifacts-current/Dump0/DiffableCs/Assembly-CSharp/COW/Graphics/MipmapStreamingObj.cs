// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class MipmapStreamingObj : MonoBehaviour // TypeDefIndex: 32594
{

	// Fields
	public List<MipmapStreamingObj.TextureInfo> m_TextureInfos; // 0x20
	public Vector2 m_TextureScale; // 0x28
	public Vector2 m_TextureOffset; // 0x30
	private MeshRenderer m_MeshRenderer; // 0x38
	private Material m_OriMaterial; // 0x40
	private Material m_OriMaterialInst; // 0x48
	private Material m_PreviewBlendMaterialInst; // 0x50

	// Properties
	private MeshRenderer curMeshRenderer { get; }
	public Material curMaterial { get; set; }

	// Methods

	// RVA: 0x5671678 Offset: 0x5671678 VA: 0x5671678
	private MeshRenderer get_curMeshRenderer() { }

	// RVA: 0x5670CF0 Offset: 0x5670CF0 VA: 0x5670CF0
	public Material get_curMaterial() { }

	// RVA: 0x56717B8 Offset: 0x56717B8 VA: 0x56717B8
	private void set_curMaterial(Material value) { }

	// RVA: 0x56704B8 Offset: 0x56704B8 VA: 0x56704B8
	public void GenOriMatInst() { }

	// RVA: 0x5670AF8 Offset: 0x5670AF8 VA: 0x5670AF8
	public void GenPreviewBlendMatInst(Material matPreviewBlend) { }

	// RVA: 0x5670D5C Offset: 0x5670D5C VA: 0x5670D5C
	public void SetOriMatInst() { }

	// RVA: 0x56708E4 Offset: 0x56708E4 VA: 0x56708E4
	public void SetMaterial(Material mat) { }

	// RVA: 0x5670BCC Offset: 0x5670BCC VA: 0x5670BCC
	public void SetPreviewBlendMatInst() { }

	// RVA: 0x5671830 Offset: 0x5671830 VA: 0x5671830
	public void DestroyMatInsts() { }

	// RVA: 0x5671380 Offset: 0x5671380 VA: 0x5671380
	public void DestroyOriTextures() { }

	// RVA: 0x566FDD8 Offset: 0x566FDD8 VA: 0x566FDD8
	public void SetCurMipmapLvl(int mipmapLvl) { }

	// RVA: 0x5671C78 Offset: 0x5671C78 VA: 0x5671C78
	private void onTextureLoad(string path, Texture2D tex) { }

	// RVA: 0x5671F44 Offset: 0x5671F44 VA: 0x5671F44
	public void Refresh(MipmapStreamingObj.TextureInfo ti) { }

	// RVA: 0x5672330 Offset: 0x5672330 VA: 0x5672330
	private void OnDestroy() { }

	// RVA: 0x5672390 Offset: 0x5672390 VA: 0x5672390
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class TextureInfo // TypeDefIndex: 32593
{

	// Fields
	public string m_Name; // 0x10
	public List<string> m_ResPaths; // 0x18
	public bool m_Loading; // 0x20
	public int m_CurMipmapLvl; // 0x24
	public Texture2D m_Texture; // 0x28
	public string m_TexturePath; // 0x30

	// Methods

	// RVA: 0x567191C Offset: 0x567191C VA: 0x567191C
	public int GetInnerLvl(int lvl) { }

	// RVA: 0x5671E50 Offset: 0x5671E50 VA: 0x5671E50
	public bool HasPath(string path) { }

	// RVA: 0x567241C Offset: 0x567241C VA: 0x567241C
	public void .ctor() { }
}
