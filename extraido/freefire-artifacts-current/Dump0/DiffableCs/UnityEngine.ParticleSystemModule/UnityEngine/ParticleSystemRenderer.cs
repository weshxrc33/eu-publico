// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemRendererScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemRenderer.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[RequireComponent]
public sealed class ParticleSystemRenderer : Renderer // TypeDefIndex: 43778
{

	// Properties
	[NativeName("RenderAlignment")]
	public ParticleSystemRenderSpace alignment { get; set; }
	public ParticleSystemRenderMode renderMode { get; set; }
	public ParticleSystemMeshDistribution meshDistribution { get; set; }
	public ParticleSystemSortMode sortMode { get; set; }
	public float lengthScale { get; set; }
	public float velocityScale { get; set; }
	public float cameraVelocityScale { get; set; }
	public float normalDirection { get; set; }
	public float shadowBias { get; set; }
	public float sortingFudge { get; set; }
	public float minParticleSize { get; set; }
	public float maxParticleSize { get; set; }
	public Vector3 pivot { get; set; }
	public Vector3 flip { get; set; }
	public SpriteMaskInteraction maskInteraction { get; set; }
	public Material trailMaterial { get; set; }
	internal Material oldTrailMaterial { set; }
	public bool enableGPUInstancing { get; set; }
	public bool allowRoll { get; set; }
	public bool freeformStretching { get; set; }
	public bool rotateWithStretchDirection { get; set; }
	public Mesh mesh { get; set; }
	public int meshCount { get; }
	public int activeVertexStreamsCount { get; }
	public int activeTrailVertexStreamsCount { get; }

	// Methods

	[Obsolete("EnableVertexStreams is deprecated. Use SetActiveVertexStreams instead.", false)]
	// RVA: 0x8E0AA60 Offset: 0x8E0AA60 VA: 0x8E0AA60
	public void EnableVertexStreams(ParticleSystemVertexStreams streams) { }

	[Obsolete("DisableVertexStreams is deprecated. Use SetActiveVertexStreams instead.", false)]
	// RVA: 0x8E0B88C Offset: 0x8E0B88C VA: 0x8E0B88C
	public void DisableVertexStreams(ParticleSystemVertexStreams streams) { }

	[Obsolete("AreVertexStreamsEnabled is deprecated. Use GetActiveVertexStreams instead.", false)]
	// RVA: 0x8E0B894 Offset: 0x8E0B894 VA: 0x8E0B894
	public bool AreVertexStreamsEnabled(ParticleSystemVertexStreams streams) { }

	[Obsolete("GetEnabledVertexStreams is deprecated. Use GetActiveVertexStreams instead.", false)]
	// RVA: 0x8E0BB38 Offset: 0x8E0BB38 VA: 0x8E0BB38
	public ParticleSystemVertexStreams GetEnabledVertexStreams(ParticleSystemVertexStreams streams) { }

	[Obsolete("Internal_SetVertexStreams is deprecated. Use SetActiveVertexStreams instead.", false)]
	// RVA: 0x8E0AA68 Offset: 0x8E0AA68 VA: 0x8E0AA68
	internal void Internal_SetVertexStreams(ParticleSystemVertexStreams streams, bool enabled) { }

	[Obsolete("Internal_GetVertexStreams is deprecated. Use GetActiveVertexStreams instead.", false)]
	// RVA: 0x8E0B8BC Offset: 0x8E0B8BC VA: 0x8E0B8BC
	internal ParticleSystemVertexStreams Internal_GetEnabledVertexStreams(ParticleSystemVertexStreams streams) { }

	[Obsolete("BakeMesh with useTransform is deprecated. Use BakeMesh with ParticleSystemBakeMeshOptions instead.", false)]
	// RVA: 0x8E0BC54 Offset: 0x8E0BC54 VA: 0x8E0BC54
	public void BakeMesh(Mesh mesh, bool useTransform = false) { }

