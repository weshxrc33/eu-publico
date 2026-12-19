// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
public static class RenderPipelineManager // TypeDefIndex: 42777
{

	// Fields
	internal static RenderPipelineAsset s_CurrentPipelineAsset; // 0x0
	private static List<Camera> s_Cameras; // 0x8
	private static string s_CurrentPipelineType; // 0x10
	private static RenderPipeline s_CurrentPipeline; // 0x18
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action activeRenderPipelineTypeChanged; // 0x20
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<RenderPipelineAsset, RenderPipelineAsset> activeRenderPipelineAssetChanged; // 0x28
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action activeRenderPipelineCreated; // 0x30
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action activeRenderPipelineDisposed; // 0x38

	// Properties
	public static RenderPipeline currentPipeline { get; set; }

	// Methods

	// RVA: 0x8DBFC2C Offset: 0x8DBFC2C VA: 0x8DBFC2C
	public static RenderPipeline get_currentPipeline() { }

	// RVA: 0x8DBFCA8 Offset: 0x8DBFCA8 VA: 0x8DBFCA8
	private static void set_currentPipeline(RenderPipeline value) { }

	[RequiredByNativeCode]
	// RVA: 0x8DBFD94 Offset: 0x8DBFD94 VA: 0x8DBFD94
	internal static void OnActiveRenderPipelineTypeChanged() { }

	[RequiredByNativeCode]
	// RVA: 0x8DBFE24 Offset: 0x8DBFE24 VA: 0x8DBFE24
	internal static void OnActiveRenderPipelineAssetChanged(ScriptableObject from, ScriptableObject to) { }

	[RequiredByNativeCode]
	// RVA: 0x8DBFF4C Offset: 0x8DBFF4C VA: 0x8DBFF4C
	internal static void HandleRenderPipelineChange(RenderPipelineAsset pipelineAsset) { }

	[RequiredByNativeCode]
	// RVA: 0x8DBF678 Offset: 0x8DBF678 VA: 0x8DBF678
	internal static void CleanupRenderPipeline() { }

	[RequiredByNativeCode]
	// RVA: 0x8DC0110 Offset: 0x8DC0110 VA: 0x8DC0110
	private static string GetCurrentPipelineAssetType() { }

	[RequiredByNativeCode]
	// RVA: 0x8DC018C Offset: 0x8DC018C VA: 0x8DC018C
	private static void DoRenderLoop_Internal(RenderPipelineAsset pipe, IntPtr loopPtr, Object renderRequest) { }

	// RVA: 0x8DBFA58 Offset: 0x8DBFA58 VA: 0x8DBFA58
	internal static void PrepareRenderPipeline(RenderPipelineAsset pipelineAsset) { }

	// RVA: 0x8DC0654 Offset: 0x8DC0654 VA: 0x8DC0654
	private static bool IsPipelineRequireCreation() { }

	// RVA: 0x8DC0844 Offset: 0x8DC0844 VA: 0x8DC0844
	private static void .cctor() { }
}
