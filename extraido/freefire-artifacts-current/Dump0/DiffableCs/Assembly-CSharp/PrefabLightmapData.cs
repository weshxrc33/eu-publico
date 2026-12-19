// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class PrefabLightmapData : MonoBehaviour // TypeDefIndex: 278
{

	// Fields
	[SerializeField]
	private PrefabLightmapData.RendererInfo[] m_RendererInfo; // 0x20
	[SerializeField]
	private Texture2D[] m_Lightmaps; // 0x28

	// Methods

	// RVA: 0x1FD6484 Offset: 0x1FD6484 VA: 0x1FD6484
	private void Awake() { }

	// RVA: 0x1FD66C8 Offset: 0x1FD66C8 VA: 0x1FD66C8
	private static void ApplyRendererInfo(PrefabLightmapData.RendererInfo[] infos, int lightmapOffsetIndex) { }

	// RVA: 0x1FD6778 Offset: 0x1FD6778 VA: 0x1FD6778
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private struct RendererInfo // TypeDefIndex: 277
{

	// Fields
	public Renderer renderer; // 0x0
	public int lightmapIndex; // 0x8
	public Vector4 lightmapOffsetScale; // 0xC
}
