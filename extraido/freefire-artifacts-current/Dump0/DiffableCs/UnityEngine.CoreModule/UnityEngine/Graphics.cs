// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[NativeHeader("Runtime/Graphics/CopyTexture.h")]
[NativeHeader("Runtime/Graphics/ColorGamut.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Camera/LightProbeProxyVolume.h")]
public class Graphics // TypeDefIndex: 42267
{

	// Fields
	internal static readonly int kMaxDrawMeshInstanceCount; // 0x0
	internal static Dictionary<int, RenderInstancedDataLayout> s_RenderInstancedDataLayouts; // 0x8

	// Properties
	[StaticAccessor("GetGfxDevice()")]
	public static GraphicsTier activeTier { get; set; }

	// Methods

	[FreeFunction("GraphicsScripting::GetMaxDrawMeshInstanceCount", IsThreadSafe = true)]
	// RVA: 0x8D517A4 Offset: 0x8D517A4 VA: 0x8D517A4
	private static int Internal_GetMaxDrawMeshInstanceCount() { }

	// RVA: 0x8D517E4 Offset: 0x8D517E4 VA: 0x8D517E4
	public static GraphicsTier get_activeTier() { }

	// RVA: 0x8D51824 Offset: 0x8D51824 VA: 0x8D51824
	public static void set_activeTier(GraphicsTier value) { }

	[FreeFunction("GraphicsScripting::DrawMeshNow")]
	// RVA: 0x8D51874 Offset: 0x8D51874 VA: 0x8D51874
	private static void Internal_DrawMeshNow1(Mesh mesh, int subsetIndex, Vector3 position, Quaternion rotation) { }

	[FreeFunction("GraphicsScripting::DrawMeshNow")]
	// RVA: 0x8D519BC Offset: 0x8D519BC VA: 0x8D519BC
	private static void Internal_DrawMeshNow2(Mesh mesh, int subsetIndex, Matrix4x4 matrix) { }

	[VisibleToOtherModules]
	[FreeFunction(m_StartTime = , SphereRegions = , m_CurFinishCallBack = , TermData = , leftDoor = , , , , , BlackHolePosition = , , circles = , CurPhaseStartTime = , , ItemMaterialNode1_NoAlpha = , , , BatterySpawnPoints = , colliders = , Height = , )]
	// RVA: 0x8D51ADC Offset: 0x8D51ADC VA: 0x8D51ADC
	internal static void Internal_DrawTexture(ref Internal_DrawTextureArguments args) { }

	[FreeFunction("GraphicsScripting::DrawMesh")]
	// RVA: 0x8D51B2C Offset: 0x8D51B2C VA: 0x8D51B2C
	private static void Internal_DrawMesh(Mesh mesh, int submeshIndex, Matrix4x4 matrix, Material material, int layer, Camera camera, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	[FreeFunction("GraphicsScripting::DrawMeshInstanced")]
	// RVA: 0x8D51CFC Offset: 0x8D51CFC VA: 0x8D51CFC
	private static void Internal_DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	[FreeFunction("GraphicsScripting::BlitMaterial")]
	// RVA: 0x8D51DC0 Offset: 0x8D51DC0 VA: 0x8D51DC0
	private static void Internal_BlitMaterial5(Texture source, RenderTexture dest, Material mat, int pass, bool setRT) { }

	[FreeFunction("GraphicsScripting::Blit")]
	// RVA: 0x8D51E48 Offset: 0x8D51E48 VA: 0x8D51E48
	private static void Blit2(Texture source, RenderTexture dest) { }

	[FreeFunction("GraphicsScripting::Blit")]
	// RVA: 0x8D51EAC Offset: 0x8D51EAC VA: 0x8D51EAC
	private static void Blit4(Texture source, RenderTexture dest, Vector2 scale, Vector2 offset) { }

	[NativeMethod(Name = "GraphicsScripting::ExecuteCommandBuffer", IsFreeFunction = true, ThrowsException = true)]
	// RVA: 0x8D51FEC Offset: 0x8D51FEC VA: 0x8D51FEC
	public static void ExecuteCommandBuffer(CommandBuffer buffer) { }

	[FreeFunction("GraphicsScripting::SetExtractRenderNodePerJob")]
	// RVA: 0x8D5203C Offset: 0x8D5203C VA: 0x8D5203C
	public static void SetExtractRenderNodePerJob(int count) { }

	[FreeFunction("GraphicsScripting::SetSkinMeshRenderSkipBlendRuntimeEnabled")]
	// RVA: 0x8D5208C Offset: 0x8D5208C VA: 0x8D5208C
	public static void SetSkinMeshRenderSkipBlendRuntimeEnabled(bool enabled) { }

	// RVA: 0x8D520DC Offset: 0x8D520DC VA: 0x8D520DC
	private static void DrawTextureImpl(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Color color, Material mat, int pass) { }

	// RVA: 0x8D52268 Offset: 0x8D52268 VA: 0x8D52268
	public static void DrawTexture(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Material mat, int pass) { }

	// RVA: 0x8D5238C Offset: 0x8D5238C VA: 0x8D5238C
	public static void DrawTexture(Rect screenRect, Texture texture, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Material mat, int pass) { }

	// RVA: 0x8D524E8 Offset: 0x8D524E8 VA: 0x8D524E8
	public static void DrawTexture(Rect screenRect, Texture texture, Material mat, int pass) { }

	// RVA: 0x8D5266C Offset: 0x8D5266C VA: 0x8D5266C
	public static void DrawMeshNow(Mesh mesh, Vector3 position, Quaternion rotation, int materialIndex) { }

	// RVA: 0x8D52840 Offset: 0x8D52840 VA: 0x8D52840
	public static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix, int materialIndex) { }

