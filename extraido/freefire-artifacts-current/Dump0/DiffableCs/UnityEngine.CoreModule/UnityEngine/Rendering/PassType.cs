// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
public enum PassType // TypeDefIndex: 42730
{

	// Fields
	public int value__; // 0x0
	public const PassType Normal = 0;
	public const PassType Vertex = 1;
	public const PassType VertexLM = 2;
	[Obsolete("VertexLMRGBM PassType is obsolete. Please use VertexLM PassType together with DecodeLightmap shader function.")]
	public const PassType VertexLMRGBM = 3;
	public const PassType ForwardBase = 4;
	public const PassType ForwardAdd = 5;
	[Obsolete("Deferred Lighting was removed, so LightPrePassBase pass type is never used anymore.")]
	public const PassType LightPrePassBase = 6;
	[Obsolete("Deferred Lighting was removed, so LightPrePassFinal pass type is never used anymore.")]
	public const PassType LightPrePassFinal = 7;
	public const PassType ShadowCaster = 8;
	public const PassType Deferred = 10;
	public const PassType Meta = 11;
	public const PassType MotionVectors = 12;
	public const PassType ScriptableRenderPipeline = 13;
	public const PassType ScriptableRenderPipelineDefaultUnlit = 14;
	public const PassType GrabPass = 15;
}