	[Obsolete("BakeMesh with useTransform is deprecated. Use BakeMesh with ParticleSystemBakeMeshOptions instead.", false)]
	// RVA: 0x8E0BCCC Offset: 0x8E0BCCC VA: 0x8E0BCCC
	public void BakeMesh(Mesh mesh, Camera camera, bool useTransform = false) { }

	[Obsolete("BakeTrailsMesh with useTransform is deprecated. Use BakeTrailsMesh with ParticleSystemBakeMeshOptions instead.", false)]
	// RVA: 0x8E0BDD4 Offset: 0x8E0BDD4 VA: 0x8E0BDD4
	public void BakeTrailsMesh(Mesh mesh, bool useTransform = false) { }

	[Obsolete("BakeTrailsMesh with useTransform is deprecated. Use BakeTrailsMesh with ParticleSystemBakeMeshOptions instead.", false)]
	// RVA: 0x8E0BE4C Offset: 0x8E0BE4C VA: 0x8E0BE4C
	public void BakeTrailsMesh(Mesh mesh, Camera camera, bool useTransform = false) { }

	// RVA: 0x8E0BF54 Offset: 0x8E0BF54 VA: 0x8E0BF54
	public ParticleSystemRenderSpace get_alignment() { }

	// RVA: 0x8E0BFA4 Offset: 0x8E0BFA4 VA: 0x8E0BFA4
	public void set_alignment(ParticleSystemRenderSpace value) { }

	// RVA: 0x8E0C008 Offset: 0x8E0C008 VA: 0x8E0C008
	public ParticleSystemRenderMode get_renderMode() { }

	// RVA: 0x8E0C058 Offset: 0x8E0C058 VA: 0x8E0C058
	public void set_renderMode(ParticleSystemRenderMode value) { }

	// RVA: 0x8E0C0BC Offset: 0x8E0C0BC VA: 0x8E0C0BC
	public ParticleSystemMeshDistribution get_meshDistribution() { }

	// RVA: 0x8E0C10C Offset: 0x8E0C10C VA: 0x8E0C10C
	public void set_meshDistribution(ParticleSystemMeshDistribution value) { }

	// RVA: 0x8E0C170 Offset: 0x8E0C170 VA: 0x8E0C170
	public ParticleSystemSortMode get_sortMode() { }

	// RVA: 0x8E0C1C0 Offset: 0x8E0C1C0 VA: 0x8E0C1C0
	public void set_sortMode(ParticleSystemSortMode value) { }

	// RVA: 0x8E0C224 Offset: 0x8E0C224 VA: 0x8E0C224
	public float get_lengthScale() { }

	// RVA: 0x8E0C274 Offset: 0x8E0C274 VA: 0x8E0C274
	public void set_lengthScale(float value) { }

	// RVA: 0x8E0C2D8 Offset: 0x8E0C2D8 VA: 0x8E0C2D8
	public float get_velocityScale() { }

	// RVA: 0x8E0C328 Offset: 0x8E0C328 VA: 0x8E0C328
	public void set_velocityScale(float value) { }

	// RVA: 0x8E0C38C Offset: 0x8E0C38C VA: 0x8E0C38C
	public float get_cameraVelocityScale() { }

	// RVA: 0x8E0C3DC Offset: 0x8E0C3DC VA: 0x8E0C3DC
	public void set_cameraVelocityScale(float value) { }

	// RVA: 0x8E0C440 Offset: 0x8E0C440 VA: 0x8E0C440
	public float get_normalDirection() { }

	// RVA: 0x8E0C490 Offset: 0x8E0C490 VA: 0x8E0C490
	public void set_normalDirection(float value) { }

	// RVA: 0x8E0C4F4 Offset: 0x8E0C4F4 VA: 0x8E0C4F4
	public float get_shadowBias() { }

