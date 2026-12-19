// Dll : mscorlib.dll
// Namespace: System.Reflection
[ComVisible(true)]
public class LocalVariableInfo // TypeDefIndex: 41077
{

	// Fields
	internal Type type; // 0x10
	internal bool is_pinned; // 0x18
	internal ushort position; // 0x1A

	// Properties
	public virtual bool IsPinned { get; }
	public virtual int LocalIndex { get; }
	public virtual Type LocalType { get; }

	// Methods

	// RVA: 0x8A8150C Offset: 0x8A8150C VA: 0x8A8150C
	protected void .ctor() { }

	// RVA: 0x8A81514 Offset: 0x8A81514 VA: 0x8A81514 Slot: 4
	public virtual bool get_IsPinned() { }

	// RVA: 0x8A8151C Offset: 0x8A8151C VA: 0x8A8151C Slot: 5
	public virtual int get_LocalIndex() { }

	// RVA: 0x8A81524 Offset: 0x8A81524 VA: 0x8A81524 Slot: 6
	public virtual Type get_LocalType() { }

	// RVA: 0x8A8152C Offset: 0x8A8152C VA: 0x8A8152C Slot: 3
	public override string ToString() { }
}
