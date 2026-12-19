// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class MeshAttachment : VertexAttachment, IHasRendererObject // TypeDefIndex: 41887
{

	// Fields
	internal float regionOffsetX; // 0x40
	internal float regionOffsetY; // 0x44
	internal float regionWidth; // 0x48
	internal float regionHeight; // 0x4C
	internal float regionOriginalWidth; // 0x50
	internal float regionOriginalHeight; // 0x54
	private MeshAttachment parentMesh; // 0x58
	internal float[] uvs; // 0x60
	internal float[] regionUVs; // 0x68
	internal int[] triangles; // 0x70
	internal float r; // 0x78
	internal float g; // 0x7C
	internal float b; // 0x80
	internal float a; // 0x84
	internal int hulllength; // 0x88
	[CompilerGenerated]
	private string <Path>k__BackingField; // 0x90
	[CompilerGenerated]
	private object <RendererObject>k__BackingField; // 0x98
	[CompilerGenerated]
	private float <RegionU>k__BackingField; // 0xA0
	[CompilerGenerated]
	private float <RegionV>k__BackingField; // 0xA4
	[CompilerGenerated]
	private float <RegionU2>k__BackingField; // 0xA8
	[CompilerGenerated]
	private float <RegionV2>k__BackingField; // 0xAC
	[CompilerGenerated]
	private bool <RegionRotate>k__BackingField; // 0xB0
	[CompilerGenerated]
	private int <RegionDegrees>k__BackingField; // 0xB4
	[CompilerGenerated]
	private int[] <Edges>k__BackingField; // 0xB8
	[CompilerGenerated]
	private float <Width>k__BackingField; // 0xC0
	[CompilerGenerated]
	private float <Height>k__BackingField; // 0xC4

	// Properties
	public int HullLength { get; set; }
	public float[] RegionUVs { get; set; }
	public float[] UVs { get; set; }
	public int[] Triangles { get; set; }
	public float R { get; set; }
	public float G { get; set; }
	public float B { get; set; }
	public float A { get; set; }
	public string Path { get; set; }
	public object RendererObject { get; set; }
	public float RegionU { get; set; }
	public float RegionV { get; set; }
	public float RegionU2 { get; set; }
	public float RegionV2 { get; set; }
	public bool RegionRotate { get; set; }
	public int RegionDegrees { get; set; }
	public float RegionOffsetX { get; set; }
	public float RegionOffsetY { get; set; }
	public float RegionWidth { get; set; }
	public float RegionHeight { get; set; }
	public float RegionOriginalWidth { get; set; }
	public float RegionOriginalHeight { get; set; }
	public MeshAttachment ParentMesh { get; set; }
	public int[] Edges { get; set; }
	public float Width { get; set; }
	public float Height { get; set; }

	// Methods

	// RVA: 0x14158B4 Offset: 0x14158B4 VA: 0x14158B4
	public int get_HullLength() { }

	// RVA: 0x14158BC Offset: 0x14158BC VA: 0x14158BC
	public void set_HullLength(int value) { }

	// RVA: 0x14158C4 Offset: 0x14158C4 VA: 0x14158C4
	public float[] get_RegionUVs() { }

	// RVA: 0x14158CC Offset: 0x14158CC VA: 0x14158CC
	public void set_RegionUVs(float[] value) { }

	// RVA: 0x14158D4 Offset: 0x14158D4 VA: 0x14158D4
	public float[] get_UVs() { }

	// RVA: 0x14158DC Offset: 0x14158DC VA: 0x14158DC
	public void set_UVs(float[] value) { }

	// RVA: 0x14158E4 Offset: 0x14158E4 VA: 0x14158E4
	public int[] get_Triangles() { }

	// RVA: 0x14158EC Offset: 0x14158EC VA: 0x14158EC
	public void set_Triangles(int[] value) { }

	// RVA: 0x14158F4 Offset: 0x14158F4 VA: 0x14158F4
	public float get_R() { }

	// RVA: 0x14158FC Offset: 0x14158FC VA: 0x14158FC
	public void set_R(float value) { }

	// RVA: 0x1415904 Offset: 0x1415904 VA: 0x1415904
	public float get_G() { }

	// RVA: 0x141590C Offset: 0x141590C VA: 0x141590C
	public void set_G(float value) { }

	// RVA: 0x1415914 Offset: 0x1415914 VA: 0x1415914
	public float get_B() { }

	// RVA: 0x141591C Offset: 0x141591C VA: 0x141591C
	public void set_B(float value) { }

	// RVA: 0x1415924 Offset: 0x1415924 VA: 0x1415924
	public float get_A() { }

	// RVA: 0x141592C Offset: 0x141592C VA: 0x141592C
	public void set_A(float value) { }

	[CompilerGenerated]
	// RVA: 0x1415934 Offset: 0x1415934 VA: 0x1415934
	public string get_Path() { }

	[CompilerGenerated]
	// RVA: 0x141593C Offset: 0x141593C VA: 0x141593C
	public void set_Path(string value) { }

	[CompilerGenerated]
	// RVA: 0x1415944 Offset: 0x1415944 VA: 0x1415944 Slot: 5
	public object get_RendererObject() { }

	[CompilerGenerated]
	// RVA: 0x141594C Offset: 0x141594C VA: 0x141594C Slot: 6
	public void set_RendererObject(object value) { }

	[CompilerGenerated]
	// RVA: 0x1415954 Offset: 0x1415954 VA: 0x1415954
	public float get_RegionU() { }

	[CompilerGenerated]
	// RVA: 0x141595C Offset: 0x141595C VA: 0x141595C
	public void set_RegionU(float value) { }

	[CompilerGenerated]
	// RVA: 0x1415964 Offset: 0x1415964 VA: 0x1415964
	public float get_RegionV() { }

	[CompilerGenerated]
	// RVA: 0x141596C Offset: 0x141596C VA: 0x141596C
	public void set_RegionV(float value) { }

	[CompilerGenerated]
	// RVA: 0x1415974 Offset: 0x1415974 VA: 0x1415974
	public float get_RegionU2() { }

	[CompilerGenerated]
	// RVA: 0x141597C Offset: 0x141597C VA: 0x141597C
	public void set_RegionU2(float value) { }

	[CompilerGenerated]
	// RVA: 0x1415984 Offset: 0x1415984 VA: 0x1415984
	public float get_RegionV2() { }

	[CompilerGenerated]
	// RVA: 0x141598C Offset: 0x141598C VA: 0x141598C
	public void set_RegionV2(float value) { }

	[CompilerGenerated]
	// RVA: 0x1415994 Offset: 0x1415994 VA: 0x1415994
	public bool get_RegionRotate() { }

	[CompilerGenerated]
	// RVA: 0x141599C Offset: 0x141599C VA: 0x141599C
	public void set_RegionRotate(bool value) { }

	[CompilerGenerated]
	// RVA: 0x14159A4 Offset: 0x14159A4 VA: 0x14159A4
	public int get_RegionDegrees() { }

	[CompilerGenerated]
	// RVA: 0x14159AC Offset: 0x14159AC VA: 0x14159AC
	public void set_RegionDegrees(int value) { }

	// RVA: 0x14159B4 Offset: 0x14159B4 VA: 0x14159B4
	public float get_RegionOffsetX() { }

	// RVA: 0x14159BC Offset: 0x14159BC VA: 0x14159BC
	public void set_RegionOffsetX(float value) { }

	// RVA: 0x14159C4 Offset: 0x14159C4 VA: 0x14159C4
	public float get_RegionOffsetY() { }

	// RVA: 0x14159CC Offset: 0x14159CC VA: 0x14159CC
	public void set_RegionOffsetY(float value) { }

	// RVA: 0x14159D4 Offset: 0x14159D4 VA: 0x14159D4
	public float get_RegionWidth() { }

	// RVA: 0x14159DC Offset: 0x14159DC VA: 0x14159DC
	public void set_RegionWidth(float value) { }

	// RVA: 0x14159E4 Offset: 0x14159E4 VA: 0x14159E4
	public float get_RegionHeight() { }

	// RVA: 0x14159EC Offset: 0x14159EC VA: 0x14159EC
	public void set_RegionHeight(float value) { }

	// RVA: 0x14159F4 Offset: 0x14159F4 VA: 0x14159F4
	public float get_RegionOriginalWidth() { }

	// RVA: 0x14159FC Offset: 0x14159FC VA: 0x14159FC
	public void set_RegionOriginalWidth(float value) { }

	// RVA: 0x1415A04 Offset: 0x1415A04 VA: 0x1415A04
	public float get_RegionOriginalHeight() { }

	// RVA: 0x1415A0C Offset: 0x1415A0C VA: 0x1415A0C
	public void set_RegionOriginalHeight(float value) { }

	// RVA: 0x1415A14 Offset: 0x1415A14 VA: 0x1415A14
	public MeshAttachment get_ParentMesh() { }

	// RVA: 0x1415A1C Offset: 0x1415A1C VA: 0x1415A1C
	public void set_ParentMesh(MeshAttachment value) { }

	[CompilerGenerated]
	// RVA: 0x1415AB0 Offset: 0x1415AB0 VA: 0x1415AB0
	public int[] get_Edges() { }

	[CompilerGenerated]
	// RVA: 0x1415AB8 Offset: 0x1415AB8 VA: 0x1415AB8
	public void set_Edges(int[] value) { }

	[CompilerGenerated]
	// RVA: 0x1415AC0 Offset: 0x1415AC0 VA: 0x1415AC0
	public float get_Width() { }

	[CompilerGenerated]
	// RVA: 0x1415AC8 Offset: 0x1415AC8 VA: 0x1415AC8
	public void set_Width(float value) { }

	[CompilerGenerated]
	// RVA: 0x1415AD0 Offset: 0x1415AD0 VA: 0x1415AD0
	public float get_Height() { }

	[CompilerGenerated]
	// RVA: 0x1415AD8 Offset: 0x1415AD8 VA: 0x1415AD8
	public void set_Height(float value) { }

	// RVA: 0x1414F4C Offset: 0x1414F4C VA: 0x1414F4C
	public void .ctor(string name) { }

	// RVA: 0x1415AE0 Offset: 0x1415AE0 VA: 0x1415AE0
	public void UpdateUVs() { }

	// RVA: 0x1415EA8 Offset: 0x1415EA8 VA: 0x1415EA8 Slot: 4
	public override Attachment Copy() { }

	// RVA: 0x1416130 Offset: 0x1416130 VA: 0x1416130
	public MeshAttachment NewLinkedMesh() { }
}
