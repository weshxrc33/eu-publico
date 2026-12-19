// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class RegionAttachment : Attachment, IHasRendererObject // TypeDefIndex: 41890
{

	// Fields
	public const int BLX = 0;
	public const int BLY = 1;
	public const int ULX = 2;
	public const int ULY = 3;
	public const int URX = 4;
	public const int URY = 5;
	public const int BRX = 6;
	public const int BRY = 7;
	internal float x; // 0x18
	internal float y; // 0x1C
	internal float rotation; // 0x20
	internal float scaleX; // 0x24
	internal float scaleY; // 0x28
	internal float width; // 0x2C
	internal float height; // 0x30
	internal float regionOffsetX; // 0x34
	internal float regionOffsetY; // 0x38
	internal float regionWidth; // 0x3C
	internal float regionHeight; // 0x40
	internal float regionOriginalWidth; // 0x44
	internal float regionOriginalHeight; // 0x48
	internal float[] offset; // 0x50
	internal float[] uvs; // 0x58
	internal float r; // 0x60
	internal float g; // 0x64
	internal float b; // 0x68
	internal float a; // 0x6C
	[CompilerGenerated]
	private string <Path>k__BackingField; // 0x70
	[CompilerGenerated]
	private object <RendererObject>k__BackingField; // 0x78

	// Properties
	public float X { get; set; }
	public float Y { get; set; }
	public float Rotation { get; set; }
	public float ScaleX { get; set; }
	public float ScaleY { get; set; }
	public float Width { get; set; }
	public float Height { get; set; }
	public float R { get; set; }
	public float G { get; set; }
	public float B { get; set; }
	public float A { get; set; }
	public string Path { get; set; }
	public object RendererObject { get; set; }
	public float RegionOffsetX { get; set; }
	public float RegionOffsetY { get; set; }
	public float RegionWidth { get; set; }
	public float RegionHeight { get; set; }
	public float RegionOriginalWidth { get; set; }
	public float RegionOriginalHeight { get; set; }
	public float[] Offset { get; }
	public float[] UVs { get; }

	// Methods

	// RVA: 0x1416830 Offset: 0x1416830 VA: 0x1416830
	public float get_X() { }

	// RVA: 0x1416838 Offset: 0x1416838 VA: 0x1416838
	public void set_X(float value) { }

	// RVA: 0x1416840 Offset: 0x1416840 VA: 0x1416840
	public float get_Y() { }

	// RVA: 0x1416848 Offset: 0x1416848 VA: 0x1416848
	public void set_Y(float value) { }

	// RVA: 0x1416850 Offset: 0x1416850 VA: 0x1416850
	public float get_Rotation() { }

	// RVA: 0x1416858 Offset: 0x1416858 VA: 0x1416858
	public void set_Rotation(float value) { }

	// RVA: 0x1416860 Offset: 0x1416860 VA: 0x1416860
	public float get_ScaleX() { }

	// RVA: 0x1416868 Offset: 0x1416868 VA: 0x1416868
	public void set_ScaleX(float value) { }

	// RVA: 0x1416870 Offset: 0x1416870 VA: 0x1416870
	public float get_ScaleY() { }

	// RVA: 0x1416878 Offset: 0x1416878 VA: 0x1416878
	public void set_ScaleY(float value) { }

	// RVA: 0x1416880 Offset: 0x1416880 VA: 0x1416880
	public float get_Width() { }

	// RVA: 0x1416888 Offset: 0x1416888 VA: 0x1416888
	public void set_Width(float value) { }

	// RVA: 0x1416890 Offset: 0x1416890 VA: 0x1416890
	public float get_Height() { }

	// RVA: 0x1416898 Offset: 0x1416898 VA: 0x1416898
	public void set_Height(float value) { }

	// RVA: 0x14168A0 Offset: 0x14168A0 VA: 0x14168A0
	public float get_R() { }

	// RVA: 0x14168A8 Offset: 0x14168A8 VA: 0x14168A8
	public void set_R(float value) { }

	// RVA: 0x14168B0 Offset: 0x14168B0 VA: 0x14168B0
	public float get_G() { }

	// RVA: 0x14168B8 Offset: 0x14168B8 VA: 0x14168B8
	public void set_G(float value) { }

	// RVA: 0x14168C0 Offset: 0x14168C0 VA: 0x14168C0
	public float get_B() { }

	// RVA: 0x14168C8 Offset: 0x14168C8 VA: 0x14168C8
	public void set_B(float value) { }

	// RVA: 0x14168D0 Offset: 0x14168D0 VA: 0x14168D0
	public float get_A() { }

	// RVA: 0x14168D8 Offset: 0x14168D8 VA: 0x14168D8
	public void set_A(float value) { }

	[CompilerGenerated]
	// RVA: 0x14168E0 Offset: 0x14168E0 VA: 0x14168E0
	public string get_Path() { }

	[CompilerGenerated]
	// RVA: 0x14168E8 Offset: 0x14168E8 VA: 0x14168E8
	public void set_Path(string value) { }

	[CompilerGenerated]
	// RVA: 0x14168F0 Offset: 0x14168F0 VA: 0x14168F0 Slot: 5
	public object get_RendererObject() { }

	[CompilerGenerated]
	// RVA: 0x14168F8 Offset: 0x14168F8 VA: 0x14168F8 Slot: 6
	public void set_RendererObject(object value) { }

	// RVA: 0x1416900 Offset: 0x1416900 VA: 0x1416900
	public float get_RegionOffsetX() { }

	// RVA: 0x1416908 Offset: 0x1416908 VA: 0x1416908
	public void set_RegionOffsetX(float value) { }

	// RVA: 0x1416910 Offset: 0x1416910 VA: 0x1416910
	public float get_RegionOffsetY() { }

	// RVA: 0x1416918 Offset: 0x1416918 VA: 0x1416918
	public void set_RegionOffsetY(float value) { }

	// RVA: 0x1416920 Offset: 0x1416920 VA: 0x1416920
	public float get_RegionWidth() { }

	// RVA: 0x1416928 Offset: 0x1416928 VA: 0x1416928
	public void set_RegionWidth(float value) { }

	// RVA: 0x1416930 Offset: 0x1416930 VA: 0x1416930
	public float get_RegionHeight() { }

	// RVA: 0x1416938 Offset: 0x1416938 VA: 0x1416938
	public void set_RegionHeight(float value) { }

	// RVA: 0x1416940 Offset: 0x1416940 VA: 0x1416940
	public float get_RegionOriginalWidth() { }

	// RVA: 0x1416948 Offset: 0x1416948 VA: 0x1416948
	public void set_RegionOriginalWidth(float value) { }

	// RVA: 0x1416950 Offset: 0x1416950 VA: 0x1416950
	public float get_RegionOriginalHeight() { }

	// RVA: 0x1416958 Offset: 0x1416958 VA: 0x1416958
	public void set_RegionOriginalHeight(float value) { }

	// RVA: 0x1416960 Offset: 0x1416960 VA: 0x1416960
	public float[] get_Offset() { }

	// RVA: 0x1416968 Offset: 0x1416968 VA: 0x1416968
	public float[] get_UVs() { }

	// RVA: 0x1414C44 Offset: 0x1414C44 VA: 0x1414C44
	public void .ctor(string name) { }

	// RVA: 0x1416970 Offset: 0x1416970 VA: 0x1416970
	public void UpdateOffset() { }

	// RVA: 0x1414CE4 Offset: 0x1414CE4 VA: 0x1414CE4
	public void SetUVs(float u, float v, float u2, float v2, bool rotate) { }

	// RVA: 0x1416C14 Offset: 0x1416C14 VA: 0x1416C14
	public void ComputeWorldVertices(Bone bone, float[] worldVertices, int offset, int stride = 2) { }

	// RVA: 0x1416D70 Offset: 0x1416D70 VA: 0x1416D70 Slot: 4
	public override Attachment Copy() { }
}
