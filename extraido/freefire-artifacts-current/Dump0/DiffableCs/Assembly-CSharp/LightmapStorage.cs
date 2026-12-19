// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
public class LightmapStorage : MonoBehaviour // TypeDefIndex: 788
{

	// Fields
	[SerializeField]
	private List<Texture2D> m_Lightmaps; // 0x20
	[SerializeField]
	private List<LightmapStorage.RendererInfo> m_RendererInfos; // 0x28

	// Methods

	// RVA: 0x6FB67B8 Offset: 0x6FB67B8 VA: 0x6FB67B8
	private void OnEnable() { }

	// RVA: 0x6FB6A30 Offset: 0x6FB6A30 VA: 0x6FB6A30
	private void OnDestroy() { }

	// RVA: 0x6FB6A34 Offset: 0x6FB6A34 VA: 0x6FB6A34
	public void SaveLightmapInfo() { }

	// RVA: 0x6FB6D1C Offset: 0x6FB6D1C VA: 0x6FB6D1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private struct RendererInfo // TypeDefIndex: 787
{

	// Fields
	public Renderer renderer; // 0x0
	public int lightmapIndex; // 0x8
	public Vector4 lightmapOffsetScale; // 0xC
}
