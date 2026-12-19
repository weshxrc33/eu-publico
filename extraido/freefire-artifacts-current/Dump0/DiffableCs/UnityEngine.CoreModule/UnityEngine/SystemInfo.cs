// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
[NativeHeader("Runtime/Export/RenderingStatsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/GraphicsFormatUtility.bindings.h")]
[NativeHeader("Runtime/Camera/RenderLoops/MotionVectorRenderLoop.h")]
[NativeHeader("Runtime/Input/GetInput.h")]
[NativeHeader("Runtime/Misc/SystemInfo.h")]
[NativeHeader("Runtime/Shaders/GraphicsCapsScriptBindings.h")]
public sealed class SystemInfo // TypeDefIndex: 42480
{

	// Properties
	public static string operatingSystem { get; }
	public static string processorType { get; }
	public static int processorFrequency { get; }
	public static int processorCount { get; }
	public static int systemMemorySize { get; }
	public static string deviceUniqueIdentifier { get; }
	public static string deviceModel { get; }
	public static bool supportsGyroscope { get; }
	public static DeviceType deviceType { get; }
	public static int graphicsMemorySize { get; }
	public static string graphicsDeviceName { get; }
	public static string graphicsDeviceVendor { get; }
	public static int graphicsDeviceID { get; }
	public static int graphicsDeviceVendorID { get; }
	public static GraphicsDeviceType graphicsDeviceType { get; }
	public static string graphicsDeviceVersion { get; }
	public static int graphicsShaderLevel { get; }
	[Obsolete("supportsImageEffects always returns true, no need to call it")]
	public static bool supportsImageEffects { get; }
	public static CopyTextureSupport copyTextureSupport { get; }
	public static bool supportsComputeShaders { get; }
	public static bool supportsInstancing { get; }
	public static int supportedRenderTargetCount { get; }
	public static int maxTextureSize { get; }
	public static bool supportsAsyncGPUReadback { get; }
	public static int opaqueObjCount { get; }
	public static int transparentObjCount { get; }
	public static int particleSimulationCount { get; }

	// Methods

	// RVA: 0x8DA5A3C Offset: 0x8DA5A3C VA: 0x8DA5A3C
	public static string get_operatingSystem() { }

	// RVA: 0x8DA5ABC Offset: 0x8DA5ABC VA: 0x8DA5ABC
	public static string get_processorType() { }

	// RVA: 0x8DA5B3C Offset: 0x8DA5B3C VA: 0x8DA5B3C
	public static int get_processorFrequency() { }

	// RVA: 0x8DA5BBC Offset: 0x8DA5BBC VA: 0x8DA5BBC
	public static int get_processorCount() { }

	// RVA: 0x8DA5C3C Offset: 0x8DA5C3C VA: 0x8DA5C3C
	public static int get_systemMemorySize() { }

	// RVA: 0x8DA5CBC Offset: 0x8DA5CBC VA: 0x8DA5CBC
	public static string get_deviceUniqueIdentifier() { }

	// RVA: 0x8DA5D3C Offset: 0x8DA5D3C VA: 0x8DA5D3C
	public static string get_deviceModel() { }

	// RVA: 0x8DA5DBC Offset: 0x8DA5DBC VA: 0x8DA5DBC
	public static bool get_supportsGyroscope() { }

	// RVA: 0x8DA5E3C Offset: 0x8DA5E3C VA: 0x8DA5E3C
	public static DeviceType get_deviceType() { }

	// RVA: 0x8DA5EBC Offset: 0x8DA5EBC VA: 0x8DA5EBC
	public static int get_graphicsMemorySize() { }

	// RVA: 0x8DA5F3C Offset: 0x8DA5F3C VA: 0x8DA5F3C
	public static string get_graphicsDeviceName() { }

	// RVA: 0x8DA5FBC Offset: 0x8DA5FBC VA: 0x8DA5FBC
	public static string get_graphicsDeviceVendor() { }

	// RVA: 0x8DA603C Offset: 0x8DA603C VA: 0x8DA603C
	public static int get_graphicsDeviceID() { }

	// RVA: 0x8DA60BC Offset: 0x8DA60BC VA: 0x8DA60BC
	public static int get_graphicsDeviceVendorID() { }

	// RVA: 0x8DA613C Offset: 0x8DA613C VA: 0x8DA613C
	public static GraphicsDeviceType get_graphicsDeviceType() { }

