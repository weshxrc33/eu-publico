// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Misc/ResourceManager.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/GpuPrograms/ShaderVariantCollection.h")]
[NativeHeader("Runtime/Shaders/ShaderNameRegistry.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/Shader.h")]
public sealed class Shader : Object // TypeDefIndex: 42284
{

	// Properties
	[Obsolete("Use Graphics.activeTier instead (UnityUpgradable) -> UnityEngine.Graphics.activeTier", false)]
	public static ShaderHardwareTier globalShaderHardwareTier { get; set; }
	[NativeProperty("MaxChunksRuntimeOverride")]
	public static int maximumChunksOverride { get; set; }
	[NativeProperty("MaximumShaderLOD")]
	public int maximumLOD { get; set; }
	[NativeProperty("GlobalMaximumShaderLOD")]
	public static int globalMaximumLOD { get; set; }
	public bool isSupported { get; }
	public static string globalRenderPipeline { get; set; }
	public static GlobalKeyword[] enabledGlobalKeywords { get; }
	public static GlobalKeyword[] globalKeywords { get; }
	public LocalKeywordSpace keywordSpace { get; }
	public int renderQueue { get; }
	internal DisableBatchingType disableBatching { get; }
	public int passCount { get; }
	public int subshaderCount { get; }

	// Methods

	// RVA: 0x8D5E8C8 Offset: 0x8D5E8C8 VA: 0x8D5E8C8
	public static ShaderHardwareTier get_globalShaderHardwareTier() { }

	// RVA: 0x8D5E958 Offset: 0x8D5E958 VA: 0x8D5E958
	public static void set_globalShaderHardwareTier(ShaderHardwareTier value) { }

	// RVA: 0x8D5EA04 Offset: 0x8D5EA04 VA: 0x8D5EA04
	public static Shader Find(string name) { }

	[FreeFunction("GetBuiltinResource<Shader>")]
	// RVA: 0x8D5EAA8 Offset: 0x8D5EAA8 VA: 0x8D5EAA8
	internal static Shader FindBuiltin(string name) { }

	// RVA: 0x8D5EAF8 Offset: 0x8D5EAF8 VA: 0x8D5EAF8
	public static int get_maximumChunksOverride() { }

	// RVA: 0x8D5EB38 Offset: 0x8D5EB38 VA: 0x8D5EB38
	public static void set_maximumChunksOverride(int value) { }

	// RVA: 0x8D5EB88 Offset: 0x8D5EB88 VA: 0x8D5EB88
	public int get_maximumLOD() { }

	// RVA: 0x8D5EBD8 Offset: 0x8D5EBD8 VA: 0x8D5EBD8
	public void set_maximumLOD(int value) { }

	// RVA: 0x8D5EC3C Offset: 0x8D5EC3C VA: 0x8D5EC3C
	public static int get_globalMaximumLOD() { }

	// RVA: 0x8D5EC7C Offset: 0x8D5EC7C VA: 0x8D5EC7C
	public static void set_globalMaximumLOD(int value) { }

	[NativeMethod("IsSupported")]
	// RVA: 0x8D5ECCC Offset: 0x8D5ECCC VA: 0x8D5ECCC
	public bool get_isSupported() { }

	// RVA: 0x8D5ED1C Offset: 0x8D5ED1C VA: 0x8D5ED1C
	public static string get_globalRenderPipeline() { }

	// RVA: 0x8D5ED5C Offset: 0x8D5ED5C VA: 0x8D5ED5C
	public static void set_globalRenderPipeline(string value) { }

	// RVA: 0x8D5EDAC Offset: 0x8D5EDAC VA: 0x8D5EDAC
	public static GlobalKeyword[] get_enabledGlobalKeywords() { }

	// RVA: 0x8D5EE2C Offset: 0x8D5EE2C VA: 0x8D5EE2C
	public static GlobalKeyword[] get_globalKeywords() { }

	// RVA: 0x8D5EEAC Offset: 0x8D5EEAC VA: 0x8D5EEAC
	public LocalKeywordSpace get_keywordSpace() { }

	[FreeFunction("keywords::GetEnabledGlobalKeywords")]
	// RVA: 0x8D5EDEC Offset: 0x8D5EDEC VA: 0x8D5EDEC
	internal static GlobalKeyword[] GetEnabledGlobalKeywords() { }

	[FreeFunction("keywords::GetAllGlobalKeywords")]
	// RVA: 0x8D5EE6C Offset: 0x8D5EE6C VA: 0x8D5EE6C
	internal static GlobalKeyword[] GetAllGlobalKeywords() { }

	[FreeFunction("ShaderScripting::EnableKeyword")]
	// RVA: 0x8D5EF6C Offset: 0x8D5EF6C VA: 0x8D5EF6C
	public static void EnableKeyword(string keyword) { }

