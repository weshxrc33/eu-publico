// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
[NativeHeader("Runtime/Shaders/RayTracingShader.h")]
[NativeType("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
[UsedByNativeCode]
[NativeHeader("Runtime/Export/Graphics/RenderingCommandBuffer.bindings.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
public class CommandBuffer : IDisposable // TypeDefIndex: 42754
{

	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public string name { set; }

	// Methods

	[FreeFunction("RenderingCommandBuffer_Bindings::InitBuffer")]
	// RVA: 0x8DBB430 Offset: 0x8DBB430 VA: 0x8DBB430
	private static IntPtr InitBuffer() { }

	[FreeFunction("RenderingCommandBuffer_Bindings::ReleaseBuffer", HasExplicitThis = true, IsThreadSafe = true)]
	// RVA: 0x8DBB470 Offset: 0x8DBB470 VA: 0x8DBB470
	private void ReleaseBuffer() { }

	// RVA: 0x8DBB4C0 Offset: 0x8DBB4C0 VA: 0x8DBB4C0
	public void set_name(string value) { }

	[NativeMethod("ClearCommands")]
	// RVA: 0x8DBB524 Offset: 0x8DBB524 VA: 0x8DBB524
	public void Clear() { }

	[FreeFunction("RenderingCommandBuffer_Bindings::Internal_DrawMesh", HasExplicitThis = true)]
	// RVA: 0x8DBB574 Offset: 0x8DBB574 VA: 0x8DBB574
	private void Internal_DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	[NativeMethod("AddDrawRenderer")]
	// RVA: 0x8DBB6BC Offset: 0x8DBB6BC VA: 0x8DBB6BC
	private void Internal_DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	[FreeFunction("RenderingCommandBuffer_Bindings::Blit_Texture", HasExplicitThis = true)]
	// RVA: 0x8DBB744 Offset: 0x8DBB744 VA: 0x8DBB744
	private void Blit_Texture(Texture source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	[FreeFunction("RenderingCommandBuffer_Bindings::Blit_Identifier", HasExplicitThis = true)]
	// RVA: 0x8DBB890 Offset: 0x8DBB890 VA: 0x8DBB890
	private void Blit_Identifier(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	[FreeFunction("RenderingCommandBuffer_Bindings::GetTemporaryRT", HasExplicitThis = true)]
	// RVA: 0x8DBB9DC Offset: 0x8DBB9DC VA: 0x8DBB9DC
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, GraphicsFormat format, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode, bool useDynamicScale) { }

	// RVA: 0x8DBBA98 Offset: 0x8DBBA98 VA: 0x8DBBA98
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, GraphicsFormat format, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode) { }

	// RVA: 0x8DBBB50 Offset: 0x8DBBB50 VA: 0x8DBBB50
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, GraphicsFormat format, int antiAliasing) { }

	// RVA: 0x8DBBC04 Offset: 0x8DBBC04 VA: 0x8DBBC04
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, GraphicsFormat format) { }

	// RVA: 0x8DBBCAC Offset: 0x8DBBCAC VA: 0x8DBBCAC
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format) { }

	// RVA: 0x8DBBEC0 Offset: 0x8DBBEC0 VA: 0x8DBBEC0
	public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter) { }

	[FreeFunction("RenderingCommandBuffer_Bindings::ReleaseTemporaryRT", HasExplicitThis = true)]
	// RVA: 0x8DBBF70 Offset: 0x8DBBF70 VA: 0x8DBBF70
	public void ReleaseTemporaryRT(int nameID) { }

	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalVector", HasExplicitThis = true)]
	// RVA: 0x8DBBFD4 Offset: 0x8DBBFD4 VA: 0x8DBBFD4
	public void SetGlobalVector(int nameID, Vector4 value) { }

	[FreeFunction("RenderingCommandBuffer_Bindings::SetGlobalColor", HasExplicitThis = true)]
	// RVA: 0x8DBC0AC Offset: 0x8DBC0AC VA: 0x8DBC0AC
	public void SetGlobalColor(int nameID, Color value) { }

	[FreeFunction("RenderingCommandBuffer_Bindings::EnableShaderKeyword", HasExplicitThis = true)]
	// RVA: 0x8DBC184 Offset: 0x8DBC184 VA: 0x8DBC184
	public void EnableShaderKeyword(string keyword) { }

	[FreeFunction("RenderingCommandBuffer_Bindings::ValidateAgainstExecutionFlags", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DBC1E8 Offset: 0x8DBC1E8 VA: 0x8DBC1E8
	private bool ValidateAgainstExecutionFlags(CommandBufferExecutionFlags requiredFlags, CommandBufferExecutionFlags invalidFlags) { }

	// RVA: 0x8DBC254 Offset: 0x8DBC254 VA: 0x8DBC254
	public void SetRenderTarget(RenderTargetIdentifier rt) { }

	// RVA: 0x8DBC39C Offset: 0x8DBC39C VA: 0x8DBC39C
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth) { }

	// RVA: 0x8DBC300 Offset: 0x8DBC300 VA: 0x8DBC300
	private void SetRenderTargetSingle_Internal(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	// RVA: 0x8DBC464 Offset: 0x8DBC464 VA: 0x8DBC464
	private void SetRenderTargetColorDepth_Internal(RenderTargetIdentifier color, RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }

	// RVA: 0x8DBC638 Offset: 0x8DBC638 VA: 0x8DBC638 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8DBC754 Offset: 0x8DBC754 VA: 0x8DBC754 Slot: 4
	public void Dispose() { }

	// RVA: 0x8DBC6F4 Offset: 0x8DBC6F4 VA: 0x8DBC6F4
	private void Dispose(bool disposing) { }

	// RVA: 0x8DBC828 Offset: 0x8DBC828 VA: 0x8DBC828
	public void .ctor() { }

	// RVA: 0x8DBC884 Offset: 0x8DBC884 VA: 0x8DBC884
	public void Release() { }

	// RVA: 0x8DBC958 Offset: 0x8DBC958 VA: 0x8DBC958
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	[ExcludeFromDocs]
	// RVA: 0x8DBCC2C Offset: 0x8DBCC2C VA: 0x8DBCC2C
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass) { }

	[ExcludeFromDocs]
	// RVA: 0x8DBCC60 Offset: 0x8DBCC60 VA: 0x8DBCC60
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex) { }

	[ExcludeFromDocs]
	// RVA: 0x8DBCC98 Offset: 0x8DBCC98 VA: 0x8DBCC98
	public void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material) { }

	// RVA: 0x8DBCCD4 Offset: 0x8DBCCD4 VA: 0x8DBCCD4
	public void DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass) { }

	[ExcludeFromDocs]
	// RVA: 0x8DBCF3C Offset: 0x8DBCF3C VA: 0x8DBCF3C
	public void DrawRenderer(Renderer renderer, Material material, int submeshIndex) { }

	[ExcludeFromDocs]
	// RVA: 0x8DBCF44 Offset: 0x8DBCF44 VA: 0x8DBCF44
	public void DrawRenderer(Renderer renderer, Material material) { }

	// RVA: 0x8DBCF50 Offset: 0x8DBCF50 VA: 0x8DBCF50
	public void Blit(Texture source, RenderTargetIdentifier dest, Material mat) { }

	// RVA: 0x8DBD020 Offset: 0x8DBD020 VA: 0x8DBD020
	public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest) { }

	// RVA: 0x8DBD0EC Offset: 0x8DBD0EC VA: 0x8DBD0EC
	public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat) { }

	// RVA: 0x8DBD1BC Offset: 0x8DBD1BC VA: 0x8DBD1BC
	public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat, int pass) { }

	// RVA: 0x8DBD298 Offset: 0x8DBD298 VA: 0x8DBD298
	public void SetGlobalVector(string name, Vector4 value) { }

	// RVA: 0x8DBD32C Offset: 0x8DBD32C VA: 0x8DBD32C
	public void SetGlobalColor(string name, Color value) { }

	// RVA: 0x8DBB618 Offset: 0x8DBB618 VA: 0x8DBB618
	private void Internal_DrawMesh_Injected(Mesh mesh, ref Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties) { }

	// RVA: 0x8DBB7EC Offset: 0x8DBB7EC VA: 0x8DBB7EC
	private void Blit_Texture_Injected(Texture source, ref RenderTargetIdentifier dest, Material mat, int pass, ref Vector2 scale, ref Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	// RVA: 0x8DBB938 Offset: 0x8DBB938 VA: 0x8DBB938
	private void Blit_Identifier_Injected(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, ref Vector2 scale, ref Vector2 offset, int sourceDepthSlice, int destDepthSlice) { }

	// RVA: 0x8DBC040 Offset: 0x8DBC040 VA: 0x8DBC040
	private void SetGlobalVector_Injected(int nameID, ref Vector4 value) { }

	// RVA: 0x8DBC118 Offset: 0x8DBC118 VA: 0x8DBC118
	private void SetGlobalColor_Injected(int nameID, ref Color value) { }

	// RVA: 0x8DBC500 Offset: 0x8DBC500 VA: 0x8DBC500
	private void SetRenderTargetSingle_Internal_Injected(ref RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	// RVA: 0x8DBC59C Offset: 0x8DBC59C VA: 0x8DBC59C
	private void SetRenderTargetColorDepth_Internal_Injected(ref RenderTargetIdentifier color, ref RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags) { }
}
