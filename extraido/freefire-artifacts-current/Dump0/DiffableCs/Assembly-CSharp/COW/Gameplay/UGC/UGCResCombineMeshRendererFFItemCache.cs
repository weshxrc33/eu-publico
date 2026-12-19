// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResCombineMeshRendererFFItemCache : MonoBehaviour // TypeDefIndex: 33296
{

	// Fields
	private static UGCResCombineMeshRendererFFItemCache _instance; // 0x0
	private Dictionary<int, UGCResCombineMeshRendererFFItemCache.CacheItem> m_cache; // 0x20

	// Methods

	// RVA: 0x58FB2D0 Offset: 0x58FB2D0 VA: 0x58FB2D0
	public static UGCResCombineMeshRendererFFItemCache Instance() { }

	// RVA: 0x58FB4A8 Offset: 0x58FB4A8 VA: 0x58FB4A8
	public UGCResCombineMeshRendererFFItemCache.CacheItem GetFFItem(int ffItemID) { }

	// RVA: 0x58FBE08 Offset: 0x58FBE08 VA: 0x58FBE08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OneRenderer // TypeDefIndex: 33294
{

	// Fields
	public Mesh sharedMesh; // 0x10
	public Material[] sharedMaterials; // 0x18
	public Matrix4x4 localToRootMatrix; // 0x20

	// Methods

	// RVA: 0x58FBE00 Offset: 0x58FBE00 VA: 0x58FBE00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CacheItem // TypeDefIndex: 33295
{

	// Fields
	public GameObject m_cacheGO; // 0x10
	public List<UGCResCombineMeshRendererFFItemCache.OneRenderer> m_renderers; // 0x18

	// Methods

	// RVA: 0x58FBD74 Offset: 0x58FBD74 VA: 0x58FBD74
	public void .ctor() { }
}