	// RVA: 0x8DA61BC Offset: 0x8DA61BC VA: 0x8DA61BC
	public static string get_graphicsDeviceVersion() { }

	// RVA: 0x8DA623C Offset: 0x8DA623C VA: 0x8DA623C
	public static int get_graphicsShaderLevel() { }

	// RVA: 0x8DA62BC Offset: 0x8DA62BC VA: 0x8DA62BC
	public static bool get_supportsImageEffects() { }

	// RVA: 0x8DA62C4 Offset: 0x8DA62C4 VA: 0x8DA62C4
	public static CopyTextureSupport get_copyTextureSupport() { }

	// RVA: 0x8DA6344 Offset: 0x8DA6344 VA: 0x8DA6344
	public static bool get_supportsComputeShaders() { }

	// RVA: 0x8DA63C4 Offset: 0x8DA63C4 VA: 0x8DA63C4
	public static bool get_supportsInstancing() { }

	// RVA: 0x8DA6444 Offset: 0x8DA6444 VA: 0x8DA6444
	public static int get_supportedRenderTargetCount() { }

	// RVA: 0x8DA64C4 Offset: 0x8DA64C4 VA: 0x8DA64C4
	private static bool IsValidEnumValue(Enum value) { }

	// RVA: 0x8DA6554 Offset: 0x8DA6554 VA: 0x8DA6554
	public static bool SupportsRenderTextureFormat(RenderTextureFormat format) { }

	// RVA: 0x8DA66E4 Offset: 0x8DA66E4 VA: 0x8DA66E4
	public static bool SupportsTextureFormat(TextureFormat format) { }

	// RVA: 0x8DA6874 Offset: 0x8DA6874 VA: 0x8DA6874
	public static int get_maxTextureSize() { }

	// RVA: 0x8DA68F4 Offset: 0x8DA68F4 VA: 0x8DA68F4
	public static bool get_supportsAsyncGPUReadback() { }

	[FreeFunction("systeminfo::GetOperatingSystem")]
	// RVA: 0x8DA5A7C Offset: 0x8DA5A7C VA: 0x8DA5A7C
	private static string GetOperatingSystem() { }

	[FreeFunction("systeminfo::GetProcessorType")]
	// RVA: 0x8DA5AFC Offset: 0x8DA5AFC VA: 0x8DA5AFC
	private static string GetProcessorType() { }

	[FreeFunction("systeminfo::GetProcessorFrequencyMHz")]
	// RVA: 0x8DA5B7C Offset: 0x8DA5B7C VA: 0x8DA5B7C
	private static int GetProcessorFrequencyMHz() { }

	[FreeFunction("systeminfo::GetProcessorCount")]
	// RVA: 0x8DA5BFC Offset: 0x8DA5BFC VA: 0x8DA5BFC
	private static int GetProcessorCount() { }

	[FreeFunction("systeminfo::GetPhysicalMemoryMB")]
	// RVA: 0x8DA5C7C Offset: 0x8DA5C7C VA: 0x8DA5C7C
	private static int GetPhysicalMemoryMB() { }

	[FreeFunction("systeminfo::GetDeviceUniqueIdentifier")]
	// RVA: 0x8DA5CFC Offset: 0x8DA5CFC VA: 0x8DA5CFC
	private static string GetDeviceUniqueIdentifier() { }

	[FreeFunction("systeminfo::GetDeviceModel")]
	// RVA: 0x8DA5D7C Offset: 0x8DA5D7C VA: 0x8DA5D7C
	private static string GetDeviceModel() { }

	[FreeFunction]
	// RVA: 0x8DA5DFC Offset: 0x8DA5DFC VA: 0x8DA5DFC
	private static bool IsGyroAvailable() { }

	[FreeFunction("systeminfo::GetDeviceType")]
	// RVA: 0x8DA5E7C Offset: 0x8DA5E7C VA: 0x8DA5E7C
	private static DeviceType GetDeviceType() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsMemorySize")]
	// RVA: 0x8DA5EFC Offset: 0x8DA5EFC VA: 0x8DA5EFC
	private static int GetGraphicsMemorySize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceName")]
	// RVA: 0x8DA5F7C Offset: 0x8DA5F7C VA: 0x8DA5F7C
	private static string GetGraphicsDeviceName() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendor")]
	// RVA: 0x8DA5FFC Offset: 0x8DA5FFC VA: 0x8DA5FFC
	private static string GetGraphicsDeviceVendor() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceID")]
	// RVA: 0x8DA607C Offset: 0x8DA607C VA: 0x8DA607C
	private static int GetGraphicsDeviceID() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendorID")]
	// RVA: 0x8DA60FC Offset: 0x8DA60FC VA: 0x8DA60FC
	private static int GetGraphicsDeviceVendorID() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceType")]
	// RVA: 0x8DA617C Offset: 0x8DA617C VA: 0x8DA617C
	private static GraphicsDeviceType GetGraphicsDeviceType() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVersion")]
	// RVA: 0x8DA61FC Offset: 0x8DA61FC VA: 0x8DA61FC
	private static string GetGraphicsDeviceVersion() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsShaderLevel")]
	// RVA: 0x8DA627C Offset: 0x8DA627C VA: 0x8DA627C
	private static int GetGraphicsShaderLevel() { }

