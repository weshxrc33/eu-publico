// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class SkeletonBinary // TypeDefIndex: 41914
{

	// Fields
	public const int BONE_ROTATE = 0;
	public const int BONE_TRANSLATE = 1;
	public const int BONE_SCALE = 2;
	public const int BONE_SHEAR = 3;
	public const int SLOT_ATTACHMENT = 0;
	public const int SLOT_COLOR = 1;
	public const int SLOT_TWO_COLOR = 2;
	public const int PATH_POSITION = 0;
	public const int PATH_SPACING = 1;
	public const int PATH_MIX = 2;
	public const int CURVE_LINEAR = 0;
	public const int CURVE_STEPPED = 1;
	public const int CURVE_BEZIER = 2;
	[CompilerGenerated]
	private float <Scale>k__BackingField; // 0x10
	private AttachmentLoader attachmentLoader; // 0x18
	private List<SkeletonJson.LinkedMesh> linkedMeshes; // 0x20
	public static readonly int[] TransformModeValues; // 0x0

	// Properties
	public float Scale { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x142051C Offset: 0x142051C VA: 0x142051C
	public float get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x1420524 Offset: 0x1420524 VA: 0x1420524
	public void set_Scale(float value) { }

	// RVA: 0x142052C Offset: 0x142052C VA: 0x142052C
	public void .ctor(Atlas[] atlasArray) { }

	// RVA: 0x1420598 Offset: 0x1420598 VA: 0x1420598
	public void .ctor(AttachmentLoader attachmentLoader) { }

	// RVA: 0x1420698 Offset: 0x1420698 VA: 0x1420698
	public SkeletonData ReadSkeletonData(string path) { }

	// RVA: 0x14223B0 Offset: 0x14223B0 VA: 0x14223B0
	public static string GetVersionString(Stream file) { }

	// RVA: 0x1420870 Offset: 0x1420870 VA: 0x1420870
	public SkeletonData ReadSkeletonData(Stream file) { }

	// RVA: 0x1422468 Offset: 0x1422468 VA: 0x1422468
	private Skin ReadSkin(SkeletonBinary.SkeletonInput input, SkeletonData skeletonData, bool defaultSkin, bool nonessential) { }

	// RVA: 0x1424914 Offset: 0x1424914 VA: 0x1424914
	private Attachment ReadAttachment(SkeletonBinary.SkeletonInput input, SkeletonData skeletonData, Skin skin, int slotIndex, string attachmentName, bool nonessential) { }

	// RVA: 0x14254B4 Offset: 0x14254B4 VA: 0x14254B4
	private SkeletonBinary.Vertices ReadVertices(SkeletonBinary.SkeletonInput input, int vertexCount) { }

	// RVA: 0x14257E8 Offset: 0x14257E8 VA: 0x14257E8
	private float[] ReadFloatArray(SkeletonBinary.SkeletonInput input, int n, float scale) { }

	// RVA: 0x1425914 Offset: 0x1425914 VA: 0x1425914
	private int[] ReadShortArray(SkeletonBinary.SkeletonInput input) { }

	// RVA: 0x1422984 Offset: 0x1422984 VA: 0x1422984
	private Animation ReadAnimation(string name, SkeletonBinary.SkeletonInput input, SkeletonData skeletonData) { }

	// RVA: 0x1425A0C Offset: 0x1425A0C VA: 0x1425A0C
	private void ReadCurve(SkeletonBinary.SkeletonInput input, int frameIndex, CurveTimeline timeline) { }

	// RVA: 0x1425B08 Offset: 0x1425B08 VA: 0x1425B08
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
internal class Vertices // TypeDefIndex: 41912
{

	// Fields
	public int[] bones; // 0x10
	public float[] vertices; // 0x18

	// Methods

	// RVA: 0x1425BA4 Offset: 0x1425BA4 VA: 0x1425BA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
internal class SkeletonInput // TypeDefIndex: 41913
{

	// Fields
	private byte[] chars; // 0x10
	private byte[] bytesBigEndian; // 0x18
	internal ExposedList<string> strings; // 0x20
	private Stream input; // 0x28

	// Methods

	// RVA: 0x1425BAC Offset: 0x1425BAC VA: 0x1425BAC
	public void .ctor(Stream input) { }

	// RVA: 0x1425C4C Offset: 0x1425C4C VA: 0x1425C4C
	public byte ReadByte() { }

	// RVA: 0x1425C90 Offset: 0x1425C90 VA: 0x1425C90
	public sbyte ReadSByte() { }

	// RVA: 0x1425D10 Offset: 0x1425D10 VA: 0x1425D10
	public bool ReadBoolean() { }

	// RVA: 0x1425D58 Offset: 0x1425D58 VA: 0x1425D58
	public float ReadFloat() { }

	// RVA: 0x1425E7C Offset: 0x1425E7C VA: 0x1425E7C
	public int ReadInt() { }

	// RVA: 0x1425F24 Offset: 0x1425F24 VA: 0x1425F24
	public int ReadInt(bool optimizePositive) { }

	// RVA: 0x142603C Offset: 0x142603C VA: 0x142603C
	public string ReadString() { }

	// RVA: 0x142620C Offset: 0x142620C VA: 0x142620C
	public string ReadStringRef() { }

	// RVA: 0x1426150 Offset: 0x1426150 VA: 0x1426150
	public void ReadFully(byte[] buffer, int offset, int length) { }

	// RVA: 0x1426274 Offset: 0x1426274 VA: 0x1426274
	public string GetVersionString() { }
}