	[FreeFunction("ShaderScripting::DisableKeyword")]
	// RVA: 0x8D5EFBC Offset: 0x8D5EFBC VA: 0x8D5EFBC
	public static void DisableKeyword(string keyword) { }

	[FreeFunction("ShaderScripting::IsKeywordEnabled")]
	// RVA: 0x8D5F00C Offset: 0x8D5F00C VA: 0x8D5F00C
	public static bool IsKeywordEnabled(string keyword) { }

	[FreeFunction("ShaderScripting::EnableKeyword")]
	// RVA: 0x8D5F05C Offset: 0x8D5F05C VA: 0x8D5F05C
	internal static void EnableKeywordFast(GlobalKeyword keyword) { }

	[FreeFunction("ShaderScripting::DisableKeyword")]
	// RVA: 0x8D5F110 Offset: 0x8D5F110 VA: 0x8D5F110
	internal static void DisableKeywordFast(GlobalKeyword keyword) { }

	[FreeFunction("ShaderScripting::SetKeyword")]
	// RVA: 0x8D5F1C4 Offset: 0x8D5F1C4 VA: 0x8D5F1C4
	internal static void SetKeywordFast(GlobalKeyword keyword, bool value) { }

	[FreeFunction("ShaderScripting::IsKeywordEnabled")]
	// RVA: 0x8D5F27C Offset: 0x8D5F27C VA: 0x8D5F27C
	internal static bool IsKeywordEnabledFast(GlobalKeyword keyword) { }

	// RVA: 0x8D5F330 Offset: 0x8D5F330 VA: 0x8D5F330
	public static void EnableKeyword(in GlobalKeyword keyword) { }

	// RVA: 0x8D5F398 Offset: 0x8D5F398 VA: 0x8D5F398
	public static void DisableKeyword(in GlobalKeyword keyword) { }

	// RVA: 0x8D5F400 Offset: 0x8D5F400 VA: 0x8D5F400
	public static void SetKeyword(in GlobalKeyword keyword, bool value) { }

	// RVA: 0x8D5F470 Offset: 0x8D5F470 VA: 0x8D5F470
	public static bool IsKeywordEnabled(in GlobalKeyword keyword) { }

	[FreeFunction("ShaderScripting::GetRenderQueue", HasExplicitThis = true)]
	// RVA: 0x8D5F4D8 Offset: 0x8D5F4D8 VA: 0x8D5F4D8
	public int get_renderQueue() { }

	[FreeFunction("ShaderScripting::GetDisableBatchingType", HasExplicitThis = true)]
	// RVA: 0x8D5F528 Offset: 0x8D5F528 VA: 0x8D5F528
	internal DisableBatchingType get_disableBatching() { }

	[FreeFunction]
	// RVA: 0x8D5F578 Offset: 0x8D5F578 VA: 0x8D5F578
	public static void WarmupAllShaders() { }

	[FreeFunction("ShaderScripting::GetCreateGPUProgramFrame")]
	// RVA: 0x8D5F5B8 Offset: 0x8D5F5B8 VA: 0x8D5F5B8
	public static int GetCreateGPUProgramFrame() { }

	[FreeFunction("ShaderScripting::GetParseShaderFrame")]
	// RVA: 0x8D5F5F8 Offset: 0x8D5F5F8 VA: 0x8D5F5F8
	public static int GetParseShaderFrame() { }

	[FreeFunction("ShaderScripting::ResetCreateGPUProgramCount")]
	// RVA: 0x8D5F638 Offset: 0x8D5F638 VA: 0x8D5F638
	public static void ResetCreateGPUProgramCount() { }

	[FreeFunction("ShaderScripting::ResetParseShaderCount")]
	// RVA: 0x8D5F678 Offset: 0x8D5F678 VA: 0x8D5F678
	public static void ResetParseShaderCount() { }

	[FreeFunction("ShaderScripting::GetCreateGPUProgramCount")]
	// RVA: 0x8D5F6B8 Offset: 0x8D5F6B8 VA: 0x8D5F6B8
	public static int GetCreateGPUProgramCount() { }

	[FreeFunction("ShaderScripting::GetParseShaderCount")]
	// RVA: 0x8D5F6F8 Offset: 0x8D5F6F8 VA: 0x8D5F6F8
	public static int GetParseShaderCount() { }

	[FreeFunction("ShaderScripting::GetShaderDebugCompileInfo")]
	// RVA: 0x8D5F738 Offset: 0x8D5F738 VA: 0x8D5F738
	public static string GetShaderDebugCompileInfo() { }

	[FreeFunction("ShaderScripting::GetShaderSimpleCompileInfo")]
	// RVA: 0x8D5F778 Offset: 0x8D5F778 VA: 0x8D5F778
	public static string GetShaderSimpleCompileInfo() { }

