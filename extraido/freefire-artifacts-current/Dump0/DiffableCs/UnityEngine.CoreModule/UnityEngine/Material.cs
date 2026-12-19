// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Shaders/Material.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
public class Material : Object // TypeDefIndex: 42285
{

	// Properties
	public Shader shader { get; set; }
	public Color color { get; set; }
	public Texture mainTexture { get; set; }
	public Vector2 mainTextureOffset { set; }
	public Vector2 mainTextureScale { set; }
	public int renderQueue { get; set; }
	[NativeProperty("EnableInstancingVariants")]
	public bool enableInstancing { get; set; }
	public int passCount { get; }
	public string[] shaderKeywords { get; set; }

	// Methods

	[FreeFunction("MaterialScripting::CreateWithShader")]
	// RVA: 0x8D6424C Offset: 0x8D6424C VA: 0x8D6424C
	private static void CreateWithShader(Material self, Shader shader) { }

	[FreeFunction("MaterialScripting::CreateWithMaterial")]
	// RVA: 0x8D642B0 Offset: 0x8D642B0 VA: 0x8D642B0
	private static void CreateWithMaterial(Material self, Material source) { }

	[FreeFunction("MaterialScripting::CreateWithString")]
	// RVA: 0x8D64314 Offset: 0x8D64314 VA: 0x8D64314
	private static void CreateWithString(Material self) { }

	// RVA: 0x8D64364 Offset: 0x8D64364 VA: 0x8D64364
	public void .ctor(Shader shader) { }

	[RequiredByNativeCode]
	// RVA: 0x8D64434 Offset: 0x8D64434 VA: 0x8D64434
	public void .ctor(Material source) { }

	[EditorBrowsable]
	[Obsolete(_arg1 = , UID = , FrameColorID = , IsGenericParameter = )]
	// RVA: 0x8D64504 Offset: 0x8D64504 VA: 0x8D64504
	public void .ctor(string contents) { }

	// RVA: 0x8D645C8 Offset: 0x8D645C8 VA: 0x8D645C8
	public Shader get_shader() { }

	// RVA: 0x8D64618 Offset: 0x8D64618 VA: 0x8D64618
	public void set_shader(Shader value) { }

	// RVA: 0x8D6467C Offset: 0x8D6467C VA: 0x8D6467C
	public Color get_color() { }

	// RVA: 0x8D6490C Offset: 0x8D6490C VA: 0x8D6490C
	public void set_color(Color value) { }

	// RVA: 0x8D64B70 Offset: 0x8D64B70 VA: 0x8D64B70
	public Texture get_mainTexture() { }

	// RVA: 0x8D64D98 Offset: 0x8D64D98 VA: 0x8D64D98
	public void set_mainTexture(Texture value) { }

	// RVA: 0x8D64FB0 Offset: 0x8D64FB0 VA: 0x8D64FB0
	public void set_mainTextureOffset(Vector2 value) { }

	// RVA: 0x8D651E4 Offset: 0x8D651E4 VA: 0x8D651E4
	public void set_mainTextureScale(Vector2 value) { }

	[NativeName("GetFirstPropertyNameIdByAttributeFromScript")]
	// RVA: 0x8D647A0 Offset: 0x8D647A0 VA: 0x8D647A0
	private int GetFirstPropertyNameIdByAttribute(ShaderPropertyFlags attributeFlag) { }

	[NativeName("HasPropertyFromScript")]
	// RVA: 0x8D65418 Offset: 0x8D65418 VA: 0x8D65418
	public bool HasProperty(int nameID) { }

	// RVA: 0x8D6547C Offset: 0x8D6547C VA: 0x8D6547C
	public bool HasProperty(string name) { }

	[NativeName("HasTextureFromScript")]
	// RVA: 0x8D65528 Offset: 0x8D65528 VA: 0x8D65528
	private bool HasTextureImpl(int name) { }

	// RVA: 0x8D6558C Offset: 0x8D6558C VA: 0x8D6558C
	public bool HasTexture(int nameID) { }

	[NativeName("HasVectorFromScript")]
	// RVA: 0x8D655F0 Offset: 0x8D655F0 VA: 0x8D655F0
	private bool HasVectorImpl(int name) { }

	// RVA: 0x8D65654 Offset: 0x8D65654 VA: 0x8D65654
	public bool HasColor(int nameID) { }

	[NativeName("GetActualRenderQueue")]
	// RVA: 0x8D656B8 Offset: 0x8D656B8 VA: 0x8D656B8
	public int get_renderQueue() { }

	[NativeName("SetCustomRenderQueue")]
	// RVA: 0x8D65708 Offset: 0x8D65708 VA: 0x8D65708
	public void set_renderQueue(int value) { }

	// RVA: 0x8D6576C Offset: 0x8D6576C VA: 0x8D6576C
	public void EnableKeyword(string keyword) { }

	// RVA: 0x8D657D0 Offset: 0x8D657D0 VA: 0x8D657D0
	public void DisableKeyword(string keyword) { }

