// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteAlways]
public class CutSceneLightmapStorage : MonoBehaviour // TypeDefIndex: 784
{

	// Fields
	public CutSceneLightmapStorage.RendererInfo[] m_RendererInfo; // 0x20
	public Texture2D[] m_Lightmaps; // 0x28
	public Texture2D[] m_ShadowMasks; // 0x30
	public CutSceneLightmapStorage.LightInfo[] m_LightInfo; // 0x38

	// Methods

	// RVA: 0x6FB4B38 Offset: 0x6FB4B38 VA: 0x6FB4B38
	private void Awake() { }

	// RVA: 0x6FB4B3C Offset: 0x6FB4B3C VA: 0x6FB4B3C
	private void Init() { }

	// RVA: 0x6FB5058 Offset: 0x6FB5058 VA: 0x6FB5058
	private void ApplyRendererInfo(CutSceneLightmapStorage.RendererInfo[] infos, int[] lightmapOffsetIndex, CutSceneLightmapStorage.LightInfo[] lightsInfo) { }

	// RVA: 0x6FB5120 Offset: 0x6FB5120 VA: 0x6FB5120
	private void SetAllLightBaked(CutSceneLightmapStorage.LightInfo[] lightsInfo) { }

	// RVA: 0x6FB5248 Offset: 0x6FB5248 VA: 0x6FB5248
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class RendererInfo // TypeDefIndex: 782
{

	// Fields
	public Renderer renderer; // 0x10
	public int lightmapIndex; // 0x18
	public Vector4 lightmapOffsetScale; // 0x1C

	// Methods

	// RVA: 0x6FB5250 Offset: 0x6FB5250 VA: 0x6FB5250
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class LightInfo // TypeDefIndex: 783
{

	// Fields
	public Light light; // 0x10
	public int lightmapBaketype; // 0x18
	public int mixedLightingMode; // 0x1C

	// Methods

	// RVA: 0x6FB5258 Offset: 0x6FB5258 VA: 0x6FB5258
	public void .ctor() { }
}