	[FreeFunction("ShaderScripting::TagToID")]
	// RVA: 0x8D5F7B8 Offset: 0x8D5F7B8 VA: 0x8D5F7B8
	internal static int TagToID(string name) { }

	[FreeFunction("ShaderScripting::IDToTag")]
	// RVA: 0x8D5F808 Offset: 0x8D5F808 VA: 0x8D5F808
	internal static string IDToTag(int name) { }

	[FreeFunction(Name = "ShaderScripting::PropertyToID", IsThreadSafe = true)]
	// RVA: 0x8D5AD2C Offset: 0x8D5AD2C VA: 0x8D5AD2C
	public static int PropertyToID(string name) { }

	// RVA: 0x8D5F858 Offset: 0x8D5F858 VA: 0x8D5F858
	public Shader GetDependency(string name) { }

	[FreeFunction(Name = "ShaderScripting::GetPassCount", HasExplicitThis = true)]
	// RVA: 0x8D5F8BC Offset: 0x8D5F8BC VA: 0x8D5F8BC
	public int get_passCount() { }

	[FreeFunction(Name = "ShaderScripting::GetSubshaderCount", HasExplicitThis = true)]
	// RVA: 0x8D5F90C Offset: 0x8D5F90C VA: 0x8D5F90C
	public int get_subshaderCount() { }

	[FreeFunction(Name = "ShaderScripting::GetPassCountInSubshader", HasExplicitThis = true)]
	// RVA: 0x8D5F95C Offset: 0x8D5F95C VA: 0x8D5F95C
	public int GetPassCountInSubshader(int subshaderIndex) { }

	// RVA: 0x8D5F9C0 Offset: 0x8D5F9C0 VA: 0x8D5F9C0
	public ShaderTagId FindPassTagValue(int passIndex, ShaderTagId tagName) { }

	// RVA: 0x8D5FB34 Offset: 0x8D5FB34 VA: 0x8D5FB34
	public ShaderTagId FindPassTagValue(int subshaderIndex, int passIndex, ShaderTagId tagName) { }

	// RVA: 0x8D5FD24 Offset: 0x8D5FD24 VA: 0x8D5FD24
	public ShaderTagId FindSubshaderTagValue(int subshaderIndex, ShaderTagId tagName) { }

	[FreeFunction(Name = "ShaderScripting::FindPassTagValue", HasExplicitThis = true)]
	// RVA: 0x8D5FAC8 Offset: 0x8D5FAC8 VA: 0x8D5FAC8
	private int Internal_FindPassTagValue(int passIndex, int tagName) { }

	[FreeFunction(Name = "ShaderScripting::FindPassTagValue", HasExplicitThis = true)]
	// RVA: 0x8D5FCA4 Offset: 0x8D5FCA4 VA: 0x8D5FCA4
	private int Internal_FindPassTagValueInSubShader(int subShaderIndex, int passIndex, int tagName) { }

	[FreeFunction(Name = "ShaderScripting::FindSubshaderTagValue", HasExplicitThis = true)]
	// RVA: 0x8D5FE7C Offset: 0x8D5FE7C VA: 0x8D5FE7C
	private int Internal_FindSubshaderTagValue(int subShaderIndex, int tagName) { }

	[FreeFunction("ShaderScripting::SetGlobalInt")]
	// RVA: 0x8D5FEE8 Offset: 0x8D5FEE8 VA: 0x8D5FEE8
	private static void SetGlobalIntImpl(int name, int value) { }

	[FreeFunction("ShaderScripting::SetGlobalFloat")]
	// RVA: 0x8D5FF4C Offset: 0x8D5FF4C VA: 0x8D5FF4C
	private static void SetGlobalFloatImpl(int name, float value) { }

	[FreeFunction("ShaderScripting::SetGlobalVector")]
	// RVA: 0x8D5FFB0 Offset: 0x8D5FFB0 VA: 0x8D5FFB0
	private static void SetGlobalVectorImpl(int name, Vector4 value) { }

	[FreeFunction("ShaderScripting::SetGlobalMatrix")]
	// RVA: 0x8D60088 Offset: 0x8D60088 VA: 0x8D60088
	private static void SetGlobalMatrixImpl(int name, Matrix4x4 value) { }

	[FreeFunction("ShaderScripting::SetGlobalTexture")]
	// RVA: 0x8D60150 Offset: 0x8D60150 VA: 0x8D60150
	private static void SetGlobalTextureImpl(int name, Texture value) { }

	[FreeFunction("ShaderScripting::SetGlobalRenderTexture")]
	// RVA: 0x8D601B4 Offset: 0x8D601B4 VA: 0x8D601B4
	private static void SetGlobalRenderTextureImpl(int name, RenderTexture value, RenderTextureSubElement element) { }

