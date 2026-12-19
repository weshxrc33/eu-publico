// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
[NativeHeader("Runtime/Graphics/AsyncGPUReadbackManaged.h")]
[UsedByNativeCode]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Graphics/Texture.h")]
public struct AsyncGPUReadbackRequest // TypeDefIndex: 42709
{

	// Fields
	internal IntPtr m_Ptr; // 0x0
	internal int m_Version; // 0x8

	// Properties
	public bool done { get; }
	public bool hasError { get; }
	public int layerCount { get; }
	public int layerDataSize { get; }

	// Methods

	// RVA: -1 Offset: -1
	public NativeArray<T> GetData<T>(int layer = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78CEC74 Offset: 0x78CEC74 VA: 0x78CEC74
	|-AsyncGPUReadbackRequest.GetData<byte>
	|
	|-RVA: 0x78CEE28 Offset: 0x78CEE28 VA: 0x78CEE28
	|-AsyncGPUReadbackRequest.GetData<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8DB91B4 Offset: 0x8DB91B4 VA: 0x8DB91B4
	public bool get_done() { }

	// RVA: 0x8DB92A4 Offset: 0x8DB92A4 VA: 0x8DB92A4
	public bool get_hasError() { }

	// RVA: 0x8DB9394 Offset: 0x8DB9394 VA: 0x8DB9394
	public int get_layerCount() { }

	// RVA: 0x8DB9484 Offset: 0x8DB9484 VA: 0x8DB9484
	public int get_layerDataSize() { }

	// RVA: 0x8DB9204 Offset: 0x8DB9204 VA: 0x8DB9204
	private bool IsDone() { }

	// RVA: 0x8DB92F4 Offset: 0x8DB92F4 VA: 0x8DB92F4
	private bool HasError() { }

	// RVA: 0x8DB93E4 Offset: 0x8DB93E4 VA: 0x8DB93E4
	private int GetLayerCount() { }

	// RVA: 0x8DB94D4 Offset: 0x8DB94D4 VA: 0x8DB94D4
	private int GetLayerDataSize() { }

	// RVA: 0x8DB97F4 Offset: 0x8DB97F4 VA: 0x8DB97F4
	internal void SetScriptingCallback(Action<AsyncGPUReadbackRequest> callback) { }

	// RVA: 0x8DB9920 Offset: 0x8DB9920 VA: 0x8DB9920
	private IntPtr GetDataRaw(int layer) { }

	// RVA: 0x8DB9574 Offset: 0x8DB9574 VA: 0x8DB9574
	private static bool IsDone_Injected(ref AsyncGPUReadbackRequest _unity_self) { }

	// RVA: 0x8DB9614 Offset: 0x8DB9614 VA: 0x8DB9614
	private static bool HasError_Injected(ref AsyncGPUReadbackRequest _unity_self) { }

	// RVA: 0x8DB96B4 Offset: 0x8DB96B4 VA: 0x8DB96B4
	private static int GetLayerCount_Injected(ref AsyncGPUReadbackRequest _unity_self) { }

	// RVA: 0x8DB9754 Offset: 0x8DB9754 VA: 0x8DB9754
	private static int GetLayerDataSize_Injected(ref AsyncGPUReadbackRequest _unity_self) { }

	// RVA: 0x8DB9858 Offset: 0x8DB9858 VA: 0x8DB9858
	private static void SetScriptingCallback_Injected(ref AsyncGPUReadbackRequest _unity_self, Action<AsyncGPUReadbackRequest> callback) { }

	// RVA: 0x8DB9984 Offset: 0x8DB9984 VA: 0x8DB9984
	private static IntPtr GetDataRaw_Injected(ref AsyncGPUReadbackRequest _unity_self, int layer) { }
}
