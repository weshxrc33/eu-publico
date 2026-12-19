// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
[StaticAccessor("AsyncGPUReadbackManager::GetInstance()")]
public static class AsyncGPUReadback // TypeDefIndex: 42711
{

	// Methods

	// RVA: 0x8DB9A4C Offset: 0x8DB9A4C VA: 0x8DB9A4C
	internal static void ValidateFormat(Texture src, GraphicsFormat dstformat) { }

	// RVA: 0x8DB9BD8 Offset: 0x8DB9BD8 VA: 0x8DB9BD8
	public static AsyncGPUReadbackRequest Request(Texture src, int mipIndex, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	// RVA: 0x8DB9E3C Offset: 0x8DB9E3C VA: 0x8DB9E3C
	public static AsyncGPUReadbackRequest Request(Texture src, int mipIndex, GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) { }

	[NativeMethod("Request")]
	// RVA: 0x8DB9EF4 Offset: 0x8DB9EF4 VA: 0x8DB9EF4
	private static AsyncGPUReadbackRequest Request_Internal_Texture_2(Texture src, int mipIndex, GraphicsFormat dstFormat, AsyncRequestNativeArrayData* data) { }

	// RVA: 0x8DB9F78 Offset: 0x8DB9F78 VA: 0x8DB9F78
	private static void Request_Internal_Texture_2_Injected(Texture src, int mipIndex, GraphicsFormat dstFormat, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret) { }
}