	[FreeFunction("ShaderScripting::SetGlobalBuffer")]
	// RVA: 0x8D60220 Offset: 0x8D60220 VA: 0x8D60220
	private static void SetGlobalBufferImpl(int name, ComputeBuffer value) { }

	[FreeFunction("ShaderScripting::SetGlobalBuffer")]
	// RVA: 0x8D60284 Offset: 0x8D60284 VA: 0x8D60284
	private static void SetGlobalGraphicsBufferImpl(int name, GraphicsBuffer value) { }

	[FreeFunction("ShaderScripting::SetGlobalConstantBuffer")]
	// RVA: 0x8D602E8 Offset: 0x8D602E8 VA: 0x8D602E8
	private static void SetGlobalConstantBufferImpl(int name, ComputeBuffer value, int offset, int size) { }

	[FreeFunction("ShaderScripting::SetGlobalConstantBuffer")]
	// RVA: 0x8D60368 Offset: 0x8D60368 VA: 0x8D60368
	private static void SetGlobalConstantGraphicsBufferImpl(int name, GraphicsBuffer value, int offset, int size) { }

	[FreeFunction("ShaderScripting::GetGlobalInt")]
	// RVA: 0x8D603E8 Offset: 0x8D603E8 VA: 0x8D603E8
	private static int GetGlobalIntImpl(int name) { }

	[FreeFunction("ShaderScripting::GetGlobalFloat")]
	// RVA: 0x8D60438 Offset: 0x8D60438 VA: 0x8D60438
	private static float GetGlobalFloatImpl(int name) { }

	[FreeFunction("ShaderScripting::GetGlobalVector")]
	// RVA: 0x8D60488 Offset: 0x8D60488 VA: 0x8D60488
	private static Vector4 GetGlobalVectorImpl(int name) { }

	[FreeFunction("ShaderScripting::GetGlobalMatrix")]
	// RVA: 0x8D6054C Offset: 0x8D6054C VA: 0x8D6054C
	private static Matrix4x4 GetGlobalMatrixImpl(int name) { }

	[FreeFunction("ShaderScripting::GetGlobalTexture")]
	// RVA: 0x8D6062C Offset: 0x8D6062C VA: 0x8D6062C
	private static Texture GetGlobalTextureImpl(int name) { }

	[FreeFunction("ShaderScripting::SetGlobalFloatArray")]
	// RVA: 0x8D6067C Offset: 0x8D6067C VA: 0x8D6067C
	private static void SetGlobalFloatArrayImpl(int name, float[] values, int count) { }

	[FreeFunction("ShaderScripting::SetGlobalVectorArray")]
	// RVA: 0x8D606E8 Offset: 0x8D606E8 VA: 0x8D606E8
	private static void SetGlobalVectorArrayImpl(int name, Vector4[] values, int count) { }

	[FreeFunction("ShaderScripting::SetGlobalMatrixArray")]
	// RVA: 0x8D60754 Offset: 0x8D60754 VA: 0x8D60754
	private static void SetGlobalMatrixArrayImpl(int name, Matrix4x4[] values, int count) { }

	[FreeFunction("ShaderScripting::GetGlobalFloatArray")]
	// RVA: 0x8D607C0 Offset: 0x8D607C0 VA: 0x8D607C0
	private static float[] GetGlobalFloatArrayImpl(int name) { }

	[FreeFunction("ShaderScripting::GetGlobalVectorArray")]
	// RVA: 0x8D60810 Offset: 0x8D60810 VA: 0x8D60810
	private static Vector4[] GetGlobalVectorArrayImpl(int name) { }

	[FreeFunction("ShaderScripting::GetGlobalMatrixArray")]
	// RVA: 0x8D60860 Offset: 0x8D60860 VA: 0x8D60860
	private static Matrix4x4[] GetGlobalMatrixArrayImpl(int name) { }

	[FreeFunction("ShaderScripting::GetGlobalFloatArrayCount")]
	// RVA: 0x8D608B0 Offset: 0x8D608B0 VA: 0x8D608B0
	private static int GetGlobalFloatArrayCountImpl(int name) { }

	[FreeFunction("ShaderScripting::GetGlobalVectorArrayCount")]
	// RVA: 0x8D60900 Offset: 0x8D60900 VA: 0x8D60900
	private static int GetGlobalVectorArrayCountImpl(int name) { }

	[FreeFunction("ShaderScripting::GetGlobalMatrixArrayCount")]
	// RVA: 0x8D60950 Offset: 0x8D60950 VA: 0x8D60950
	private static int GetGlobalMatrixArrayCountImpl(int name) { }

	[FreeFunction("ShaderScripting::ExtractGlobalFloatArray")]
	// RVA: 0x8D609A0 Offset: 0x8D609A0 VA: 0x8D609A0
	private static void ExtractGlobalFloatArrayImpl(int name, [Out] float[] val) { }

