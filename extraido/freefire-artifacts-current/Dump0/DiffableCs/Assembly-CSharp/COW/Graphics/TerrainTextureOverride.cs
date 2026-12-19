// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[ExecuteInEditMode]
[AddComponentMenu("")]
public class TerrainTextureOverride : MonoBehaviour // TypeDefIndex: 32620
{

	// Fields
	public string[] textureNames; // 0x20
	public string[] texturePaths; // 0x28
	public string[] textureHDPaths; // 0x30
	public string[] textureSnowPaths; // 0x38
	private Material sharedMat; // 0x40
	private MeshRenderer renderer; // 0x48

	// Methods

	// RVA: 0x56AD398 Offset: 0x56AD398 VA: 0x56AD398
	private void Awake() { }

	// RVA: 0x56AD434 Offset: 0x56AD434 VA: 0x56AD434
	private void Start() { }

	// RVA: 0x56AD78C Offset: 0x56AD78C VA: 0x56AD78C
	private void ApplyOverrideHDTextures() { }

	// RVA: 0x56AD88C Offset: 0x56AD88C VA: 0x56AD88C
	private void ApplyOverrideSnowTextures() { }

	// RVA: 0x56AD65C Offset: 0x56AD65C VA: 0x56AD65C
	public void ApplyOverrideHDSnowTextures() { }

	// RVA: 0x56AD98C Offset: 0x56AD98C VA: 0x56AD98C
	private void ApplyOriginalTextures() { }

	// RVA: 0x56AD9F0 Offset: 0x56AD9F0 VA: 0x56AD9F0
	private void SetOverrideTextures(string[] overrideTexPaths) { }

	// RVA: 0x56ADC28 Offset: 0x56ADC28 VA: 0x56ADC28
	public void .ctor() { }
}
