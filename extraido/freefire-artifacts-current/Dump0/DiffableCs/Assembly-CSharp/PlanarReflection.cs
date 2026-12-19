// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlanarReflection : MonoBehaviour // TypeDefIndex: 749
{

	// Fields
	public PlanarReflection.SizeEnum m_sizeType; // 0x20
	public Camera m_mainCamera; // 0x28
	public Camera m_reflectionCamera; // 0x30
	private Material m_reflectionMaterial; // 0x38
	private RenderTexture m_reflectionRT; // 0x40
	private int m_reflectionRTsize; // 0x48
	private int m_reflectionTexID; // 0x4C
	private Matrix4x4 m_reflectMatrix; // 0x50

	// Methods

	// RVA: 0x6FAD020 Offset: 0x6FAD020 VA: 0x6FAD020
	private void Start() { }

	// RVA: 0x6FAD5D4 Offset: 0x6FAD5D4 VA: 0x6FAD5D4
	private void LateUpdate() { }

	// RVA: 0x6FAD300 Offset: 0x6FAD300 VA: 0x6FAD300
	private void UpdateRefCamera() { }

	// RVA: 0x6FAD708 Offset: 0x6FAD708 VA: 0x6FAD708
	private void OnDestroy() { }

	// RVA: 0x6FAD860 Offset: 0x6FAD860 VA: 0x6FAD860
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SizeEnum // TypeDefIndex: 748
{

	// Fields
	public int value__; // 0x0
	public const PlanarReflection.SizeEnum Sixteenth = 64;
	public const PlanarReflection.SizeEnum Eighth = 128;
	public const PlanarReflection.SizeEnum Quarter = 256;
	public const PlanarReflection.SizeEnum Half = 512;
	public const PlanarReflection.SizeEnum One = 1024;
}
