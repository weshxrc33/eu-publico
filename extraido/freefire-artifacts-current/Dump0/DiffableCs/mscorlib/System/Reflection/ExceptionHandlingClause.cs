// Dll : mscorlib.dll
// Namespace: System.Reflection
[ComVisible(true)]
public class ExceptionHandlingClause // TypeDefIndex: 41076
{

	// Fields
	internal Type catch_type; // 0x10
	internal int filter_offset; // 0x18
	internal ExceptionHandlingClauseOptions flags; // 0x1C
	internal int try_offset; // 0x20
	internal int try_length; // 0x24
	internal int handler_offset; // 0x28
	internal int handler_length; // 0x2C

	// Properties
	public virtual Type CatchType { get; }
	public virtual int FilterOffset { get; }
	public virtual ExceptionHandlingClauseOptions Flags { get; }
	public virtual int HandlerLength { get; }
	public virtual int HandlerOffset { get; }
	public virtual int TryLength { get; }
	public virtual int TryOffset { get; }

	// Methods

	// RVA: 0x8A81168 Offset: 0x8A81168 VA: 0x8A81168
	protected void .ctor() { }

	// RVA: 0x8A81170 Offset: 0x8A81170 VA: 0x8A81170 Slot: 4
	public virtual Type get_CatchType() { }

	// RVA: 0x8A81178 Offset: 0x8A81178 VA: 0x8A81178 Slot: 5
	public virtual int get_FilterOffset() { }

	// RVA: 0x8A81180 Offset: 0x8A81180 VA: 0x8A81180 Slot: 6
	public virtual ExceptionHandlingClauseOptions get_Flags() { }

	// RVA: 0x8A81188 Offset: 0x8A81188 VA: 0x8A81188 Slot: 7
	public virtual int get_HandlerLength() { }

	// RVA: 0x8A81190 Offset: 0x8A81190 VA: 0x8A81190 Slot: 8
	public virtual int get_HandlerOffset() { }

	// RVA: 0x8A81198 Offset: 0x8A81198 VA: 0x8A81198 Slot: 9
	public virtual int get_TryLength() { }

	// RVA: 0x8A811A0 Offset: 0x8A811A0 VA: 0x8A811A0 Slot: 10
	public virtual int get_TryOffset() { }

	// RVA: 0x8A811A8 Offset: 0x8A811A8 VA: 0x8A811A8 Slot: 3
	public override string ToString() { }
}