	[FreeFunction("ShaderScripting::ExtractGlobalVectorArray")]
	// RVA: 0x8D60A04 Offset: 0x8D60A04 VA: 0x8D60A04
	private static void ExtractGlobalVectorArrayImpl(int name, [Out] Vector4[] val) { }

	[FreeFunction("ShaderScripting::ExtractGlobalMatrixArray")]
	// RVA: 0x8D60A68 Offset: 0x8D60A68 VA: 0x8D60A68
	private static void ExtractGlobalMatrixArrayImpl(int name, [Out] Matrix4x4[] val) { }

	// RVA: 0x8D60ACC Offset: 0x8D60ACC VA: 0x8D60ACC
	private static void SetGlobalFloatArray(int name, float[] values, int count) { }

	// RVA: 0x8D60BFC Offset: 0x8D60BFC VA: 0x8D60BFC
	private static void SetGlobalVectorArray(int name, Vector4[] values, int count) { }

	// RVA: 0x8D60D2C Offset: 0x8D60D2C VA: 0x8D60D2C
	private static void SetGlobalMatrixArray(int name, Matrix4x4[] values, int count) { }

	// RVA: 0x8D60E5C Offset: 0x8D60E5C VA: 0x8D60E5C
	private static void ExtractGlobalFloatArray(int name, List<float> values) { }

	// RVA: 0x8D61008 Offset: 0x8D61008 VA: 0x8D61008
	private static void ExtractGlobalVectorArray(int name, List<Vector4> values) { }

	// RVA: 0x8D611B4 Offset: 0x8D611B4 VA: 0x8D611B4
	private static void ExtractGlobalMatrixArray(int name, List<Matrix4x4> values) { }

	// RVA: 0x8D61360 Offset: 0x8D61360 VA: 0x8D61360
	public static void SetGlobalInt(string name, int value) { }

	// RVA: 0x8D61408 Offset: 0x8D61408 VA: 0x8D61408
	public static void SetGlobalInt(int nameID, int value) { }

	// RVA: 0x8D61470 Offset: 0x8D61470 VA: 0x8D61470
	public static void SetGlobalFloat(string name, float value) { }

	// RVA: 0x8D61518 Offset: 0x8D61518 VA: 0x8D61518
	public static void SetGlobalFloat(int nameID, float value) { }

	// RVA: 0x8D6157C Offset: 0x8D6157C VA: 0x8D6157C
	public static void SetGlobalInteger(string name, int value) { }

	// RVA: 0x8D61624 Offset: 0x8D61624 VA: 0x8D61624
	public static void SetGlobalInteger(int nameID, int value) { }

	// RVA: 0x8D61688 Offset: 0x8D61688 VA: 0x8D61688
	public static void SetGlobalVector(string name, Vector4 value) { }

	// RVA: 0x8D61750 Offset: 0x8D61750 VA: 0x8D61750
	public static void SetGlobalVector(int nameID, Vector4 value) { }

	// RVA: 0x8D617C4 Offset: 0x8D617C4 VA: 0x8D617C4
	public static void SetGlobalColor(string name, Color value) { }

	// RVA: 0x8D6188C Offset: 0x8D6188C VA: 0x8D6188C
	public static void SetGlobalColor(int nameID, Color value) { }

	// RVA: 0x8D61900 Offset: 0x8D61900 VA: 0x8D61900
	public static void SetGlobalMatrix(string name, Matrix4x4 value) { }

	// RVA: 0x8D619A0 Offset: 0x8D619A0 VA: 0x8D619A0
	public static void SetGlobalMatrix(int nameID, Matrix4x4 value) { }

	// RVA: 0x8D61A1C Offset: 0x8D61A1C VA: 0x8D61A1C
	public static void SetGlobalTexture(string name, Texture value) { }

	// RVA: 0x8D61AC4 Offset: 0x8D61AC4 VA: 0x8D61AC4
	public static void SetGlobalTexture(int nameID, Texture value) { }

	// RVA: 0x8D61B28 Offset: 0x8D61B28 VA: 0x8D61B28
	public static void SetGlobalTexture(string name, RenderTexture value, RenderTextureSubElement element) { }

	// RVA: 0x8D61BDC Offset: 0x8D61BDC VA: 0x8D61BDC
	public static void SetGlobalTexture(int nameID, RenderTexture value, RenderTextureSubElement element) { }

	// RVA: 0x8D61C48 Offset: 0x8D61C48 VA: 0x8D61C48
	public static void SetGlobalBuffer(string name, ComputeBuffer value) { }

	// RVA: 0x8D61CF0 Offset: 0x8D61CF0 VA: 0x8D61CF0
	public static void SetGlobalBuffer(int nameID, ComputeBuffer value) { }

