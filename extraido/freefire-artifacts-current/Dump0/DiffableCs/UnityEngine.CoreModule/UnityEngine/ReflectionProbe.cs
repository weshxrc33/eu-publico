// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
public sealed class ReflectionProbe : Behaviour // TypeDefIndex: 42240
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<ReflectionProbe, ReflectionProbe.ReflectionProbeEvent> reflectionProbeChanged; // 0x0
	private static Dictionary<int, Action<Texture>> registeredDefaultReflectionSetActions; // 0x8
	private static List<Action<Texture>> registeredDefaultReflectionTextureActions; // 0x10

	// Properties
	[EditorBrowsable]
	[Obsolete(_arg1 = , SecondsPerTick = , IsGenericTypeParameter = , Ticks = )]
	[NativeName(systemDelegate = , value__ = , , divideByZeroDelegate = , ItemMaterialNode1 = , indexOutOfRangeDelegate = , overflowDelegate = , BuffSpawnPoint = , argumentDelegate = , indexOutOfRangeDelegate = , <IntermediateScriptingStructName>k__BackingField = , argumentDelegate = , systemDelegate = , ItemMaterialNode1_NoAlpha = , <IntermediateScriptingStructName>k__BackingField = , FromRatio = , <IntermediateScriptingStructName>k__BackingField = , outOfMemoryDelegate = , argumentDelegate = , <IntermediateScriptingStructName>k__BackingField = , ArrowWithDefaultReturnIfNull = , DoubleColon = , argumentDelegate = , End = , outOfMemoryDelegate = , value__ = , , ToRatio = , AIGroup = , systemDelegate = , invalidCastDelegate = , BuffSpawnPoint = , Model = , <IntermediateScriptingStructName>k__BackingField = , systemDelegate = , divideByZeroDelegate = , <IntermediateScriptingStructName>k__BackingField = , , <IntermediateScriptingStructName>k__BackingField = , mRefMesh = , , ArrowWithDefaultReturnIfNull = , true, value__ = , swigCPtr = , , swigCPtr = , overflowDelegate = , )]
	public ReflectionProbeType type { get; set; }
	[NativeName("BoxSize")]
	public Vector3 size { get; set; }
	[NativeName("BoxOffset")]
	public Vector3 center { get; set; }
	[NativeName("Near")]
	public float nearClipPlane { get; set; }
	[NativeName("Far")]
	public float farClipPlane { get; set; }
	[NativeName("IntensityMultiplier")]
	public float intensity { get; set; }
	[NativeName("GlobalAABB")]
	public Bounds bounds { get; }
	[NativeName("HDR")]
	public bool hdr { get; set; }
	[NativeName("RenderDynamicObjects")]
	public bool renderDynamicObjects { get; set; }
	public float shadowDistance { get; set; }
	public int resolution { get; set; }
	public int cullingMask { get; set; }
	public ReflectionProbeClearFlags clearFlags { get; set; }
	public Color backgroundColor { get; set; }
	public float blendDistance { get; set; }
	public bool boxProjection { get; set; }
	public ReflectionProbeMode mode { get; set; }
	public int importance { get; set; }
	public ReflectionProbeRefreshMode refreshMode { get; set; }
	public ReflectionProbeTimeSlicingMode timeSlicingMode { get; set; }
	public Texture bakedTexture { get; set; }
	public Texture customBakedTexture { get; set; }
	public RenderTexture realtimeTexture { get; set; }
	public Texture texture { get; }
	public Vector4 textureHDRDecodeValues { get; }
	[StaticAccessor("GetReflectionProbes()")]
	public static int minBakedCubemapResolution { get; }
	[StaticAccessor("GetReflectionProbes()")]
	public static int maxBakedCubemapResolution { get; }
	[StaticAccessor("GetReflectionProbes()")]
	public static Vector4 defaultTextureHDRDecodeValues { get; }
	[StaticAccessor("GetReflectionProbes()")]
	public static Texture defaultTexture { get; }

	// Methods

	// RVA: 0x8D4517C Offset: 0x8D4517C VA: 0x8D4517C
	public ReflectionProbeType get_type() { }

	// RVA: 0x8D451CC Offset: 0x8D451CC VA: 0x8D451CC
	public void set_type(ReflectionProbeType value) { }

	// RVA: 0x8D45230 Offset: 0x8D45230 VA: 0x8D45230
	public Vector3 get_size() { }

	// RVA: 0x8D452F8 Offset: 0x8D452F8 VA: 0x8D452F8
	public void set_size(Vector3 value) { }

	// RVA: 0x8D453D0 Offset: 0x8D453D0 VA: 0x8D453D0
	public Vector3 get_center() { }

	// RVA: 0x8D45498 Offset: 0x8D45498 VA: 0x8D45498
	public void set_center(Vector3 value) { }

	// RVA: 0x8D45570 Offset: 0x8D45570 VA: 0x8D45570
	public float get_nearClipPlane() { }

	// RVA: 0x8D455C0 Offset: 0x8D455C0 VA: 0x8D455C0
	public void set_nearClipPlane(float value) { }

	// RVA: 0x8D45624 Offset: 0x8D45624 VA: 0x8D45624
	public float get_farClipPlane() { }

	// RVA: 0x8D45674 Offset: 0x8D45674 VA: 0x8D45674
	public void set_farClipPlane(float value) { }

	// RVA: 0x8D456D8 Offset: 0x8D456D8 VA: 0x8D456D8
	public float get_intensity() { }

	// RVA: 0x8D45728 Offset: 0x8D45728 VA: 0x8D45728
	public void set_intensity(float value) { }

	// RVA: 0x8D4578C Offset: 0x8D4578C VA: 0x8D4578C
	public Bounds get_bounds() { }

	// RVA: 0x8D45868 Offset: 0x8D45868 VA: 0x8D45868
	public bool get_hdr() { }

	// RVA: 0x8D458B8 Offset: 0x8D458B8 VA: 0x8D458B8
	public void set_hdr(bool value) { }

	// RVA: 0x8D4591C Offset: 0x8D4591C VA: 0x8D4591C
	public bool get_renderDynamicObjects() { }

	// RVA: 0x8D4596C Offset: 0x8D4596C VA: 0x8D4596C
	public void set_renderDynamicObjects(bool value) { }

	// RVA: 0x8D459D0 Offset: 0x8D459D0 VA: 0x8D459D0
	public float get_shadowDistance() { }

	// RVA: 0x8D45A20 Offset: 0x8D45A20 VA: 0x8D45A20
	public void set_shadowDistance(float value) { }

	// RVA: 0x8D45A84 Offset: 0x8D45A84 VA: 0x8D45A84
	public int get_resolution() { }

	// RVA: 0x8D45AD4 Offset: 0x8D45AD4 VA: 0x8D45AD4
	public void set_resolution(int value) { }

	// RVA: 0x8D45B38 Offset: 0x8D45B38 VA: 0x8D45B38
	public int get_cullingMask() { }

	// RVA: 0x8D45B88 Offset: 0x8D45B88 VA: 0x8D45B88
	public void set_cullingMask(int value) { }

	// RVA: 0x8D45BEC Offset: 0x8D45BEC VA: 0x8D45BEC
	public ReflectionProbeClearFlags get_clearFlags() { }

	// RVA: 0x8D45C3C Offset: 0x8D45C3C VA: 0x8D45C3C
	public void set_clearFlags(ReflectionProbeClearFlags value) { }

	// RVA: 0x8D45CA0 Offset: 0x8D45CA0 VA: 0x8D45CA0
	public Color get_backgroundColor() { }

	// RVA: 0x8D45D64 Offset: 0x8D45D64 VA: 0x8D45D64
	public void set_backgroundColor(Color value) { }

	// RVA: 0x8D45E3C Offset: 0x8D45E3C VA: 0x8D45E3C
	public float get_blendDistance() { }

	// RVA: 0x8D45E8C Offset: 0x8D45E8C VA: 0x8D45E8C
	public void set_blendDistance(float value) { }

	// RVA: 0x8D45EF0 Offset: 0x8D45EF0 VA: 0x8D45EF0
	public bool get_boxProjection() { }

	// RVA: 0x8D45F40 Offset: 0x8D45F40 VA: 0x8D45F40
	public void set_boxProjection(bool value) { }

	// RVA: 0x8D45FA4 Offset: 0x8D45FA4 VA: 0x8D45FA4
	public ReflectionProbeMode get_mode() { }

	// RVA: 0x8D45FF4 Offset: 0x8D45FF4 VA: 0x8D45FF4
	public void set_mode(ReflectionProbeMode value) { }

	// RVA: 0x8D46058 Offset: 0x8D46058 VA: 0x8D46058
	public int get_importance() { }

	// RVA: 0x8D460A8 Offset: 0x8D460A8 VA: 0x8D460A8
	public void set_importance(int value) { }

	// RVA: 0x8D4610C Offset: 0x8D4610C VA: 0x8D4610C
	public ReflectionProbeRefreshMode get_refreshMode() { }

	// RVA: 0x8D4615C Offset: 0x8D4615C VA: 0x8D4615C
	public void set_refreshMode(ReflectionProbeRefreshMode value) { }

	// RVA: 0x8D461C0 Offset: 0x8D461C0 VA: 0x8D461C0
	public ReflectionProbeTimeSlicingMode get_timeSlicingMode() { }

	// RVA: 0x8D46210 Offset: 0x8D46210 VA: 0x8D46210
	public void set_timeSlicingMode(ReflectionProbeTimeSlicingMode value) { }

	// RVA: 0x8D46274 Offset: 0x8D46274 VA: 0x8D46274
	public Texture get_bakedTexture() { }

	// RVA: 0x8D462C4 Offset: 0x8D462C4 VA: 0x8D462C4
	public void set_bakedTexture(Texture value) { }

	// RVA: 0x8D46328 Offset: 0x8D46328 VA: 0x8D46328
	public Texture get_customBakedTexture() { }

	// RVA: 0x8D46378 Offset: 0x8D46378 VA: 0x8D46378
	public void set_customBakedTexture(Texture value) { }

	// RVA: 0x8D463DC Offset: 0x8D463DC VA: 0x8D463DC
	public RenderTexture get_realtimeTexture() { }

	// RVA: 0x8D4642C Offset: 0x8D4642C VA: 0x8D4642C
	public void set_realtimeTexture(RenderTexture value) { }

	// RVA: 0x8D46490 Offset: 0x8D46490 VA: 0x8D46490
	public Texture get_texture() { }

	[NativeName("CalculateHDRDecodeValues")]
	// RVA: 0x8D464E0 Offset: 0x8D464E0 VA: 0x8D464E0
	public Vector4 get_textureHDRDecodeValues() { }

	// RVA: 0x8D465A4 Offset: 0x8D465A4 VA: 0x8D465A4
	public void Reset() { }

	// RVA: 0x8D465F4 Offset: 0x8D465F4 VA: 0x8D465F4
	public int RenderProbe() { }

	// RVA: 0x8D4668C Offset: 0x8D4668C VA: 0x8D4668C
	public int RenderProbe(RenderTexture targetTexture) { }

	// RVA: 0x8D46794 Offset: 0x8D46794 VA: 0x8D46794
	public bool IsFinishedRendering(int renderId) { }

	// RVA: 0x8D46728 Offset: 0x8D46728 VA: 0x8D46728
	private int ScheduleRender(ReflectionProbeTimeSlicingMode timeSlicingMode, RenderTexture targetTexture) { }

	[NativeHeader("Runtime/Camera/CubemapGPUUtility.h")]
	[FreeFunction("CubemapGPUBlend")]
	// RVA: 0x8D467F8 Offset: 0x8D467F8 VA: 0x8D467F8
	public static bool BlendCubemap(Texture src, Texture dst, float blend, RenderTexture target) { }

	[StaticAccessor("GetReflectionProbes()")]
	[NativeMethod("UpdateSampleData")]
	// RVA: 0x8D46878 Offset: 0x8D46878 VA: 0x8D46878
	public static void UpdateCachedState() { }

	// RVA: 0x8D468B8 Offset: 0x8D468B8 VA: 0x8D468B8
	public static int get_minBakedCubemapResolution() { }

	// RVA: 0x8D468F8 Offset: 0x8D468F8 VA: 0x8D468F8
	public static int get_maxBakedCubemapResolution() { }

	// RVA: 0x8D46938 Offset: 0x8D46938 VA: 0x8D46938
	public static Vector4 get_defaultTextureHDRDecodeValues() { }

	// RVA: 0x8D46A34 Offset: 0x8D46A34 VA: 0x8D46A34
	public static Texture get_defaultTexture() { }

	[CompilerGenerated]
	// RVA: 0x8D46A74 Offset: 0x8D46A74 VA: 0x8D46A74
	public static void add_reflectionProbeChanged(Action<ReflectionProbe, ReflectionProbe.ReflectionProbeEvent> value) { }

	[CompilerGenerated]
	// RVA: 0x8D46B84 Offset: 0x8D46B84 VA: 0x8D46B84
	public static void remove_reflectionProbeChanged(Action<ReflectionProbe, ReflectionProbe.ReflectionProbeEvent> value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D46C94 Offset: 0x8D46C94 VA: 0x8D46C94
	private static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbe.ReflectionProbeEvent probeEvent) { }

	// RVA: 0x8D46D40 Offset: 0x8D46D40 VA: 0x8D46D40
	public static void add_defaultReflectionSet(Action<Cubemap> value) { }

	// RVA: 0x8D471BC Offset: 0x8D471BC VA: 0x8D471BC
	public static void remove_defaultReflectionSet(Action<Cubemap> value) { }

	// RVA: 0x8D46F4C Offset: 0x8D46F4C VA: 0x8D46F4C
	public static void add_defaultReflectionTexture(Action<Texture> value) { }

	// RVA: 0x8D473B0 Offset: 0x8D473B0 VA: 0x8D473B0
	public static void remove_defaultReflectionTexture(Action<Texture> value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D4745C Offset: 0x8D4745C VA: 0x8D4745C
	private static void CallSetDefaultReflection(Texture defaultReflectionCubemap) { }

	// RVA: 0x8D47634 Offset: 0x8D47634 VA: 0x8D47634
	public void .ctor() { }

	// RVA: 0x8D4763C Offset: 0x8D4763C VA: 0x8D4763C
	private static void .cctor() { }

	// RVA: 0x8D45294 Offset: 0x8D45294 VA: 0x8D45294
	private void get_size_Injected(out Vector3 ret) { }

	// RVA: 0x8D4536C Offset: 0x8D4536C VA: 0x8D4536C
	private void set_size_Injected(ref Vector3 value) { }

	// RVA: 0x8D45434 Offset: 0x8D45434 VA: 0x8D45434
	private void get_center_Injected(out Vector3 ret) { }

	// RVA: 0x8D4550C Offset: 0x8D4550C VA: 0x8D4550C
	private void set_center_Injected(ref Vector3 value) { }

	// RVA: 0x8D45804 Offset: 0x8D45804 VA: 0x8D45804
	private void get_bounds_Injected(out Bounds ret) { }

	// RVA: 0x8D45D00 Offset: 0x8D45D00 VA: 0x8D45D00
	private void get_backgroundColor_Injected(out Color ret) { }

	// RVA: 0x8D45DD8 Offset: 0x8D45DD8 VA: 0x8D45DD8
	private void set_backgroundColor_Injected(ref Color value) { }

	// RVA: 0x8D46540 Offset: 0x8D46540 VA: 0x8D46540
	private void get_textureHDRDecodeValues_Injected(out Vector4 ret) { }

	// RVA: 0x8D469E4 Offset: 0x8D469E4 VA: 0x8D469E4
	private static void get_defaultTextureHDRDecodeValues_Injected(out Vector4 ret) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public enum ReflectionProbeEvent // TypeDefIndex: 42237
{

	// Fields
	public int value__; // 0x0
	public const ReflectionProbe.ReflectionProbeEvent ReflectionProbeAdded = 0;
	public const ReflectionProbe.ReflectionProbeEvent ReflectionProbeRemoved = 1;
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass95_0 // TypeDefIndex: 42238
{

	// Fields
	public Action<Cubemap> value; // 0x10

	// Methods

	// RVA: 0x8D46F44 Offset: 0x8D46F44 VA: 0x8D46F44
	public void .ctor() { }

	// RVA: 0x8D47728 Offset: 0x8D47728 VA: 0x8D47728
	internal bool <add_defaultReflectionSet>b__1(Action<Texture> h) { }

	// RVA: 0x8D47778 Offset: 0x8D47778 VA: 0x8D47778
	internal void <add_defaultReflectionSet>b__0(Texture b) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass98_0 // TypeDefIndex: 42239
{

	// Fields
	public Action<Texture> value; // 0x10

	// Methods

	// RVA: 0x8D47454 Offset: 0x8D47454 VA: 0x8D47454
	public void .ctor() { }

	// RVA: 0x8D47808 Offset: 0x8D47808 VA: 0x8D47808
	internal bool <add_defaultReflectionTexture>b__0(Action<Texture> h) { }
}
