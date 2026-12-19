// Dll : Assembly-CSharp.dll
// Namespace: UMA
[ExecuteInEditMode]
public class TextureMerge : MonoBehaviour // TypeDefIndex: 1110
{

	// Fields
	public Camera myCamera; // 0x20
	public Material material; // 0x28
	public Shader normalShader; // 0x30
	public Shader diffuseShader; // 0x38
	public Shader dataShader; // 0x40
	public Shader cutoutShader; // 0x48
	public Shader skinShader; // 0x50
	public Shader blendShader; // 0x58
	public Shader maskShader; // 0x60
	public int textureMergeRectCount; // 0x68
	public TextureMerge.TextureMergeRect[] textureMergeRects; // 0x70
	private int _MainTex; // 0x78
	private int _ExtraTex; // 0x7C
	private int _Color; // 0x80
	private int _AdditiveColor; // 0x84
	private int _SecondAddtiveColor; // 0x88
	private int _AlphaTex; // 0x8C
	private int _BiasScale; // 0x90
	private int _RegionCoord; // 0x94
	private int _ClipFlag; // 0x98
	private int _DestBlend; // 0x9C
	private Rect atlasRect; // 0xA0
	private int height; // 0xB0

	// Methods

	// RVA: 0x19A37F8 Offset: 0x19A37F8 VA: 0x19A37F8
	private void Awake() { }

	// RVA: 0x19A39B0 Offset: 0x19A39B0 VA: 0x19A39B0
	private void OnRenderObject() { }

	// RVA: 0x19A3AB4 Offset: 0x19A3AB4 VA: 0x19A3AB4
	private void DrawRect(ref TextureMerge.TextureMergeRect textureMergeRect) { }

	// RVA: 0x19A3C60 Offset: 0x19A3C60 VA: 0x19A3C60
	public void BlitTexture(ref RenderTexture renderTexture, float normalSpecTexScale) { }

	// RVA: 0x19A40E8 Offset: 0x19A40E8 VA: 0x19A40E8
	public void DrawAllRects(RenderTexture target, int width, int height, Color background) { }

	// RVA: 0x19A4058 Offset: 0x19A4058 VA: 0x19A4058
	public Vector4 SetBiasScale(Rect rect, int rtWidth, int rtHeight, Rect srcRect) { }

	// RVA: 0x19A42C8 Offset: 0x19A42C8 VA: 0x19A42C8
	public void Reset() { }

	// RVA: 0x19A44A8 Offset: 0x19A44A8 VA: 0x19A44A8
	internal void EnsureCapacity(int moduleCount) { }

	// RVA: 0x19A4710 Offset: 0x19A4710 VA: 0x19A4710
	private void SetupMaterial(ref TextureMerge.TextureMergeRect textureMergeRect, UMAData.MaterialFragment source, int textureType) { }

	// RVA: 0x19A4CB8 Offset: 0x19A4CB8 VA: 0x19A4CB8
	public void SetupModule(UMAData.MaterialFragment source, int textureType) { }

	// RVA: 0x19A4D7C Offset: 0x19A4D7C VA: 0x19A4D7C
	public void SetupModule(UMAData.GeneratedMaterial atlas, int idx, int textureType) { }

	// RVA: 0x19A4EB4 Offset: 0x19A4EB4 VA: 0x19A4EB4
	private void SetupOverlay(UMAData.MaterialFragment source, int i2, int textureType) { }

	// RVA: 0x19A5060 Offset: 0x19A5060 VA: 0x19A5060
	private bool SetupMaterial(ref TextureMerge.TextureMergeRect textureMergeRect, UMAData.MaterialFragment source, int i2, Rect overlayRect, int textureType) { }

	// RVA: 0x19A5638 Offset: 0x19A5638 VA: 0x19A5638
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class TextureMergeRect // TypeDefIndex: 1109
{

	// Fields
	public Material mat; // 0x10
	public Texture tex; // 0x18
	public Rect rect; // 0x20
	public Rect srcRect; // 0x30

	// Methods

	// RVA: 0x19A4708 Offset: 0x19A4708 VA: 0x19A4708
	public void .ctor() { }
}
