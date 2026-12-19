// Dll : mscorlib.dll
// Namespace: System.Reflection.Emit
public class ILGenerator // TypeDefIndex: 41107
{

	// Methods

	// RVA: 0x8A8FF60 Offset: 0x8A8FF60 VA: 0x8A8FF60 Slot: 4
	public virtual Label BeginExceptionBlock() { }

	// RVA: 0x8A8FFA0 Offset: 0x8A8FFA0 VA: 0x8A8FFA0 Slot: 5
	public virtual void BeginFinallyBlock() { }

	// RVA: 0x8A8FFE0 Offset: 0x8A8FFE0 VA: 0x8A8FFE0 Slot: 6
	public virtual LocalBuilder DeclareLocal(Type localType) { }

	// RVA: 0x8A90020 Offset: 0x8A90020 VA: 0x8A90020 Slot: 7
	public virtual Label DefineLabel() { }

	// RVA: 0x8A90060 Offset: 0x8A90060 VA: 0x8A90060 Slot: 8
	public virtual void Emit(OpCode opcode) { }

	// RVA: 0x8A900A0 Offset: 0x8A900A0 VA: 0x8A900A0 Slot: 9
	public virtual void Emit(OpCode opcode, byte arg) { }

	// RVA: 0x8A900E0 Offset: 0x8A900E0 VA: 0x8A900E0 Slot: 10
	public virtual void Emit(OpCode opcode, double arg) { }

	// RVA: 0x8A90120 Offset: 0x8A90120 VA: 0x8A90120 Slot: 11
	public virtual void Emit(OpCode opcode, int arg) { }

	// RVA: 0x8A90160 Offset: 0x8A90160 VA: 0x8A90160 Slot: 12
	public virtual void Emit(OpCode opcode, long arg) { }

	// RVA: 0x8A901A0 Offset: 0x8A901A0 VA: 0x8A901A0 Slot: 13
	public virtual void Emit(OpCode opcode, ConstructorInfo con) { }

	// RVA: 0x8A901E0 Offset: 0x8A901E0 VA: 0x8A901E0 Slot: 14
	public virtual void Emit(OpCode opcode, Label label) { }

	// RVA: 0x8A90220 Offset: 0x8A90220 VA: 0x8A90220 Slot: 15
	public virtual void Emit(OpCode opcode, Label[] labels) { }

	// RVA: 0x8A90260 Offset: 0x8A90260 VA: 0x8A90260 Slot: 16
	public virtual void Emit(OpCode opcode, LocalBuilder local) { }

	// RVA: 0x8A902A0 Offset: 0x8A902A0 VA: 0x8A902A0 Slot: 17
	public virtual void Emit(OpCode opcode, FieldInfo field) { }

	[CLSCompliant(false)]
	// RVA: 0x8A902E0 Offset: 0x8A902E0 VA: 0x8A902E0
	public void Emit(OpCode opcode, sbyte arg) { }

	// RVA: 0x8A90320 Offset: 0x8A90320 VA: 0x8A90320 Slot: 18
	public virtual void Emit(OpCode opcode, float arg) { }

	// RVA: 0x8A90360 Offset: 0x8A90360 VA: 0x8A90360 Slot: 19
	public virtual void Emit(OpCode opcode, string str) { }

	// RVA: 0x8A903A0 Offset: 0x8A903A0 VA: 0x8A903A0 Slot: 20
	public virtual void Emit(OpCode opcode, Type cls) { }

	// RVA: 0x8A903E0 Offset: 0x8A903E0 VA: 0x8A903E0 Slot: 21
	public virtual void EmitCall(OpCode opcode, MethodInfo methodInfo, Type[] optionalParameterTypes) { }

	// RVA: 0x8A90420 Offset: 0x8A90420 VA: 0x8A90420 Slot: 22
	public virtual void EndExceptionBlock() { }

	// RVA: 0x8A90460 Offset: 0x8A90460 VA: 0x8A90460 Slot: 23
	public virtual void MarkLabel(Label loc) { }
}
