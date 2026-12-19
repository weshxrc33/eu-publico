// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
internal sealed class ValueTypeFixupInfo // TypeDefIndex: 40741
{

	// Fields
	private readonly long _containerID; // 0x10
	private readonly FieldInfo _parentField; // 0x18
	private readonly int[] _parentIndex; // 0x20

	// Properties
	public long ContainerID { get; }
	public FieldInfo ParentField { get; }
	public int[] ParentIndex { get; }

	// Methods

	// RVA: 0x8A2F224 Offset: 0x8A2F224 VA: 0x8A2F224
	public void .ctor(long containerID, FieldInfo member, int[] parentIndex) { }

	// RVA: 0x8A2F3A8 Offset: 0x8A2F3A8 VA: 0x8A2F3A8
	public long get_ContainerID() { }

	// RVA: 0x8A2F3B0 Offset: 0x8A2F3B0 VA: 0x8A2F3B0
	public FieldInfo get_ParentField() { }

	// RVA: 0x8A2F3B8 Offset: 0x8A2F3B8 VA: 0x8A2F3B8
	public int[] get_ParentIndex() { }
}
