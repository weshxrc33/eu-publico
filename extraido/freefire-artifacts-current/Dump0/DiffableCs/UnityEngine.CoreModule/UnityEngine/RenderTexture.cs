// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Camera/Camera.h")]
[NativeHeader("Runtime/Graphics/RenderBufferManager.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[UsedByNativeCode]
[NativeHeader("Runtime/Graphics/RenderTexture.h")]
public class RenderTexture : Texture // TypeDefIndex: 42349
{

	// Properties
	public override int width { get; set; }
	public override int height { get; set; }
	public override TextureDimension dimension { get; set; }
	public GraphicsFormat graphicsFormat { get; set; }
	[NativeProperty("MipMap")]
	public bool useMipMap { get; set; }
	[NativeProperty("SRGBReadWrite")]
	public bool sRGB { get; }
	[NativeProperty("VRUsage")]
	public VRTextureUsage vrUsage { get; set; }
	[NativeProperty("Memoryless")]
	public RenderTextureMemoryless memorylessMode { get; set; }
	public RenderTextureFormat format { get; set; }
	public GraphicsFormat stencilFormat { get; set; }
	public GraphicsFormat depthStencilFormat { get; set; }
	public bool autoGenerateMips { get; set; }
	public int volumeDepth { get; set; }
	public int antiAliasing { get; set; }
	public bool bindTextureMS { get; set; }
	public bool enableRandomWrite { get; set; }
	public bool useDynamicScale { get; set; }
	public bool isPowerOfTwo { get; set; }
	public static RenderTexture active { get; set; }
	public RenderBuffer colorBuffer { get; }
	public RenderBuffer depthBuffer { get; }
	public int depth { get; set; }
	public RenderTextureDescriptor descriptor { get; set; }
	[Obsolete("Use RenderTexture.dimension instead.", false)]
	public bool isCubemap { get; set; }
	[Obsolete("Use RenderTexture.dimension instead.", false)]
	public bool isVolume { get; set; }
	[EditorBrowsable]
	[Obsolete(_arg1 = , s_ordinalIgnoreCase = , IsGenericParameter = , )]
	public static bool enabled { get; set; }

	// Methods

	// RVA: 0x8D7FB28 Offset: 0x8D7FB28 VA: 0x8D7FB28 Slot: 4
	public override int get_width() { }

	// RVA: 0x8D7FB78 Offset: 0x8D7FB78 VA: 0x8D7FB78 Slot: 5
	public override void set_width(int value) { }

	// RVA: 0x8D7FBDC Offset: 0x8D7FBDC VA: 0x8D7FBDC Slot: 6
	public override int get_height() { }

	// RVA: 0x8D7FC2C Offset: 0x8D7FC2C VA: 0x8D7FC2C Slot: 7
	public override void set_height(int value) { }

	// RVA: 0x8D7FC90 Offset: 0x8D7FC90 VA: 0x8D7FC90 Slot: 8
	public override TextureDimension get_dimension() { }

	// RVA: 0x8D7FCE0 Offset: 0x8D7FCE0 VA: 0x8D7FCE0 Slot: 9
	public override void set_dimension(TextureDimension value) { }

	[NativeName("GetColorFormat")]
	// RVA: 0x8D7FD44 Offset: 0x8D7FD44 VA: 0x8D7FD44
	private GraphicsFormat GetColorFormat(bool suppressWarnings) { }

	[NativeName("SetColorFormat")]
	// RVA: 0x8D7FDA8 Offset: 0x8D7FDA8 VA: 0x8D7FDA8
	private void SetColorFormat(GraphicsFormat format) { }

	// RVA: 0x8D7FE0C Offset: 0x8D7FE0C VA: 0x8D7FE0C
	public GraphicsFormat get_graphicsFormat() { }

	// RVA: 0x8D7FE64 Offset: 0x8D7FE64 VA: 0x8D7FE64
	public void set_graphicsFormat(GraphicsFormat value) { }

	// RVA: 0x8D7FEC8 Offset: 0x8D7FEC8 VA: 0x8D7FEC8
	public bool get_useMipMap() { }

	// RVA: 0x8D7FF18 Offset: 0x8D7FF18 VA: 0x8D7FF18
	public void set_useMipMap(bool value) { }

	// RVA: 0x8D7FF7C Offset: 0x8D7FF7C VA: 0x8D7FF7C
	public bool get_sRGB() { }

	// RVA: 0x8D7FFCC Offset: 0x8D7FFCC VA: 0x8D7FFCC
	public VRTextureUsage get_vrUsage() { }

	// RVA: 0x8D8001C Offset: 0x8D8001C VA: 0x8D8001C
	public void set_vrUsage(VRTextureUsage value) { }

	// RVA: 0x8D80080 Offset: 0x8D80080 VA: 0x8D80080
	public RenderTextureMemoryless get_memorylessMode() { }

	// RVA: 0x8D800D0 Offset: 0x8D800D0 VA: 0x8D800D0
	public void set_memorylessMode(RenderTextureMemoryless value) { }

	// RVA: 0x8D80134 Offset: 0x8D80134 VA: 0x8D80134
	public RenderTextureFormat get_format() { }

	// RVA: 0x8D80334 Offset: 0x8D80334 VA: 0x8D80334
	public void set_format(RenderTextureFormat value) { }

	// RVA: 0x8D80444 Offset: 0x8D80444 VA: 0x8D80444
	public GraphicsFormat get_stencilFormat() { }

	// RVA: 0x8D80494 Offset: 0x8D80494 VA: 0x8D80494
	public void set_stencilFormat(GraphicsFormat value) { }

	// RVA: 0x8D804F8 Offset: 0x8D804F8 VA: 0x8D804F8
	public GraphicsFormat get_depthStencilFormat() { }

	// RVA: 0x8D80548 Offset: 0x8D80548 VA: 0x8D80548
	public void set_depthStencilFormat(GraphicsFormat value) { }

	// RVA: 0x8D805AC Offset: 0x8D805AC VA: 0x8D805AC
	public bool get_autoGenerateMips() { }

	// RVA: 0x8D805FC Offset: 0x8D805FC VA: 0x8D805FC
	public void set_autoGenerateMips(bool value) { }

	// RVA: 0x8D80660 Offset: 0x8D80660 VA: 0x8D80660
	public int get_volumeDepth() { }

	// RVA: 0x8D806B0 Offset: 0x8D806B0 VA: 0x8D806B0
	public void set_volumeDepth(int value) { }

	// RVA: 0x8D80714 Offset: 0x8D80714 VA: 0x8D80714
	public int get_antiAliasing() { }

	// RVA: 0x8D80764 Offset: 0x8D80764 VA: 0x8D80764
	public void set_antiAliasing(int value) { }

	// RVA: 0x8D807C8 Offset: 0x8D807C8 VA: 0x8D807C8
	public bool get_bindTextureMS() { }

	// RVA: 0x8D80818 Offset: 0x8D80818 VA: 0x8D80818
	public void set_bindTextureMS(bool value) { }

	// RVA: 0x8D8087C Offset: 0x8D8087C VA: 0x8D8087C
	public bool get_enableRandomWrite() { }

	// RVA: 0x8D808CC Offset: 0x8D808CC VA: 0x8D808CC
	public void set_enableRandomWrite(bool value) { }

	// RVA: 0x8D80930 Offset: 0x8D80930 VA: 0x8D80930
	public bool get_useDynamicScale() { }

	// RVA: 0x8D80980 Offset: 0x8D80980 VA: 0x8D80980
	public void set_useDynamicScale(bool value) { }

	// RVA: 0x8D809E4 Offset: 0x8D809E4 VA: 0x8D809E4
	private bool GetIsPowerOfTwo() { }

	// RVA: 0x8D80A34 Offset: 0x8D80A34 VA: 0x8D80A34
	public bool get_isPowerOfTwo() { }

	// RVA: 0x8D80A84 Offset: 0x8D80A84 VA: 0x8D80A84
	public void set_isPowerOfTwo(bool value) { }

	[FreeFunction("RenderTexture::GetActive")]
	// RVA: 0x8D80A88 Offset: 0x8D80A88 VA: 0x8D80A88
	private static RenderTexture GetActive() { }

	[FreeFunction("RenderTextureScripting::SetActive")]
	// RVA: 0x8D80AC8 Offset: 0x8D80AC8 VA: 0x8D80AC8
	private static void SetActive(RenderTexture rt) { }

	// RVA: 0x8D80B18 Offset: 0x8D80B18 VA: 0x8D80B18
	public static RenderTexture get_active() { }

	// RVA: 0x8D80B58 Offset: 0x8D80B58 VA: 0x8D80B58
	public static void set_active(RenderTexture value) { }

	[FreeFunction(Name = "RenderTextureScripting::GetColorBuffer", HasExplicitThis = true)]
	// RVA: 0x8D80BA8 Offset: 0x8D80BA8 VA: 0x8D80BA8
	private RenderBuffer GetColorBuffer() { }

	[FreeFunction(Name = "RenderTextureScripting::GetDepthBuffer", HasExplicitThis = true)]
	// RVA: 0x8D80C68 Offset: 0x8D80C68 VA: 0x8D80C68
	private RenderBuffer GetDepthBuffer() { }

	// RVA: 0x8D80D28 Offset: 0x8D80D28 VA: 0x8D80D28
	private void SetMipMapCount(int count) { }

	// RVA: 0x8D80D8C Offset: 0x8D80D8C VA: 0x8D80D8C
	private void SetShadowSamplingMode(ShadowSamplingMode samplingMode) { }

	// RVA: 0x8D80DF0 Offset: 0x8D80DF0 VA: 0x8D80DF0
	public RenderBuffer get_colorBuffer() { }

	// RVA: 0x8D80E4C Offset: 0x8D80E4C VA: 0x8D80E4C
	public RenderBuffer get_depthBuffer() { }

	// RVA: 0x8D80EA8 Offset: 0x8D80EA8 VA: 0x8D80EA8
	public IntPtr GetNativeDepthBufferPtr() { }

	// RVA: 0x8D80EF8 Offset: 0x8D80EF8 VA: 0x8D80EF8
	public void DiscardContents(bool discardColor, bool discardDepth) { }

	[Obsolete("This function has no effect.", false)]
	// RVA: 0x8D80F64 Offset: 0x8D80F64 VA: 0x8D80F64
	public void MarkRestoreExpected() { }

	// RVA: 0x8D80FB4 Offset: 0x8D80FB4 VA: 0x8D80FB4
	public void DiscardContents() { }

	[NativeName("ResolveAntiAliasedSurface")]
	// RVA: 0x8D81014 Offset: 0x8D81014 VA: 0x8D81014
	private void ResolveAA() { }

	[NativeName("ResolveAntiAliasedSurface")]
	// RVA: 0x8D81064 Offset: 0x8D81064 VA: 0x8D81064
	private void ResolveAATo(RenderTexture rt) { }

	// RVA: 0x8D810C8 Offset: 0x8D810C8 VA: 0x8D810C8
	public void ResolveAntiAliasedSurface() { }

	// RVA: 0x8D81118 Offset: 0x8D81118 VA: 0x8D81118
	public void ResolveAntiAliasedSurface(RenderTexture target) { }

	[FreeFunction(Name = "RenderTextureScripting::SetGlobalShaderProperty", HasExplicitThis = true)]
	// RVA: 0x8D8117C Offset: 0x8D8117C VA: 0x8D8117C
	public void SetGlobalShaderProperty(string propertyName) { }

	// RVA: 0x8D811E0 Offset: 0x8D811E0 VA: 0x8D811E0
	public bool Create() { }

	// RVA: 0x8D81230 Offset: 0x8D81230 VA: 0x8D81230
	public void Release() { }

	// RVA: 0x8D81280 Offset: 0x8D81280 VA: 0x8D81280
	public bool IsCreated() { }

	// RVA: 0x8D812D0 Offset: 0x8D812D0 VA: 0x8D812D0
	public void GenerateMips() { }

	[NativeThrows]
	// RVA: 0x8D81320 Offset: 0x8D81320 VA: 0x8D81320
	public void ConvertToEquirect(RenderTexture equirect, Camera.MonoOrStereoscopicEye eye = 2) { }

	// RVA: 0x8D8138C Offset: 0x8D8138C VA: 0x8D8138C
	internal void SetSRGBReadWrite(bool srgb) { }

	[FreeFunction("RenderTextureScripting::Create")]
	// RVA: 0x8D813F0 Offset: 0x8D813F0 VA: 0x8D813F0
	private static void Internal_Create(RenderTexture rt) { }

	[FreeFunction("RenderTextureSupportsStencil")]
	// RVA: 0x8D81440 Offset: 0x8D81440 VA: 0x8D81440
	public static bool SupportsStencil(RenderTexture rt) { }

	[NativeName("SetRenderTextureDescFromScript")]
	// RVA: 0x8D81490 Offset: 0x8D81490 VA: 0x8D81490
	private void SetRenderTextureDescriptor(RenderTextureDescriptor desc) { }

	[NativeName("GetRenderTextureDesc")]
	// RVA: 0x8D802AC Offset: 0x8D802AC VA: 0x8D802AC
	private RenderTextureDescriptor GetDescriptor() { }

	[FreeFunction("GetRenderBufferManager().GetTextures().GetTempBuffer")]
	// RVA: 0x8D815BC Offset: 0x8D815BC VA: 0x8D815BC
	private static RenderTexture GetTemporary_Internal(RenderTextureDescriptor desc) { }

	[FreeFunction("GetRenderBufferManager().GetTextures().ReleaseTempBuffer")]
	// RVA: 0x8D8165C Offset: 0x8D8165C VA: 0x8D8165C
	public static void ReleaseTemporary(RenderTexture temp) { }

	[FreeFunction("RenderTextureScripting::GetDepth", HasExplicitThis = true)]
	// RVA: 0x8D816AC Offset: 0x8D816AC VA: 0x8D816AC
	public int get_depth() { }

	[FreeFunction("RenderTextureScripting::SetDepth", HasExplicitThis = true)]
	// RVA: 0x8D816FC Offset: 0x8D816FC VA: 0x8D816FC
	public void set_depth(int value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D81760 Offset: 0x8D81760 VA: 0x8D81760
	protected internal void .ctor() { }

	// RVA: 0x8D81840 Offset: 0x8D81840 VA: 0x8D81840
	public void .ctor(RenderTextureDescriptor desc) { }

	// RVA: 0x8D81DB4 Offset: 0x8D81DB4 VA: 0x8D81DB4
	public void .ctor(RenderTexture textureToCopy) { }

	[ExcludeFromDocs]
	// RVA: 0x8D820CC Offset: 0x8D820CC VA: 0x8D820CC
	public void .ctor(int width, int height, int depth, DefaultFormat format) { }

	[ExcludeFromDocs]
	// RVA: 0x8D825D4 Offset: 0x8D825D4 VA: 0x8D825D4
	public void .ctor(int width, int height, int depth, GraphicsFormat format) { }

	[ExcludeFromDocs]
	// RVA: 0x8D82670 Offset: 0x8D82670 VA: 0x8D82670
	public void .ctor(int width, int height, int depth, GraphicsFormat format, int mipCount) { }

	[ExcludeFromDocs]
	// RVA: 0x8D822D0 Offset: 0x8D822D0 VA: 0x8D822D0
	public void .ctor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int mipCount) { }

	[ExcludeFromDocs]
	// RVA: 0x8D82A78 Offset: 0x8D82A78 VA: 0x8D82A78
	public void .ctor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat) { }

	// RVA: 0x8D82B14 Offset: 0x8D82B14 VA: 0x8D82B14
	public void .ctor(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[ExcludeFromDocs]
	// RVA: 0x8D82EF0 Offset: 0x8D82EF0 VA: 0x8D82EF0
	public void .ctor(int width, int height, int depth, RenderTextureFormat format) { }

	[ExcludeFromDocs]
	// RVA: 0x8D8309C Offset: 0x8D8309C VA: 0x8D8309C
	public void .ctor(int width, int height, int depth) { }

	[ExcludeFromDocs]
	// RVA: 0x8D82F8C Offset: 0x8D82F8C VA: 0x8D82F8C
	public void .ctor(int width, int height, int depth, RenderTextureFormat format, int mipCount) { }

	// RVA: 0x8D82C34 Offset: 0x8D82C34 VA: 0x8D82C34
	private void Initialize(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite, int mipCount) { }

	// RVA: 0x8D829CC Offset: 0x8D829CC VA: 0x8D829CC
	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, GraphicsFormat colorFormat) { }

	// RVA: 0x8D83280 Offset: 0x8D83280 VA: 0x8D83280
	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, RenderTextureFormat format) { }

	// RVA: 0x8D833D4 Offset: 0x8D833D4 VA: 0x8D833D4
	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, DefaultFormat format) { }

	// RVA: 0x8D8332C Offset: 0x8D8332C VA: 0x8D8332C
	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, bool requestedShadowMap) { }

	// RVA: 0x8D82038 Offset: 0x8D82038 VA: 0x8D82038
	public RenderTextureDescriptor get_descriptor() { }

	// RVA: 0x8D83480 Offset: 0x8D83480 VA: 0x8D83480
	public void set_descriptor(RenderTextureDescriptor value) { }

	// RVA: 0x8D819A8 Offset: 0x8D819A8 VA: 0x8D819A8
	private static void ValidateRenderTextureDesc(RenderTextureDescriptor desc) { }

	// RVA: 0x8D8220C Offset: 0x8D8220C VA: 0x8D8220C
	internal static GraphicsFormat GetDefaultColorFormat(DefaultFormat format) { }

	// RVA: 0x8D82234 Offset: 0x8D82234 VA: 0x8D82234
	internal static GraphicsFormat GetDefaultDepthStencilFormat(DefaultFormat format, int depth) { }

	// RVA: 0x8D8312C Offset: 0x8D8312C VA: 0x8D8312C
	internal static GraphicsFormat GetCompatibleFormat(RenderTextureFormat renderTextureFormat, RenderTextureReadWrite readWrite) { }

	// RVA: 0x8D83514 Offset: 0x8D83514 VA: 0x8D83514
	public static RenderTexture GetTemporary(RenderTextureDescriptor desc) { }

	// RVA: 0x8D835D8 Offset: 0x8D835D8 VA: 0x8D835D8
	private static RenderTexture GetTemporaryImpl(int width, int height, GraphicsFormat depthStencilFormat, GraphicsFormat colorFormat, int antiAliasing = 1, RenderTextureMemoryless memorylessMode = 0, VRTextureUsage vrUsage = 0, bool useDynamicScale = false) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83824 Offset: 0x8D83824 VA: 0x8D83824
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, GraphicsFormat format, int antiAliasing, RenderTextureMemoryless memorylessMode, VRTextureUsage vrUsage, bool useDynamicScale) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83904 Offset: 0x8D83904 VA: 0x8D83904
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, GraphicsFormat format, int antiAliasing, RenderTextureMemoryless memorylessMode, VRTextureUsage vrUsage) { }

	[ExcludeFromDocs]
	// RVA: 0x8D839EC Offset: 0x8D839EC VA: 0x8D839EC
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, GraphicsFormat format, int antiAliasing, RenderTextureMemoryless memorylessMode) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83AC8 Offset: 0x8D83AC8 VA: 0x8D83AC8
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, GraphicsFormat format, int antiAliasing) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83AD0 Offset: 0x8D83AD0 VA: 0x8D83AD0
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, GraphicsFormat format) { }

	// RVA: 0x8D83ADC Offset: 0x8D83ADC VA: 0x8D83ADC
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, RenderTextureMemoryless memorylessMode, VRTextureUsage vrUsage, bool useDynamicScale) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83BD4 Offset: 0x8D83BD4 VA: 0x8D83BD4
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, RenderTextureMemoryless memorylessMode, VRTextureUsage vrUsage) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83BF4 Offset: 0x8D83BF4 VA: 0x8D83BF4
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, RenderTextureMemoryless memorylessMode) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83C18 Offset: 0x8D83C18 VA: 0x8D83C18
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83C40 Offset: 0x8D83C40 VA: 0x8D83C40
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83C6C Offset: 0x8D83C6C VA: 0x8D83C6C
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83C9C Offset: 0x8D83C9C VA: 0x8D83C9C
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer) { }

	[ExcludeFromDocs]
	// RVA: 0x8D83D50 Offset: 0x8D83D50 VA: 0x8D83D50
	public static RenderTexture GetTemporary(int width, int height) { }

	// RVA: 0x8D83E00 Offset: 0x8D83E00 VA: 0x8D83E00
	public bool get_isCubemap() { }

	// RVA: 0x8D83E3C Offset: 0x8D83E3C VA: 0x8D83E3C
	public void set_isCubemap(bool value) { }

	// RVA: 0x8D83E8C Offset: 0x8D83E8C VA: 0x8D83E8C
	public bool get_isVolume() { }

	// RVA: 0x8D83EC8 Offset: 0x8D83EC8 VA: 0x8D83EC8
	public void set_isVolume(bool value) { }

	// RVA: 0x8D83F14 Offset: 0x8D83F14 VA: 0x8D83F14
	public static bool get_enabled() { }

	// RVA: 0x8D83F1C Offset: 0x8D83F1C VA: 0x8D83F1C
	public static void set_enabled(bool value) { }

	[Obsolete("GetTexelOffset always returns zero now, no point in using it.", false)]
	[EditorBrowsable]
	// RVA: 0x8D83F20 Offset: 0x8D83F20 VA: 0x8D83F20
	public Vector2 GetTexelOffset() { }

	// RVA: 0x8D80C04 Offset: 0x8D80C04 VA: 0x8D80C04
	private void GetColorBuffer_Injected(out RenderBuffer ret) { }

	// RVA: 0x8D80CC4 Offset: 0x8D80CC4 VA: 0x8D80CC4
	private void GetDepthBuffer_Injected(out RenderBuffer ret) { }

	// RVA: 0x8D814F4 Offset: 0x8D814F4 VA: 0x8D814F4
	private void SetRenderTextureDescriptor_Injected(ref RenderTextureDescriptor desc) { }

	// RVA: 0x8D81558 Offset: 0x8D81558 VA: 0x8D81558
	private void GetDescriptor_Injected(out RenderTextureDescriptor ret) { }

	// RVA: 0x8D8160C Offset: 0x8D8160C VA: 0x8D8160C
	private static RenderTexture GetTemporary_Internal_Injected(ref RenderTextureDescriptor desc) { }
}