	// RVA: 0x8D61D54 Offset: 0x8D61D54 VA: 0x8D61D54
	public static void SetGlobalBuffer(string name, GraphicsBuffer value) { }

	// RVA: 0x8D61DFC Offset: 0x8D61DFC VA: 0x8D61DFC
	public static void SetGlobalBuffer(int nameID, GraphicsBuffer value) { }

	// RVA: 0x8D61E60 Offset: 0x8D61E60 VA: 0x8D61E60
	public static void SetGlobalConstantBuffer(string name, ComputeBuffer value, int offset, int size) { }

	// RVA: 0x8D61F10 Offset: 0x8D61F10 VA: 0x8D61F10
	public static void SetGlobalConstantBuffer(int nameID, ComputeBuffer value, int offset, int size) { }

	// RVA: 0x8D61F90 Offset: 0x8D61F90 VA: 0x8D61F90
	public static void SetGlobalConstantBuffer(string name, GraphicsBuffer value, int offset, int size) { }

	// RVA: 0x8D62040 Offset: 0x8D62040 VA: 0x8D62040
	public static void SetGlobalConstantBuffer(int nameID, GraphicsBuffer value, int offset, int size) { }

	// RVA: 0x8D620C0 Offset: 0x8D620C0 VA: 0x8D620C0
	public static void SetGlobalFloatArray(string name, List<float> values) { }

	// RVA: 0x8D62168 Offset: 0x8D62168 VA: 0x8D62168
	public static void SetGlobalFloatArray(int nameID, List<float> values) { }

	// RVA: 0x8D621E4 Offset: 0x8D621E4 VA: 0x8D621E4
	public static void SetGlobalFloatArray(string name, float[] values) { }

	// RVA: 0x8D62248 Offset: 0x8D62248 VA: 0x8D62248
	public static void SetGlobalFloatArray(int nameID, float[] values) { }

	// RVA: 0x8D62260 Offset: 0x8D62260 VA: 0x8D62260
	public static void SetGlobalVectorArray(string name, List<Vector4> values) { }

	// RVA: 0x8D62308 Offset: 0x8D62308 VA: 0x8D62308
	public static void SetGlobalVectorArray(int nameID, List<Vector4> values) { }

	// RVA: 0x8D62384 Offset: 0x8D62384 VA: 0x8D62384
	public static void SetGlobalVectorArray(string name, Vector4[] values) { }

	// RVA: 0x8D623E8 Offset: 0x8D623E8 VA: 0x8D623E8
	public static void SetGlobalVectorArray(int nameID, Vector4[] values) { }

	// RVA: 0x8D62400 Offset: 0x8D62400 VA: 0x8D62400
	public static void SetGlobalMatrixArray(string name, List<Matrix4x4> values) { }