	// RVA: 0x8E0C544 Offset: 0x8E0C544 VA: 0x8E0C544
	public void set_shadowBias(float value) { }

	// RVA: 0x8E0C5A8 Offset: 0x8E0C5A8 VA: 0x8E0C5A8
	public float get_sortingFudge() { }

	// RVA: 0x8E0C5F8 Offset: 0x8E0C5F8 VA: 0x8E0C5F8
	public void set_sortingFudge(float value) { }

	// RVA: 0x8E0C65C Offset: 0x8E0C65C VA: 0x8E0C65C
	public float get_minParticleSize() { }

	// RVA: 0x8E0C6AC Offset: 0x8E0C6AC VA: 0x8E0C6AC
	public void set_minParticleSize(float value) { }

	// RVA: 0x8E0C710 Offset: 0x8E0C710 VA: 0x8E0C710
	public float get_maxParticleSize() { }

	// RVA: 0x8E0C760 Offset: 0x8E0C760 VA: 0x8E0C760
	public void set_maxParticleSize(float value) { }

	// RVA: 0x8E0C7C4 Offset: 0x8E0C7C4 VA: 0x8E0C7C4
	public Vector3 get_pivot() { }

	// RVA: 0x8E0C88C Offset: 0x8E0C88C VA: 0x8E0C88C
	public void set_pivot(Vector3 value) { }

	// RVA: 0x8E0C964 Offset: 0x8E0C964 VA: 0x8E0C964
	public Vector3 get_flip() { }

	// RVA: 0x8E0CA2C Offset: 0x8E0CA2C VA: 0x8E0CA2C
	public void set_flip(Vector3 value) { }

	// RVA: 0x8E0CB04 Offset: 0x8E0CB04 VA: 0x8E0CB04
	public SpriteMaskInteraction get_maskInteraction() { }

	// RVA: 0x8E0CB54 Offset: 0x8E0CB54 VA: 0x8E0CB54
	public void set_maskInteraction(SpriteMaskInteraction value) { }

	// RVA: 0x8E0CBB8 Offset: 0x8E0CBB8 VA: 0x8E0CBB8
	public Material get_trailMaterial() { }

	// RVA: 0x8E0CC08 Offset: 0x8E0CC08 VA: 0x8E0CC08
	public void set_trailMaterial(Material value) { }

	// RVA: 0x8E0CC6C Offset: 0x8E0CC6C VA: 0x8E0CC6C
	internal void set_oldTrailMaterial(Material value) { }

	// RVA: 0x8E0CCD0 Offset: 0x8E0CCD0 VA: 0x8E0CCD0
	public bool get_enableGPUInstancing() { }

	// RVA: 0x8E0CD20 Offset: 0x8E0CD20 VA: 0x8E0CD20
	public void set_enableGPUInstancing(bool value) { }

	// RVA: 0x8E0CD84 Offset: 0x8E0CD84 VA: 0x8E0CD84
	public bool get_allowRoll() { }

	// RVA: 0x8E0CDD4 Offset: 0x8E0CDD4 VA: 0x8E0CDD4
	public void set_allowRoll(bool value) { }

	// RVA: 0x8E0CE38 Offset: 0x8E0CE38 VA: 0x8E0CE38
	public bool get_freeformStretching() { }

	// RVA: 0x8E0CE88 Offset: 0x8E0CE88 VA: 0x8E0CE88
	public void set_freeformStretching(bool value) { }

	// RVA: 0x8E0CEEC Offset: 0x8E0CEEC VA: 0x8E0CEEC
	public bool get_rotateWithStretchDirection() { }

