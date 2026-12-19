// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public abstract class VertexAttachment : Attachment // TypeDefIndex: 41891
{

	// Fields
	private static int nextID; // 0x0
	private static readonly object nextIdLock; // 0x8
	internal readonly int id; // 0x18
	internal int[] bones; // 0x20
	internal float[] vertices; // 0x28
	internal int worldVerticesLength; // 0x30
	internal VertexAttachment deformAttachment; // 0x38

	// Properties
	public int Id { get; }
	public int[] Bones { get; set; }
	public float[] Vertices { get; set; }
	public int WorldVerticesLength { get; set; }
	public VertexAttachment DeformAttachment { get; set; }

	// Methods

	// RVA: 0x1416E68 Offset: 0x1416E68 VA: 0x1416E68
	public int get_Id() { }

	// RVA: 0x1416E70 Offset: 0x1416E70 VA: 0x1416E70
	public int[] get_Bones() { }

	// RVA: 0x1416E78 Offset: 0x1416E78 VA: 0x1416E78
	public void set_Bones(int[] value) { }

	// RVA: 0x1416E80 Offset: 0x1416E80 VA: 0x1416E80
	public float[] get_Vertices() { }

	// RVA: 0x1416E88 Offset: 0x1416E88 VA: 0x1416E88
	public void set_Vertices(float[] value) { }

	// RVA: 0x1416E90 Offset: 0x1416E90 VA: 0x1416E90
	public int get_WorldVerticesLength() { }

	// RVA: 0x1416E98 Offset: 0x1416E98 VA: 0x1416E98
	public void set_WorldVerticesLength(int value) { }

	// RVA: 0x1416EA0 Offset: 0x1416EA0 VA: 0x1416EA0
	public VertexAttachment get_DeformAttachment() { }

	// RVA: 0x1416EA8 Offset: 0x1416EA8 VA: 0x1416EA8
	public void set_DeformAttachment(VertexAttachment value) { }

	// RVA: 0x1415480 Offset: 0x1415480 VA: 0x1415480
	public void .ctor(string name) { }

	// RVA: 0x1416EB0 Offset: 0x1416EB0 VA: 0x1416EB0
	public void ComputeWorldVertices(Slot slot, float[] worldVertices) { }

	// RVA: 0x1416EC8 Offset: 0x1416EC8 VA: 0x1416EC8
	public void ComputeWorldVertices(Slot slot, int start, int count, float[] worldVertices, int offset, int stride = 2) { }

	// RVA: 0x1415694 Offset: 0x1415694 VA: 0x1415694
	internal void CopyTo(VertexAttachment attachment) { }

	// RVA: 0x14174AC Offset: 0x14174AC VA: 0x14174AC
	private static void .cctor() { }
}