	// RVA: 0x8D65834 Offset: 0x8D65834 VA: 0x8D65834
	public bool IsKeywordEnabled(string keyword) { }

	// RVA: 0x8D53258 Offset: 0x8D53258 VA: 0x8D53258
	public bool get_enableInstancing() { }

	// RVA: 0x8D65898 Offset: 0x8D65898 VA: 0x8D65898
	public void set_enableInstancing(bool value) { }

	[NativeName("GetShader()->GetPassCount")]
	// RVA: 0x8D658FC Offset: 0x8D658FC VA: 0x8D658FC
	public int get_passCount() { }

	// RVA: 0x8D6594C Offset: 0x8D6594C VA: 0x8D6594C
	public int FindPass(string passName) { }

	// RVA: 0x8D659B0 Offset: 0x8D659B0 VA: 0x8D659B0
	public void SetOverrideTag(string tag, string val) { }

	[FreeFunction("MaterialScripting::SetPass", HasExplicitThis = true)]
	// RVA: 0x8D65A1C Offset: 0x8D65A1C VA: 0x8D65A1C
	public bool SetPass(int pass) { }

	[FreeFunction("MaterialScripting::CopyPropertiesFrom", HasExplicitThis = true)]
	// RVA: 0x8D65A80 Offset: 0x8D65A80 VA: 0x8D65A80
	public void CopyPropertiesFromMaterial(Material mat) { }

	[FreeFunction("MaterialScripting::GetShaderKeywords", HasExplicitThis = true)]
	// RVA: 0x8D65AE4 Offset: 0x8D65AE4 VA: 0x8D65AE4
	private string[] GetShaderKeywords() { }

	[FreeFunction("MaterialScripting::SetShaderKeywords", HasExplicitThis = true)]
	// RVA: 0x8D65B34 Offset: 0x8D65B34 VA: 0x8D65B34
	private void SetShaderKeywords(string[] names) { }

	// RVA: 0x8D65B98 Offset: 0x8D65B98 VA: 0x8D65B98
	public string[] get_shaderKeywords() { }

	// RVA: 0x8D65BE8 Offset: 0x8D65BE8 VA: 0x8D65BE8
	public void set_shaderKeywords(string[] value) { }

	[FreeFunction("MaterialScripting::GetTexturePropertyNameIDs", HasExplicitThis = true)]
	// RVA: 0x8D65C4C Offset: 0x8D65C4C VA: 0x8D65C4C
	public int[] GetTexturePropertyNameIDs() { }

	[NativeName("SetFloatFromScript")]
	// RVA: 0x8D65C9C Offset: 0x8D65C9C VA: 0x8D65C9C
	private void SetFloatImpl(int name, float value) { }

	[NativeName("SetColorFromScript")]
	// RVA: 0x8D65D14 Offset: 0x8D65D14 VA: 0x8D65D14
	private void SetColorImpl(int name, Color value) { }

	[NativeName("SetMatrixFromScript")]
	// RVA: 0x8D65DEC Offset: 0x8D65DEC VA: 0x8D65DEC
	private void SetMatrixImpl(int name, Matrix4x4 value) { }

	[NativeName("SetTextureFromScript")]
	// RVA: 0x8D65EC4 Offset: 0x8D65EC4 VA: 0x8D65EC4
	private void SetTextureImpl(int name, Texture value) { }

	[NativeName("GetFloatFromScript")]
	// RVA: 0x8D65F30 Offset: 0x8D65F30 VA: 0x8D65F30
	private float GetFloatImpl(int name) { }

	[NativeName("GetColorFromScript")]
	// RVA: 0x8D65F94 Offset: 0x8D65F94 VA: 0x8D65F94
	private Color GetColorImpl(int name) { }

	[NativeName("GetTextureFromScript")]
	// RVA: 0x8D66070 Offset: 0x8D66070 VA: 0x8D66070
	private Texture GetTextureImpl(int name) { }

	[NativeName("GetTextureScaleAndOffsetFromScript")]
	// RVA: 0x8D660D4 Offset: 0x8D660D4 VA: 0x8D660D4
	private Vector4 GetTextureScaleAndOffsetImpl(int name) { }

	[NativeName("SetTextureOffsetFromScript")]
	// RVA: 0x8D661B0 Offset: 0x8D661B0 VA: 0x8D661B0
	private void SetTextureOffsetImpl(int name, Vector2 offset) { }

	[NativeName("SetTextureScaleFromScript")]
	// RVA: 0x8D66284 Offset: 0x8D66284 VA: 0x8D66284
	private void SetTextureScaleImpl(int name, Vector2 scale) { }

	// RVA: 0x8D66358 Offset: 0x8D66358 VA: 0x8D66358
	public void SetInt(string name, int value) { }

	// RVA: 0x8D663F8 Offset: 0x8D663F8 VA: 0x8D663F8
	public void SetInt(int nameID, int value) { }

	// RVA: 0x8D66468 Offset: 0x8D66468 VA: 0x8D66468
	public void SetFloat(string name, float value) { }