	// RVA: 0x8E0CF3C Offset: 0x8E0CF3C VA: 0x8E0CF3C
	public void set_rotateWithStretchDirection(bool value) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMesh", HasExplicitThis = true)]
	// RVA: 0x8E0CFA0 Offset: 0x8E0CFA0 VA: 0x8E0CFA0
	public Mesh get_mesh() { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetMesh", HasExplicitThis = true)]
	// RVA: 0x8E0CFF0 Offset: 0x8E0CFF0 VA: 0x8E0CFF0
	public void set_mesh(Mesh value) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMeshes", HasExplicitThis = true)]
	[RequiredByNativeCode]
	// RVA: 0x8E0D054 Offset: 0x8E0D054 VA: 0x8E0D054
	public int GetMeshes([Out] Mesh[] meshes) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetMeshes", HasExplicitThis = true)]
	// RVA: 0x8E0D0B8 Offset: 0x8E0D0B8 VA: 0x8E0D0B8
	public void SetMeshes(Mesh[] meshes, int size) { }

	// RVA: 0x8E0D124 Offset: 0x8E0D124 VA: 0x8E0D124
	public void SetMeshes(Mesh[] meshes) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMeshWeightings", HasExplicitThis = true)]
	// RVA: 0x8E0D19C Offset: 0x8E0D19C VA: 0x8E0D19C
	public int GetMeshWeightings([Out] float[] weightings) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetMeshWeightings", HasExplicitThis = true)]
	// RVA: 0x8E0D200 Offset: 0x8E0D200 VA: 0x8E0D200
	public void SetMeshWeightings(float[] weightings, int size) { }

	// RVA: 0x8E0D26C Offset: 0x8E0D26C VA: 0x8E0D26C
	public void SetMeshWeightings(float[] weightings) { }

	// RVA: 0x8E0D2E4 Offset: 0x8E0D2E4 VA: 0x8E0D2E4
	public int get_meshCount() { }

	// RVA: 0x8E0D334 Offset: 0x8E0D334 VA: 0x8E0D334
	public void BakeMesh(Mesh mesh, ParticleSystemBakeMeshOptions options) { }

	// RVA: 0x8E0BD54 Offset: 0x8E0BD54 VA: 0x8E0BD54
	public void BakeMesh(Mesh mesh, Camera camera, ParticleSystemBakeMeshOptions options) { }

	// RVA: 0x8E0D3A4 Offset: 0x8E0D3A4 VA: 0x8E0D3A4
	public void BakeTrailsMesh(Mesh mesh, ParticleSystemBakeMeshOptions options) { }

	// RVA: 0x8E0BED4 Offset: 0x8E0BED4 VA: 0x8E0BED4
	public void BakeTrailsMesh(Mesh mesh, Camera camera, ParticleSystemBakeMeshOptions options) { }

	// RVA: 0x8E0D414 Offset: 0x8E0D414 VA: 0x8E0D414
	public int BakeTexture(ref Texture2D verticesTexture, ParticleSystemBakeTextureOptions options) { }

	// RVA: 0x8E0D458 Offset: 0x8E0D458 VA: 0x8E0D458
	public int BakeTexture(ref Texture2D verticesTexture, Camera camera, ParticleSystemBakeTextureOptions options) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::BakeTextureNoIndices", HasExplicitThis = true)]
	// RVA: 0x8E0D564 Offset: 0x8E0D564 VA: 0x8E0D564
	private Texture2D BakeTextureNoIndicesInternal(Texture2D verticesTexture, Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount) { }

	// RVA: 0x8E0D5EC Offset: 0x8E0D5EC VA: 0x8E0D5EC
	public int BakeTexture(ref Texture2D verticesTexture, ref Texture2D indicesTexture, ParticleSystemBakeTextureOptions options) { }

	// RVA: 0x8E0D6B4 Offset: 0x8E0D6B4 VA: 0x8E0D6B4
	public int BakeTexture(ref Texture2D verticesTexture, ref Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::BakeTexture", HasExplicitThis = true)]
	// RVA: 0x8E0D778 Offset: 0x8E0D778 VA: 0x8E0D778
	private ParticleSystemRenderer.BakeTextureOutput BakeTextureInternal(Texture2D verticesTexture, Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount) { }

	// RVA: 0x8E0D8B8 Offset: 0x8E0D8B8 VA: 0x8E0D8B8
	public int BakeTrailsTexture(ref Texture2D verticesTexture, ref Texture2D indicesTexture, ParticleSystemBakeTextureOptions options) { }

	// RVA: 0x8E0D980 Offset: 0x8E0D980 VA: 0x8E0D980
	public int BakeTrailsTexture(ref Texture2D verticesTexture, ref Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::BakeTrailsTexture", HasExplicitThis = true)]
	// RVA: 0x8E0DA44 Offset: 0x8E0DA44 VA: 0x8E0DA44
	private ParticleSystemRenderer.BakeTextureOutput BakeTrailsTextureInternal(Texture2D verticesTexture, Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount) { }

	// RVA: 0x8E0BB3C Offset: 0x8E0BB3C VA: 0x8E0BB3C
	public int get_activeVertexStreamsCount() { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetActiveVertexStreams", HasExplicitThis = true)]
	// RVA: 0x8E0BBF0 Offset: 0x8E0BBF0 VA: 0x8E0BBF0
	public void SetActiveVertexStreams(List<ParticleSystemVertexStream> streams) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetActiveVertexStreams", HasExplicitThis = true)]
	// RVA: 0x8E0BB8C Offset: 0x8E0BB8C VA: 0x8E0BB8C
	public void GetActiveVertexStreams(List<ParticleSystemVertexStream> streams) { }

	// RVA: 0x8E0DB84 Offset: 0x8E0DB84 VA: 0x8E0DB84
	public int get_activeTrailVertexStreamsCount() { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetActiveTrailVertexStreams", HasExplicitThis = true)]
	// RVA: 0x8E0DBD4 Offset: 0x8E0DBD4 VA: 0x8E0DBD4
	public void SetActiveTrailVertexStreams(List<ParticleSystemVertexStream> streams) { }

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetActiveTrailVertexStreams", HasExplicitThis = true)]
	// RVA: 0x8E0DC38 Offset: 0x8E0DC38 VA: 0x8E0DC38
	public void GetActiveTrailVertexStreams(List<ParticleSystemVertexStream> streams) { }

	// RVA: 0x8E0DC9C Offset: 0x8E0DC9C VA: 0x8E0DC9C
	public void .ctor() { }

	// RVA: 0x8E0C828 Offset: 0x8E0C828 VA: 0x8E0C828
	private void get_pivot_Injected(out Vector3 ret) { }

	// RVA: 0x8E0C900 Offset: 0x8E0C900 VA: 0x8E0C900
	private void set_pivot_Injected(ref Vector3 value) { }

	// RVA: 0x8E0C9C8 Offset: 0x8E0C9C8 VA: 0x8E0C9C8
	private void get_flip_Injected(out Vector3 ret) { }

	// RVA: 0x8E0CAA0 Offset: 0x8E0CAA0 VA: 0x8E0CAA0
	private void set_flip_Injected(ref Vector3 value) { }

	// RVA: 0x8E0D814 Offset: 0x8E0D814 VA: 0x8E0D814
	private void BakeTextureInternal_Injected(Texture2D verticesTexture, Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount, out ParticleSystemRenderer.BakeTextureOutput ret) { }

	// RVA: 0x8E0DAE0 Offset: 0x8E0DAE0 VA: 0x8E0DAE0
	private void BakeTrailsTextureInternal_Injected(Texture2D verticesTexture, Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount, out ParticleSystemRenderer.BakeTextureOutput ret) { }
}

// Dll : UnityEngine.ParticleSystemModule.dll
// Namespace: 
internal struct BakeTextureOutput // TypeDefIndex: 43777
{

	// Fields
	[NativeName("first")]
	internal Texture2D vertices; // 0x0
	[NativeName("second")]
	internal Texture2D indices; // 0x8
}
