// Dll : Assembly-CSharp.dll
// Namespace: 
public class SceneStreamerInfo : MonoBehaviour // TypeDefIndex: 702
{

	// Fields
	[SerializeField]
	private List<SceneStreamerInfo.MaterialInfo> MaterialInfos; // 0x20
	[SerializeField]
	private List<SceneStreamerInfo.MeshInfo> MeshInfos; // 0x28
	public List<StreamerMeshInfo> OwnedMeshInfos; // 0x30
	public List<StreamerTextureInfo> OwnedTextureInfos; // 0x38

	// Methods

	// RVA: 0x62BAB38 Offset: 0x62BAB38 VA: 0x62BAB38
	private void Start() { }

	// RVA: 0x62BB42C Offset: 0x62BB42C VA: 0x62BB42C
	private void OnDestroy() { }

	// RVA: 0x62BB7E8 Offset: 0x62BB7E8 VA: 0x62BB7E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class MaterialInfo // TypeDefIndex: 700
{

	// Fields
	public List<int> TextureMatIDList; // 0x10
	public List<uint> TextureIndexList; // 0x18
	public List<Texture> Textures; // 0x20
	public Material OwnedMat; // 0x28

	// Methods

	// RVA: 0x62BB8C8 Offset: 0x62BB8C8 VA: 0x62BB8C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class MeshInfo // TypeDefIndex: 701
{

	// Fields
	public uint TargetMeshIndex; // 0x10
	public Mesh TargetMesh; // 0x18
	public MeshFilter OwnedMeshFilter; // 0x20

	// Methods

	// RVA: 0x62BB9FC Offset: 0x62BB9FC VA: 0x62BB9FC
	public void .ctor() { }
}