	// RVA: 0x8D66510 Offset: 0x8D66510 VA: 0x8D66510
	public void SetFloat(int nameID, float value) { }

	// RVA: 0x8D64ABC Offset: 0x8D64ABC VA: 0x8D64ABC
	public void SetColor(string name, Color value) { }

	// RVA: 0x8D64A50 Offset: 0x8D64A50 VA: 0x8D64A50
	public void SetColor(int nameID, Color value) { }

	// RVA: 0x8D66588 Offset: 0x8D66588 VA: 0x8D66588
	public void SetVector(string name, Vector4 value) { }

	// RVA: 0x8D6663C Offset: 0x8D6663C VA: 0x8D6663C
	public void SetVector(int nameID, Vector4 value) { }

	// RVA: 0x8D666A8 Offset: 0x8D666A8 VA: 0x8D666A8
	public void SetMatrix(string name, Matrix4x4 value) { }

	// RVA: 0x8D66748 Offset: 0x8D66748 VA: 0x8D66748
	public void SetMatrix(int nameID, Matrix4x4 value) { }

	// RVA: 0x8D64F10 Offset: 0x8D64F10 VA: 0x8D64F10
	public void SetTexture(string name, Texture value) { }

	// RVA: 0x8D64EA4 Offset: 0x8D64EA4 VA: 0x8D64EA4
	public void SetTexture(int nameID, Texture value) { }

	// RVA: 0x8D667BC Offset: 0x8D667BC VA: 0x8D667BC
	public int GetInt(int nameID) { }

	// RVA: 0x8D6682C Offset: 0x8D6682C VA: 0x8D6682C
	public float GetFloat(string name) { }

	// RVA: 0x8D668D8 Offset: 0x8D668D8 VA: 0x8D668D8
	public float GetFloat(int nameID) { }

	// RVA: 0x8D64874 Offset: 0x8D64874 VA: 0x8D64874
	public Color GetColor(string name) { }

	// RVA: 0x8D64804 Offset: 0x8D64804 VA: 0x8D64804
	public Color GetColor(int nameID) { }

	// RVA: 0x8D6693C Offset: 0x8D6693C VA: 0x8D6693C
	public Vector4 GetVector(string name) { }

	// RVA: 0x8D669D4 Offset: 0x8D669D4 VA: 0x8D669D4
	public Vector4 GetVector(int nameID) { }

	// RVA: 0x8D64CEC Offset: 0x8D64CEC VA: 0x8D64CEC
	public Texture GetTexture(string name) { }

	// RVA: 0x8D64C88 Offset: 0x8D64C88 VA: 0x8D64C88
	public Texture GetTexture(int nameID) { }

	// RVA: 0x8D65144 Offset: 0x8D65144 VA: 0x8D65144
	public void SetTextureOffset(string name, Vector2 value) { }

	// RVA: 0x8D650DC Offset: 0x8D650DC VA: 0x8D650DC
	public void SetTextureOffset(int nameID, Vector2 value) { }

	// RVA: 0x8D65378 Offset: 0x8D65378 VA: 0x8D65378
	public void SetTextureScale(string name, Vector2 value) { }

	// RVA: 0x8D65310 Offset: 0x8D65310 VA: 0x8D65310
	public void SetTextureScale(int nameID, Vector2 value) { }

	// RVA: 0x8D66A44 Offset: 0x8D66A44 VA: 0x8D66A44
	public Vector2 GetTextureOffset(string name) { }

	// RVA: 0x8D66AD8 Offset: 0x8D66AD8 VA: 0x8D66AD8
	public Vector2 GetTextureOffset(int nameID) { }

	// RVA: 0x8D66B44 Offset: 0x8D66B44 VA: 0x8D66B44
	public Vector2 GetTextureScale(string name) { }

	// RVA: 0x8D66BD8 Offset: 0x8D66BD8 VA: 0x8D66BD8
	public Vector2 GetTextureScale(int nameID) { }

	// RVA: 0x8D65D80 Offset: 0x8D65D80 VA: 0x8D65D80
	private void SetColorImpl_Injected(int name, ref Color value) { }

	// RVA: 0x8D65E58 Offset: 0x8D65E58 VA: 0x8D65E58
	private void SetMatrixImpl_Injected(int name, ref Matrix4x4 value) { }

	// RVA: 0x8D66004 Offset: 0x8D66004 VA: 0x8D66004
	private void GetColorImpl_Injected(int name, out Color ret) { }

	// RVA: 0x8D66144 Offset: 0x8D66144 VA: 0x8D66144
	private void GetTextureScaleAndOffsetImpl_Injected(int name, out Vector4 ret) { }

	// RVA: 0x8D66218 Offset: 0x8D66218 VA: 0x8D66218
	private void SetTextureOffsetImpl_Injected(int name, ref Vector2 offset) { }

	// RVA: 0x8D662EC Offset: 0x8D662EC VA: 0x8D662EC
	private void SetTextureScaleImpl_Injected(int name, ref Vector2 scale) { }
}
