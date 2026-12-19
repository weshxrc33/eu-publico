// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public struct RenderTextureDescriptor // TypeDefIndex: 42351
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private int <width>k__BackingField; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private int <height>k__BackingField; // 0x4
	[CompilerGenerated]
	[DebuggerBrowsable]
	private int <msaaSamples>k__BackingField; // 0x8
	[DebuggerBrowsable]
	[CompilerGenerated]
	private int <volumeDepth>k__BackingField; // 0xC
	[CompilerGenerated]
	[DebuggerBrowsable]
	private int <mipCount>k__BackingField; // 0x10
	private GraphicsFormat _graphicsFormat; // 0x14
	[CompilerGenerated]
	[DebuggerBrowsable]
	private GraphicsFormat <stencilFormat>k__BackingField; // 0x18
	[DebuggerBrowsable]
	[CompilerGenerated]
	private GraphicsFormat <depthStencilFormat>k__BackingField; // 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable]
	private TextureDimension <dimension>k__BackingField; // 0x20
	[CompilerGenerated]
	[DebuggerBrowsable]
	private ShadowSamplingMode <shadowSamplingMode>k__BackingField; // 0x24
	[DebuggerBrowsable]
	[CompilerGenerated]
	private VRTextureUsage <vrUsage>k__BackingField; // 0x28
	private RenderTextureCreationFlags _flags; // 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable]
	private RenderTextureMemoryless <memoryless>k__BackingField; // 0x30

	// Properties
	public int width { get; set; }
	public int height { get; set; }
	public int msaaSamples { get; set; }
	public int volumeDepth { get; set; }
	public int mipCount { set; }
	public GraphicsFormat graphicsFormat { get; set; }
	public GraphicsFormat depthStencilFormat { get; set; }
	public RenderTextureFormat colorFormat { get; set; }
	public bool sRGB { get; set; }
	public int depthBufferBits { get; set; }
	public TextureDimension dimension { get; set; }
	public ShadowSamplingMode shadowSamplingMode { get; set; }
	public VRTextureUsage vrUsage { set; }
	public RenderTextureMemoryless memoryless { set; }
	public bool useMipMap { set; }
	internal bool createdFromScript { set; }
	public bool useDynamicScale { set; }

	// Methods

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x8D83F6C Offset: 0x8D83F6C VA: 0x8D83F6C
	public int get_width() { }

	[CompilerGenerated]
	// RVA: 0x8D83F7C Offset: 0x8D83F7C VA: 0x8D83F7C
	public void set_width(int value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8D83F8C Offset: 0x8D83F8C VA: 0x8D83F8C
	public int get_height() { }

	[CompilerGenerated]
	// RVA: 0x8D83F9C Offset: 0x8D83F9C VA: 0x8D83F9C
	public void set_height(int value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x8D83FAC Offset: 0x8D83FAC VA: 0x8D83FAC
	public int get_msaaSamples() { }

	[CompilerGenerated]
	// RVA: 0x8D83FBC Offset: 0x8D83FBC VA: 0x8D83FBC
	public void set_msaaSamples(int value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8D83FCC Offset: 0x8D83FCC VA: 0x8D83FCC
	public int get_volumeDepth() { }

	[CompilerGenerated]
	// RVA: 0x8D83FDC Offset: 0x8D83FDC VA: 0x8D83FDC
	public void set_volumeDepth(int value) { }

	[CompilerGenerated]
	// RVA: 0x8D83FEC Offset: 0x8D83FEC VA: 0x8D83FEC
	public void set_mipCount(int value) { }

	// RVA: 0x8D8350C Offset: 0x8D8350C VA: 0x8D8350C
	public GraphicsFormat get_graphicsFormat() { }

	// RVA: 0x8D84004 Offset: 0x8D84004 VA: 0x8D84004
	public void set_graphicsFormat(GraphicsFormat value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8D842C0 Offset: 0x8D842C0 VA: 0x8D842C0
	public GraphicsFormat get_depthStencilFormat() { }

	[CompilerGenerated]
	// RVA: 0x8D842D0 Offset: 0x8D842D0 VA: 0x8D842D0
	public void set_depthStencilFormat(GraphicsFormat value) { }

	// RVA: 0x8D842E0 Offset: 0x8D842E0 VA: 0x8D842E0
	public RenderTextureFormat get_colorFormat() { }

	// RVA: 0x8D84408 Offset: 0x8D84408 VA: 0x8D84408
	public void set_colorFormat(RenderTextureFormat value) { }

	// RVA: 0x8D844F8 Offset: 0x8D844F8 VA: 0x8D844F8
	public bool get_sRGB() { }

	// RVA: 0x8D84620 Offset: 0x8D84620 VA: 0x8D84620
	public void set_sRGB(bool value) { }

	// RVA: 0x8D84174 Offset: 0x8D84174 VA: 0x8D84174
	public int get_depthBufferBits() { }

	// RVA: 0x8D84204 Offset: 0x8D84204 VA: 0x8D84204
	public void set_depthBufferBits(int value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8D848DC Offset: 0x8D848DC VA: 0x8D848DC
	public TextureDimension get_dimension() { }

	[CompilerGenerated]
	// RVA: 0x8D848EC Offset: 0x8D848EC VA: 0x8D848EC
	public void set_dimension(TextureDimension value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8D848FC Offset: 0x8D848FC VA: 0x8D848FC
	public ShadowSamplingMode get_shadowSamplingMode() { }

	[CompilerGenerated]
	// RVA: 0x8D8490C Offset: 0x8D8490C VA: 0x8D8490C
	public void set_shadowSamplingMode(ShadowSamplingMode value) { }

	[CompilerGenerated]
	// RVA: 0x8D8491C Offset: 0x8D8491C VA: 0x8D8491C
	public void set_vrUsage(VRTextureUsage value) { }

	[CompilerGenerated]
	// RVA: 0x8D8492C Offset: 0x8D8492C VA: 0x8D8492C
	public void set_memoryless(RenderTextureMemoryless value) { }

	[ExcludeFromDocs]
	// RVA: 0x8D8493C Offset: 0x8D8493C VA: 0x8D8493C
	public void .ctor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits) { }

	[ExcludeFromDocs]
	// RVA: 0x8D849DC Offset: 0x8D849DC VA: 0x8D849DC
	public void .ctor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits, int mipCount) { }

	// RVA: 0x8D84A84 Offset: 0x8D84A84 VA: 0x8D84A84
	public void .ctor(int width, int height, RenderTextureFormat colorFormat, int depthBufferBits, int mipCount, RenderTextureReadWrite readWrite) { }

	[ExcludeFromDocs]
	// RVA: 0x8D8373C Offset: 0x8D8373C VA: 0x8D8373C
	public void .ctor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat) { }

	[ExcludeFromDocs]
	// RVA: 0x8D84C00 Offset: 0x8D84C00 VA: 0x8D84C00
	public void .ctor(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int mipCount) { }

	// RVA: 0x8D84158 Offset: 0x8D84158 VA: 0x8D84158
	private void SetOrClearRenderTextureCreationFlag(bool value, RenderTextureCreationFlags flag) { }

	// RVA: 0x8D84DC8 Offset: 0x8D84DC8 VA: 0x8D84DC8
	public void set_useMipMap(bool value) { }

	// RVA: 0x8D835B8 Offset: 0x8D835B8 VA: 0x8D835B8
	internal void set_createdFromScript(bool value) { }

	// RVA: 0x8D83804 Offset: 0x8D83804 VA: 0x8D83804
	public void set_useDynamicScale(bool value) { }
}