	// RVA: 0x8D529F0 Offset: 0x8D529F0 VA: 0x8D529F0
	public static void DrawMeshNow(Mesh mesh, Vector3 position, Quaternion rotation) { }

	// RVA: 0x8D52AAC Offset: 0x8D52AAC VA: 0x8D52AAC
	public static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix) { }

	// RVA: 0x8D52B34 Offset: 0x8D52B34 VA: 0x8D52B34
	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	// RVA: 0x8D52D40 Offset: 0x8D52D40 VA: 0x8D52D40
	public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	// RVA: 0x8D532A8 Offset: 0x8D532A8 VA: 0x8D532A8
	public static void Blit(Texture source, RenderTexture dest) { }

	// RVA: 0x8D53360 Offset: 0x8D53360 VA: 0x8D53360
	public static void Blit(Texture source, RenderTexture dest, Vector2 scale, Vector2 offset) { }

	// RVA: 0x8D53490 Offset: 0x8D53490 VA: 0x8D53490
	public static void Blit(Texture source, RenderTexture dest, Material mat, int pass) { }

	// RVA: 0x8D53550 Offset: 0x8D53550 VA: 0x8D53550
	public static void Blit(Texture source, RenderTexture dest, Material mat) { }

	[ExcludeFromDocs]
	// RVA: 0x8D53654 Offset: 0x8D53654 VA: 0x8D53654
	public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer) { }

	[ExcludeFromDocs]
	// RVA: 0x8D537BC Offset: 0x8D537BC VA: 0x8D537BC
	public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties) { }

	[ExcludeFromDocs]
	// RVA: 0x8D53938 Offset: 0x8D53938 VA: 0x8D53938
	public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, bool castShadows, bool receiveShadows) { }

	[ExcludeFromDocs]
	// RVA: 0x8D53AF0 Offset: 0x8D53AF0 VA: 0x8D53AF0
	public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, ShadowCastingMode castShadows) { }

	[ExcludeFromDocs]
	// RVA: 0x8D53C78 Offset: 0x8D53C78 VA: 0x8D53C78
	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer) { }

	[ExcludeFromDocs]
	// RVA: 0x8D53D38 Offset: 0x8D53D38 VA: 0x8D53D38
	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties) { }

	[ExcludeFromDocs]
	// RVA: 0x8D53E14 Offset: 0x8D53E14 VA: 0x8D53E14
	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, bool castShadows, bool receiveShadows) { }

	[ExcludeFromDocs]
	// RVA: 0x8D53EF8 Offset: 0x8D53EF8 VA: 0x8D53EF8
	public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer) { }

	[ExcludeFromDocs]
	// RVA: 0x8D53FCC Offset: 0x8D53FCC VA: 0x8D53FCC
	public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera) { }

	[ExcludeFromDocs]
	// RVA: 0x8D540AC Offset: 0x8D540AC VA: 0x8D540AC
	public static void DrawTexture(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Material mat) { }

	[ExcludeFromDocs]
	// RVA: 0x8D5421C Offset: 0x8D5421C VA: 0x8D5421C
	public static void DrawTexture(Rect screenRect, Texture texture, Material mat) { }

	// RVA: 0x8D542B8 Offset: 0x8D542B8 VA: 0x8D542B8
	private static void .cctor() { }

	// RVA: 0x8D5193C Offset: 0x8D5193C VA: 0x8D5193C
	private static void Internal_DrawMeshNow1_Injected(Mesh mesh, int subsetIndex, ref Vector3 position, ref Quaternion rotation) { }

	// RVA: 0x8D51A70 Offset: 0x8D51A70 VA: 0x8D51A70
	private static void Internal_DrawMeshNow2_Injected(Mesh mesh, int subsetIndex, ref Matrix4x4 matrix) { }

	// RVA: 0x8D51C38 Offset: 0x8D51C38 VA: 0x8D51C38
	private static void Internal_DrawMesh_Injected(Mesh mesh, int submeshIndex, ref Matrix4x4 matrix, Material material, int layer, Camera camera, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	// RVA: 0x8D51F6C Offset: 0x8D51F6C VA: 0x8D51F6C
	private static void Blit4_Injected(Texture source, RenderTexture dest, ref Vector2 scale, ref Vector2 offset) { }
}
