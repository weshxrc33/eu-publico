// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Rendering
[UsedByNativeCode]
public struct VertexAttributeDescriptor : IEquatable<VertexAttributeDescriptor> // TypeDefIndex: 42736
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private VertexAttribute <attribute>k__BackingField; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private VertexAttributeFormat <format>k__BackingField; // 0x4
	[DebuggerBrowsable]
	[CompilerGenerated]
	private int <dimension>k__BackingField; // 0x8
	[DebuggerBrowsable]
	[CompilerGenerated]
	private int <stream>k__BackingField; // 0xC

	// Properties
	public VertexAttribute attribute { get; set; }
	public VertexAttributeFormat format { get; set; }
	public int dimension { get; set; }
	public int stream { get; set; }

	// Methods

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x8DBA448 Offset: 0x8DBA448 VA: 0x8DBA448
	public VertexAttribute get_attribute() { }

	[CompilerGenerated]
	// RVA: 0x8DBA458 Offset: 0x8DBA458 VA: 0x8DBA458
	public void set_attribute(VertexAttribute value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x8DBA468 Offset: 0x8DBA468 VA: 0x8DBA468
	public VertexAttributeFormat get_format() { }

	[CompilerGenerated]
	// RVA: 0x8DBA478 Offset: 0x8DBA478 VA: 0x8DBA478
	public void set_format(VertexAttributeFormat value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8DBA488 Offset: 0x8DBA488 VA: 0x8DBA488
	public int get_dimension() { }

	[CompilerGenerated]
	// RVA: 0x8DBA498 Offset: 0x8DBA498 VA: 0x8DBA498
	public void set_dimension(int value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x8DBA4A8 Offset: 0x8DBA4A8 VA: 0x8DBA4A8
	public int get_stream() { }

	[CompilerGenerated]
	// RVA: 0x8DBA4B8 Offset: 0x8DBA4B8 VA: 0x8DBA4B8
	public void set_stream(int value) { }

	// RVA: 0x8DBA4C8 Offset: 0x8DBA4C8 VA: 0x8DBA4C8
	public void .ctor(VertexAttribute attribute = 0, VertexAttributeFormat format = 0, int dimension = 3, int stream = 0) { }

	// RVA: 0x8DBA4E0 Offset: 0x8DBA4E0 VA: 0x8DBA4E0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DBA6F0 Offset: 0x8DBA6F0 VA: 0x8DBA6F0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8DBA738 Offset: 0x8DBA738 VA: 0x8DBA738 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8DBA80C Offset: 0x8DBA80C VA: 0x8DBA80C Slot: 4
	public bool Equals(VertexAttributeDescriptor other) { }
}