	[FreeFunction("ScriptingGraphicsCaps::GetCopyTextureSupport")]
	// RVA: 0x8DA6304 Offset: 0x8DA6304 VA: 0x8DA6304
	private static CopyTextureSupport GetCopyTextureSupport() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsComputeShaders")]
	// RVA: 0x8DA6384 Offset: 0x8DA6384 VA: 0x8DA6384
	private static bool SupportsComputeShaders() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsInstancing")]
	// RVA: 0x8DA6404 Offset: 0x8DA6404 VA: 0x8DA6404
	private static bool SupportsInstancing() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportedRenderTargetCount")]
	// RVA: 0x8DA6484 Offset: 0x8DA6484 VA: 0x8DA6484
	private static int SupportedRenderTargetCount() { }

	[FreeFunction("ScriptingGraphicsCaps::HasRenderTexture")]
	// RVA: 0x8DA6694 Offset: 0x8DA6694 VA: 0x8DA6694
	private static bool HasRenderTextureNative(RenderTextureFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsTextureFormat")]
	// RVA: 0x8DA6824 Offset: 0x8DA6824 VA: 0x8DA6824
	private static bool SupportsTextureFormatNative(TextureFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxTextureSize")]
	// RVA: 0x8DA68B4 Offset: 0x8DA68B4 VA: 0x8DA68B4
	private static int GetMaxTextureSize() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsAsyncGPUReadback")]
	// RVA: 0x8DA6934 Offset: 0x8DA6934 VA: 0x8DA6934
	private static bool SupportsAsyncGPUReadback() { }

	[FreeFunction("ScriptingGraphicsCaps::IsFormatSupported")]
	// RVA: 0x8DA6974 Offset: 0x8DA6974 VA: 0x8DA6974
	public static bool IsFormatSupported(GraphicsFormat format, FormatUsage usage) { }

	[FreeFunction("ScriptingGraphicsCaps::GetCompatibleFormat")]
	// RVA: 0x8DA69D8 Offset: 0x8DA69D8 VA: 0x8DA69D8
	public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, FormatUsage usage) { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsFormat")]
	// RVA: 0x8DA6A3C Offset: 0x8DA6A3C VA: 0x8DA6A3C
	public static GraphicsFormat GetGraphicsFormat(DefaultFormat format) { }

	[FreeFunction("systeminfo::SetMonoBehaviourSMBCacheEnabled")]
	// RVA: 0x8DA6A8C Offset: 0x8DA6A8C VA: 0x8DA6A8C
	public static void SetMonoBehaviourSMBCacheEnabled(bool enabled) { }

	// RVA: 0x8DA6ADC Offset: 0x8DA6ADC VA: 0x8DA6ADC
	public static int get_opaqueObjCount() { }

	// RVA: 0x8DA6B5C Offset: 0x8DA6B5C VA: 0x8DA6B5C
	public static int get_transparentObjCount() { }

	// RVA: 0x8DA6BDC Offset: 0x8DA6BDC VA: 0x8DA6BDC
	public static int get_particleSimulationCount() { }

	[FreeFunction("GetOpaqueObjCount")]
	// RVA: 0x8DA6B1C Offset: 0x8DA6B1C VA: 0x8DA6B1C
	private static int GetOpaqueObjCount() { }

	[FreeFunction("GetTransparentObjCount")]
	// RVA: 0x8DA6B9C Offset: 0x8DA6B9C VA: 0x8DA6B9C
	private static int GetTransparentObjCount() { }

	[FreeFunction("GetParticleSimulationCount")]
	// RVA: 0x8DA6C1C Offset: 0x8DA6C1C VA: 0x8DA6C1C
	private static int GetParticleSimulationCount() { }
}