	// RVA: 0x8D624A8 Offset: 0x8D624A8 VA: 0x8D624A8
	public static void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values) { }

	// RVA: 0x8D62524 Offset: 0x8D62524 VA: 0x8D62524
	public static void SetGlobalMatrixArray(string name, Matrix4x4[] values) { }

	// RVA: 0x8D62588 Offset: 0x8D62588 VA: 0x8D62588
	public static void SetGlobalMatrixArray(int nameID, Matrix4x4[] values) { }

	// RVA: 0x8D625A0 Offset: 0x8D625A0 VA: 0x8D625A0
	public static int GetGlobalInt(string name) { }

	// RVA: 0x8D62644 Offset: 0x8D62644 VA: 0x8D62644
	public static int GetGlobalInt(int nameID) { }

	// RVA: 0x8D626A4 Offset: 0x8D626A4 VA: 0x8D626A4
	public static float GetGlobalFloat(string name) { }

	// RVA: 0x8D62734 Offset: 0x8D62734 VA: 0x8D62734
	public static float GetGlobalFloat(int nameID) { }

	// RVA: 0x8D62784 Offset: 0x8D62784 VA: 0x8D62784
	public static int GetGlobalInteger(string name) { }

	// RVA: 0x8D62814 Offset: 0x8D62814 VA: 0x8D62814
	public static int GetGlobalInteger(int nameID) { }

	// RVA: 0x8D62864 Offset: 0x8D62864 VA: 0x8D62864
	public static Vector4 GetGlobalVector(string name) { }

	// RVA: 0x8D6290C Offset: 0x8D6290C VA: 0x8D6290C
	public static Vector4 GetGlobalVector(int nameID) { }

	// RVA: 0x8D6296C Offset: 0x8D6296C VA: 0x8D6296C
	public static Color GetGlobalColor(string name) { }

	// RVA: 0x8D62A14 Offset: 0x8D62A14 VA: 0x8D62A14
	public static Color GetGlobalColor(int nameID) { }

	// RVA: 0x8D62A74 Offset: 0x8D62A74 VA: 0x8D62A74
	public static Matrix4x4 GetGlobalMatrix(string name) { }

	// RVA: 0x8D62B28 Offset: 0x8D62B28 VA: 0x8D62B28
	public static Matrix4x4 GetGlobalMatrix(int nameID) { }

	// RVA: 0x8D62BAC Offset: 0x8D62BAC VA: 0x8D62BAC
	public static Texture GetGlobalTexture(string name) { }

	// RVA: 0x8D62C3C Offset: 0x8D62C3C VA: 0x8D62C3C
	public static Texture GetGlobalTexture(int nameID) { }

	// RVA: 0x8D62C8C Offset: 0x8D62C8C VA: 0x8D62C8C
	public static float[] GetGlobalFloatArray(string name) { }

	// RVA: 0x8D62D68 Offset: 0x8D62D68 VA: 0x8D62D68
	public static float[] GetGlobalFloatArray(int nameID) { }

	// RVA: 0x8D62E00 Offset: 0x8D62E00 VA: 0x8D62E00
	public static Vector4[] GetGlobalVectorArray(string name) { }

	// RVA: 0x8D62EDC Offset: 0x8D62EDC VA: 0x8D62EDC
	public static Vector4[] GetGlobalVectorArray(int nameID) { }

	// RVA: 0x8D62F74 Offset: 0x8D62F74 VA: 0x8D62F74
	public static Matrix4x4[] GetGlobalMatrixArray(string name) { }

	// RVA: 0x8D63050 Offset: 0x8D63050 VA: 0x8D63050
	public static Matrix4x4[] GetGlobalMatrixArray(int nameID) { }

	// RVA: 0x8D630E8 Offset: 0x8D630E8 VA: 0x8D630E8
	public static void GetGlobalFloatArray(string name, List<float> values) { }

	// RVA: 0x8D63158 Offset: 0x8D63158 VA: 0x8D63158
	public static void GetGlobalFloatArray(int nameID, List<float> values) { }

	// RVA: 0x8D6315C Offset: 0x8D6315C VA: 0x8D6315C
	public static void GetGlobalVectorArray(string name, List<Vector4> values) { }

	// RVA: 0x8D631CC Offset: 0x8D631CC VA: 0x8D631CC
	public static void GetGlobalVectorArray(int nameID, List<Vector4> values) { }

	// RVA: 0x8D631D0 Offset: 0x8D631D0 VA: 0x8D631D0
	public static void GetGlobalMatrixArray(string name, List<Matrix4x4> values) { }

	// RVA: 0x8D63240 Offset: 0x8D63240 VA: 0x8D63240
	public static void GetGlobalMatrixArray(int nameID, List<Matrix4x4> values) { }

	// RVA: 0x8D63244 Offset: 0x8D63244 VA: 0x8D63244
	private void .ctor() { }

	[FreeFunction("ShaderScripting::GetPropertyName")]
	// RVA: 0x8D632CC Offset: 0x8D632CC VA: 0x8D632CC
	private static string GetPropertyName(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::GetPropertyNameId")]
	// RVA: 0x8D63330 Offset: 0x8D63330 VA: 0x8D63330
	private static int GetPropertyNameId(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::GetPropertyType")]
	// RVA: 0x8D63394 Offset: 0x8D63394 VA: 0x8D63394
	private static ShaderPropertyType GetPropertyType(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::GetPropertyDescription")]
	// RVA: 0x8D633F8 Offset: 0x8D633F8 VA: 0x8D633F8
	private static string GetPropertyDescription(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::GetPropertyFlags")]
	// RVA: 0x8D6345C Offset: 0x8D6345C VA: 0x8D6345C
	private static ShaderPropertyFlags GetPropertyFlags(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::GetPropertyAttributes")]
	// RVA: 0x8D634C0 Offset: 0x8D634C0 VA: 0x8D634C0
	private static string[] GetPropertyAttributes(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::GetPropertyDefaultIntValue")]
	// RVA: 0x8D63524 Offset: 0x8D63524 VA: 0x8D63524
	private static int GetPropertyDefaultIntValue(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::GetPropertyDefaultValue")]
	// RVA: 0x8D63588 Offset: 0x8D63588 VA: 0x8D63588
	private static Vector4 GetPropertyDefaultValue(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::GetPropertyTextureDimension")]
	// RVA: 0x8D63664 Offset: 0x8D63664 VA: 0x8D63664
	private static TextureDimension GetPropertyTextureDimension(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::GetPropertyTextureDefaultName")]
	// RVA: 0x8D636C8 Offset: 0x8D636C8 VA: 0x8D636C8
	private static string GetPropertyTextureDefaultName(Shader shader, int propertyIndex) { }

	[FreeFunction("ShaderScripting::FindTextureStack")]
	// RVA: 0x8D6372C Offset: 0x8D6372C VA: 0x8D6372C
	private static bool FindTextureStackImpl(Shader s, int propertyIdx, out string stackName, out int layerIndex) { }

	// RVA: 0x8D637AC Offset: 0x8D637AC VA: 0x8D637AC
	private static void CheckPropertyIndex(Shader s, int propertyIndex) { }

	// RVA: 0x8D6385C Offset: 0x8D6385C VA: 0x8D6385C
	public int GetPropertyCount() { }

	// RVA: 0x8D638AC Offset: 0x8D638AC VA: 0x8D638AC
	public int FindPropertyIndex(string propertyName) { }

	// RVA: 0x8D63910 Offset: 0x8D63910 VA: 0x8D63910
	public string GetPropertyName(int propertyIndex) { }

	// RVA: 0x8D6397C Offset: 0x8D6397C VA: 0x8D6397C
	public int GetPropertyNameId(int propertyIndex) { }

	// RVA: 0x8D639E8 Offset: 0x8D639E8 VA: 0x8D639E8
	public ShaderPropertyType GetPropertyType(int propertyIndex) { }

	// RVA: 0x8D63A54 Offset: 0x8D63A54 VA: 0x8D63A54
	public string GetPropertyDescription(int propertyIndex) { }

	// RVA: 0x8D63AC0 Offset: 0x8D63AC0 VA: 0x8D63AC0
	public ShaderPropertyFlags GetPropertyFlags(int propertyIndex) { }

	// RVA: 0x8D63B2C Offset: 0x8D63B2C VA: 0x8D63B2C
	public string[] GetPropertyAttributes(int propertyIndex) { }

	// RVA: 0x8D63B98 Offset: 0x8D63B98 VA: 0x8D63B98
	public float GetPropertyDefaultFloatValue(int propertyIndex) { }

	// RVA: 0x8D63C90 Offset: 0x8D63C90 VA: 0x8D63C90
	public Vector4 GetPropertyDefaultVectorValue(int propertyIndex) { }

	// RVA: 0x8D63D88 Offset: 0x8D63D88 VA: 0x8D63D88
	public Vector2 GetPropertyRangeLimits(int propertyIndex) { }

	// RVA: 0x8D63E7C Offset: 0x8D63E7C VA: 0x8D63E7C
	public int GetPropertyDefaultIntValue(int propertyIndex) { }

	// RVA: 0x8D63F70 Offset: 0x8D63F70 VA: 0x8D63F70
	public TextureDimension GetPropertyTextureDimension(int propertyIndex) { }

	// RVA: 0x8D64064 Offset: 0x8D64064 VA: 0x8D64064
	public string GetPropertyTextureDefaultName(int propertyIndex) { }

	// RVA: 0x8D64158 Offset: 0x8D64158 VA: 0x8D64158
	public bool FindTextureStack(int propertyIndex, out string stackName, out int layerIndex) { }

	// RVA: 0x8D5EF08 Offset: 0x8D5EF08 VA: 0x8D5EF08
	private void get_keywordSpace_Injected(out LocalKeywordSpace ret) { }

	// RVA: 0x8D5F0C0 Offset: 0x8D5F0C0 VA: 0x8D5F0C0
	private static void EnableKeywordFast_Injected(ref GlobalKeyword keyword) { }

	// RVA: 0x8D5F174 Offset: 0x8D5F174 VA: 0x8D5F174
	private static void DisableKeywordFast_Injected(ref GlobalKeyword keyword) { }

	// RVA: 0x8D5F218 Offset: 0x8D5F218 VA: 0x8D5F218
	private static void SetKeywordFast_Injected(ref GlobalKeyword keyword, bool value) { }

	// RVA: 0x8D5F2E0 Offset: 0x8D5F2E0 VA: 0x8D5F2E0
	private static bool IsKeywordEnabledFast_Injected(ref GlobalKeyword keyword) { }

	// RVA: 0x8D60024 Offset: 0x8D60024 VA: 0x8D60024
	private static void SetGlobalVectorImpl_Injected(int name, ref Vector4 value) { }

	// RVA: 0x8D600EC Offset: 0x8D600EC VA: 0x8D600EC
	private static void SetGlobalMatrixImpl_Injected(int name, ref Matrix4x4 value) { }

	// RVA: 0x8D604E8 Offset: 0x8D604E8 VA: 0x8D604E8
	private static void GetGlobalVectorImpl_Injected(int name, out Vector4 ret) { }

	// RVA: 0x8D605C8 Offset: 0x8D605C8 VA: 0x8D605C8
	private static void GetGlobalMatrixImpl_Injected(int name, out Matrix4x4 ret) { }

	// RVA: 0x8D635F8 Offset: 0x8D635F8 VA: 0x8D635F8
	private static void GetPropertyDefaultValue_Injected(Shader shader, int propertyIndex, out Vector4 ret) { }
}
