// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public class SkeletonRendererInstruction // TypeDefIndex: 42000
{

	// Fields
	public readonly ExposedList<SubmeshInstruction> submeshInstructions; // 0x10
	public bool immutableTriangles; // 0x18
	public bool hasActiveClipping; // 0x19
	public int rawVertexCount; // 0x1C
	public readonly ExposedList<Attachment> attachments; // 0x20

	// Methods

	// RVA: 0x14545E4 Offset: 0x14545E4 VA: 0x14545E4
	public void Clear() { }

	// RVA: 0x1458BB4 Offset: 0x1458BB4 VA: 0x1458BB4
	public void SetWithSubset(ExposedList<SubmeshInstruction> instructions, int startSubmesh, int endSubmesh) { }

	// RVA: 0x1458F44 Offset: 0x1458F44 VA: 0x1458F44
	public void Set(SkeletonRendererInstruction other) { }

	// RVA: 0x14590F4 Offset: 0x14590F4 VA: 0x14590F4
	public static bool GeometryNotEqual(SkeletonRendererInstruction a, SkeletonRendererInstruction b) { }

	// RVA: 0x1458ACC Offset: 0x1458ACC VA: 0x1458ACC
	public void .ctor() { }
}
