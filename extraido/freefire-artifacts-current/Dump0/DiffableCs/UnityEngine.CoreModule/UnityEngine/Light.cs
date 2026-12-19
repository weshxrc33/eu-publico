// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Camera/Light.h")]
[NativeHeader("Runtime/Export/Graphics/Light.bindings.h")]
[RequireComponent]
public sealed class Light : Behaviour // TypeDefIndex: 42292
{

	// Fields
	private int m_BakedIndex; // 0x18

	// Properties
	[NativeProperty("LightType")]
	public LightType type { get; set; }
	[NativeProperty("LightShape")]
	public LightShape shape { get; set; }
	public float spotAngle { get; set; }
	public float innerSpotAngle { get; set; }
	public Color color { get; set; }
	public float colorTemperature { get; set; }
	public bool useColorTemperature { get; set; }
	public float intensity { get; set; }
	public float bounceIntensity { get; set; }
	public bool useBoundingSphereOverride { get; set; }
	public Vector4 boundingSphereOverride { get; set; }
	public bool useViewFrustumForShadowCasterCull { get; set; }
	public int shadowCustomResolution { get; set; }
	public float shadowBias { get; set; }
	public float shadowNormalBias { get; set; }
	public float shadowNearPlane { get; set; }
	public bool useShadowMatrixOverride { get; set; }
	public Matrix4x4 shadowMatrixOverride { get; set; }
	public float range { get; set; }
	public Flare flare { get; set; }
	public LightBakingOutput bakingOutput { get; set; }
	public int cullingMask { get; set; }
	public int renderingLayerMask { get; set; }
	public LightShadowCasterMode lightShadowCasterMode { get; set; }
	public LightShadows shadows { get; set; }
	public float shadowStrength { get; set; }
	public LightShadowResolution shadowResolution { get; set; }
	[Obsolete("Shadow softness is removed in Unity 5.0+", true)]
	[EditorBrowsable]
	public float shadowSoftness { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , m_ResID = , IsTypeDefinition = , )]
	public float shadowSoftnessFade { get; set; }
	public float[] layerShadowCullDistances { get; set; }
	public float cookieSize { get; set; }
	public Texture cookie { get; set; }
	public LightRenderMode renderMode { get; set; }
	[Obsolete("warning bakedIndex has been removed please use bakingOutput.isBaked instead.", true)]
	[EditorBrowsable]
	public int bakedIndex { get; set; }
	public int commandBufferCount { get; }
	[Obsolete("Use QualitySettings.pixelLightCount instead.")]
	public static int pixelLightCount { get; set; }
	[Obsolete("light.shadowConstantBias was removed, use light.shadowBias", true)]
	public float shadowConstantBias { get; set; }
	[Obsolete("light.shadowObjectSizeBias was removed, use light.shadowBias", true)]
	public float shadowObjectSizeBias { get; set; }
	[Obsolete("light.attenuate was removed; all lights always attenuate now", true)]
	public bool attenuate { get; set; }

	// Methods

	// RVA: 0x8D6714C Offset: 0x8D6714C VA: 0x8D6714C
	public LightType get_type() { }

	// RVA: 0x8D6719C Offset: 0x8D6719C VA: 0x8D6719C
	public void set_type(LightType value) { }

	// RVA: 0x8D67200 Offset: 0x8D67200 VA: 0x8D67200
	public LightShape get_shape() { }

	// RVA: 0x8D67250 Offset: 0x8D67250 VA: 0x8D67250
	public void set_shape(LightShape value) { }

	// RVA: 0x8D672B4 Offset: 0x8D672B4 VA: 0x8D672B4
	public float get_spotAngle() { }

	// RVA: 0x8D67304 Offset: 0x8D67304 VA: 0x8D67304
	public void set_spotAngle(float value) { }

	// RVA: 0x8D67368 Offset: 0x8D67368 VA: 0x8D67368
	public float get_innerSpotAngle() { }

	// RVA: 0x8D673B8 Offset: 0x8D673B8 VA: 0x8D673B8
	public void set_innerSpotAngle(float value) { }

	// RVA: 0x8D6741C Offset: 0x8D6741C VA: 0x8D6741C
	public Color get_color() { }

	// RVA: 0x8D674E0 Offset: 0x8D674E0 VA: 0x8D674E0
	public void set_color(Color value) { }

	// RVA: 0x8D675B8 Offset: 0x8D675B8 VA: 0x8D675B8
	public float get_colorTemperature() { }

	// RVA: 0x8D67608 Offset: 0x8D67608 VA: 0x8D67608
	public void set_colorTemperature(float value) { }

	// RVA: 0x8D6766C Offset: 0x8D6766C VA: 0x8D6766C
	public bool get_useColorTemperature() { }

	// RVA: 0x8D676BC Offset: 0x8D676BC VA: 0x8D676BC
	public void set_useColorTemperature(bool value) { }

	// RVA: 0x8D67720 Offset: 0x8D67720 VA: 0x8D67720
	public float get_intensity() { }

	// RVA: 0x8D67770 Offset: 0x8D67770 VA: 0x8D67770
	public void set_intensity(float value) { }

	// RVA: 0x8D677D4 Offset: 0x8D677D4 VA: 0x8D677D4
	public float get_bounceIntensity() { }

	// RVA: 0x8D67824 Offset: 0x8D67824 VA: 0x8D67824
	public void set_bounceIntensity(float value) { }

	// RVA: 0x8D67888 Offset: 0x8D67888 VA: 0x8D67888
	public bool get_useBoundingSphereOverride() { }

	// RVA: 0x8D678D8 Offset: 0x8D678D8 VA: 0x8D678D8
	public void set_useBoundingSphereOverride(bool value) { }

	// RVA: 0x8D6793C Offset: 0x8D6793C VA: 0x8D6793C
	public Vector4 get_boundingSphereOverride() { }

	// RVA: 0x8D67A00 Offset: 0x8D67A00 VA: 0x8D67A00
	public void set_boundingSphereOverride(Vector4 value) { }

	// RVA: 0x8D67AD8 Offset: 0x8D67AD8 VA: 0x8D67AD8
	public bool get_useViewFrustumForShadowCasterCull() { }

	// RVA: 0x8D67B28 Offset: 0x8D67B28 VA: 0x8D67B28
	public void set_useViewFrustumForShadowCasterCull(bool value) { }

	// RVA: 0x8D67B8C Offset: 0x8D67B8C VA: 0x8D67B8C
	public int get_shadowCustomResolution() { }

	// RVA: 0x8D67BDC Offset: 0x8D67BDC VA: 0x8D67BDC
	public void set_shadowCustomResolution(int value) { }

	// RVA: 0x8D67C40 Offset: 0x8D67C40 VA: 0x8D67C40
	public float get_shadowBias() { }

	// RVA: 0x8D67C90 Offset: 0x8D67C90 VA: 0x8D67C90
	public void set_shadowBias(float value) { }

	// RVA: 0x8D67CF4 Offset: 0x8D67CF4 VA: 0x8D67CF4
	public float get_shadowNormalBias() { }

	// RVA: 0x8D67D44 Offset: 0x8D67D44 VA: 0x8D67D44
	public void set_shadowNormalBias(float value) { }

	// RVA: 0x8D67DA8 Offset: 0x8D67DA8 VA: 0x8D67DA8
	public float get_shadowNearPlane() { }

	// RVA: 0x8D67DF8 Offset: 0x8D67DF8 VA: 0x8D67DF8
	public void set_shadowNearPlane(float value) { }

	// RVA: 0x8D67E5C Offset: 0x8D67E5C VA: 0x8D67E5C
	public bool get_useShadowMatrixOverride() { }

	// RVA: 0x8D67EAC Offset: 0x8D67EAC VA: 0x8D67EAC
	public void set_useShadowMatrixOverride(bool value) { }

	// RVA: 0x8D67F10 Offset: 0x8D67F10 VA: 0x8D67F10
	public Matrix4x4 get_shadowMatrixOverride() { }

	// RVA: 0x8D67FF0 Offset: 0x8D67FF0 VA: 0x8D67FF0
	public void set_shadowMatrixOverride(Matrix4x4 value) { }

	// RVA: 0x8D680B8 Offset: 0x8D680B8 VA: 0x8D680B8
	public float get_range() { }

	// RVA: 0x8D68108 Offset: 0x8D68108 VA: 0x8D68108
	public void set_range(float value) { }

	// RVA: 0x8D6816C Offset: 0x8D6816C VA: 0x8D6816C
	public Flare get_flare() { }

	// RVA: 0x8D681BC Offset: 0x8D681BC VA: 0x8D681BC
	public void set_flare(Flare value) { }

	// RVA: 0x8D68220 Offset: 0x8D68220 VA: 0x8D68220
	public LightBakingOutput get_bakingOutput() { }

	// RVA: 0x8D682FC Offset: 0x8D682FC VA: 0x8D682FC
	public void set_bakingOutput(LightBakingOutput value) { }

	// RVA: 0x8D683C4 Offset: 0x8D683C4 VA: 0x8D683C4
	public int get_cullingMask() { }

	// RVA: 0x8D68414 Offset: 0x8D68414 VA: 0x8D68414
	public void set_cullingMask(int value) { }

	// RVA: 0x8D68478 Offset: 0x8D68478 VA: 0x8D68478
	public int get_renderingLayerMask() { }

	// RVA: 0x8D684C8 Offset: 0x8D684C8 VA: 0x8D684C8
	public void set_renderingLayerMask(int value) { }

	// RVA: 0x8D6852C Offset: 0x8D6852C VA: 0x8D6852C
	public LightShadowCasterMode get_lightShadowCasterMode() { }

	// RVA: 0x8D6857C Offset: 0x8D6857C VA: 0x8D6857C
	public void set_lightShadowCasterMode(LightShadowCasterMode value) { }

	// RVA: 0x8D685E0 Offset: 0x8D685E0 VA: 0x8D685E0
	public void Reset() { }

	[NativeMethod("GetShadowType")]
	// RVA: 0x8D68630 Offset: 0x8D68630 VA: 0x8D68630
	public LightShadows get_shadows() { }

	[FreeFunction("Light_Bindings::SetShadowType", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D68680 Offset: 0x8D68680 VA: 0x8D68680
	public void set_shadows(LightShadows value) { }

	// RVA: 0x8D686E4 Offset: 0x8D686E4 VA: 0x8D686E4
	public float get_shadowStrength() { }

	[FreeFunction("Light_Bindings::SetShadowStrength", HasExplicitThis = true)]
	// RVA: 0x8D68734 Offset: 0x8D68734 VA: 0x8D68734
	public void set_shadowStrength(float value) { }

	// RVA: 0x8D68798 Offset: 0x8D68798 VA: 0x8D68798
	public LightShadowResolution get_shadowResolution() { }

	[FreeFunction("Light_Bindings::SetShadowResolution", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D687E8 Offset: 0x8D687E8 VA: 0x8D687E8
	public void set_shadowResolution(LightShadowResolution value) { }

	// RVA: 0x8D6884C Offset: 0x8D6884C VA: 0x8D6884C
	public float get_shadowSoftness() { }

	// RVA: 0x8D68854 Offset: 0x8D68854 VA: 0x8D68854
	public void set_shadowSoftness(float value) { }

	// RVA: 0x8D68858 Offset: 0x8D68858 VA: 0x8D68858
	public float get_shadowSoftnessFade() { }

	// RVA: 0x8D68860 Offset: 0x8D68860 VA: 0x8D68860
	public void set_shadowSoftnessFade(float value) { }

	[FreeFunction("Light_Bindings::GetLayerShadowCullDistances", HasExplicitThis = true, ThrowsException = false)]
	// RVA: 0x8D68864 Offset: 0x8D68864 VA: 0x8D68864
	public float[] get_layerShadowCullDistances() { }

	[FreeFunction("Light_Bindings::SetLayerShadowCullDistances", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D688B4 Offset: 0x8D688B4 VA: 0x8D688B4
	public void set_layerShadowCullDistances(float[] value) { }

	// RVA: 0x8D68918 Offset: 0x8D68918 VA: 0x8D68918
	public float get_cookieSize() { }

	// RVA: 0x8D68968 Offset: 0x8D68968 VA: 0x8D68968
	public void set_cookieSize(float value) { }

	// RVA: 0x8D689CC Offset: 0x8D689CC VA: 0x8D689CC
	public Texture get_cookie() { }

	// RVA: 0x8D68A1C Offset: 0x8D68A1C VA: 0x8D68A1C
	public void set_cookie(Texture value) { }

	// RVA: 0x8D68A80 Offset: 0x8D68A80 VA: 0x8D68A80
	public LightRenderMode get_renderMode() { }

	[FreeFunction("Light_Bindings::SetRenderMode", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D68AD0 Offset: 0x8D68AD0 VA: 0x8D68AD0
	public void set_renderMode(LightRenderMode value) { }

	// RVA: 0x8D68B34 Offset: 0x8D68B34 VA: 0x8D68B34
	public int get_bakedIndex() { }

	// RVA: 0x8D68B3C Offset: 0x8D68B3C VA: 0x8D68B3C
	public void set_bakedIndex(int value) { }

	// RVA: 0x8D68B44 Offset: 0x8D68B44 VA: 0x8D68B44
	public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer) { }

	[FreeFunction("Light_Bindings::AddCommandBuffer", HasExplicitThis = true)]
	// RVA: 0x8D68BB8 Offset: 0x8D68BB8 VA: 0x8D68BB8
	public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask) { }

	// RVA: 0x8D68C38 Offset: 0x8D68C38 VA: 0x8D68C38
	public void AddCommandBufferAsync(LightEvent evt, CommandBuffer buffer, ComputeQueueType queueType) { }

	[FreeFunction("Light_Bindings::AddCommandBufferAsync", HasExplicitThis = true)]
	// RVA: 0x8D68CA8 Offset: 0x8D68CA8 VA: 0x8D68CA8
	public void AddCommandBufferAsync(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask, ComputeQueueType queueType) { }

	// RVA: 0x8D68D30 Offset: 0x8D68D30 VA: 0x8D68D30
	public void RemoveCommandBuffer(LightEvent evt, CommandBuffer buffer) { }

	// RVA: 0x8D68D9C Offset: 0x8D68D9C VA: 0x8D68D9C
	public void RemoveCommandBuffers(LightEvent evt) { }

	// RVA: 0x8D68E00 Offset: 0x8D68E00 VA: 0x8D68E00
	public void RemoveAllCommandBuffers() { }

	[FreeFunction("Light_Bindings::GetCommandBuffers", HasExplicitThis = true)]
	// RVA: 0x8D68E50 Offset: 0x8D68E50 VA: 0x8D68E50
	public CommandBuffer[] GetCommandBuffers(LightEvent evt) { }

	// RVA: 0x8D68EB4 Offset: 0x8D68EB4 VA: 0x8D68EB4
	public int get_commandBufferCount() { }

	// RVA: 0x8D68F04 Offset: 0x8D68F04 VA: 0x8D68F04
	public static int get_pixelLightCount() { }

	// RVA: 0x8D68F44 Offset: 0x8D68F44 VA: 0x8D68F44
	public static void set_pixelLightCount(int value) { }

	[FreeFunction("Light_Bindings::GetLights")]
	[Obsolete("Light.GetLights has been deprecated, use FindObjectsOfType in combination with light.cullingmask/light.type", false)]
	// RVA: 0x8D68F94 Offset: 0x8D68F94 VA: 0x8D68F94
	public static Light[] GetLights(LightType type, int layer) { }

	// RVA: 0x8D68FF8 Offset: 0x8D68FF8 VA: 0x8D68FF8
	public float get_shadowConstantBias() { }

	// RVA: 0x8D69000 Offset: 0x8D69000 VA: 0x8D69000
	public void set_shadowConstantBias(float value) { }

	// RVA: 0x8D69004 Offset: 0x8D69004 VA: 0x8D69004
	public float get_shadowObjectSizeBias() { }

	// RVA: 0x8D6900C Offset: 0x8D6900C VA: 0x8D6900C
	public void set_shadowObjectSizeBias(float value) { }

	// RVA: 0x8D69010 Offset: 0x8D69010 VA: 0x8D69010
	public bool get_attenuate() { }

	// RVA: 0x8D69018 Offset: 0x8D69018 VA: 0x8D69018
	public void set_attenuate(bool value) { }

	// RVA: 0x8D6901C Offset: 0x8D6901C VA: 0x8D6901C
	public void .ctor() { }

	// RVA: 0x8D6747C Offset: 0x8D6747C VA: 0x8D6747C
	private void get_color_Injected(out Color ret) { }

	// RVA: 0x8D67554 Offset: 0x8D67554 VA: 0x8D67554
	private void set_color_Injected(ref Color value) { }

	// RVA: 0x8D6799C Offset: 0x8D6799C VA: 0x8D6799C
	private void get_boundingSphereOverride_Injected(out Vector4 ret) { }

	// RVA: 0x8D67A74 Offset: 0x8D67A74 VA: 0x8D67A74
	private void set_boundingSphereOverride_Injected(ref Vector4 value) { }

	// RVA: 0x8D67F8C Offset: 0x8D67F8C VA: 0x8D67F8C
	private void get_shadowMatrixOverride_Injected(out Matrix4x4 ret) { }

	// RVA: 0x8D68054 Offset: 0x8D68054 VA: 0x8D68054
	private void set_shadowMatrixOverride_Injected(ref Matrix4x4 value) { }

	// RVA: 0x8D68298 Offset: 0x8D68298 VA: 0x8D68298
	private void get_bakingOutput_Injected(out LightBakingOutput ret) { }

	// RVA: 0x8D68360 Offset: 0x8D68360 VA: 0x8D68360
	private void set_bakingOutput_Injected(ref LightBakingOutput value) { }
}
