// Dll : IFix.Core.dll
// Namespace: IFix.Core
public class AnonymousStorey // TypeDefIndex: 43920
{

	// Fields
	private Value[] unmanagedFields; // 0x10
	private object[] managedFields; // 0x18
	internal int typeId; // 0x20
	protected VirtualMachine virtualMachine; // 0x28
	private int equalMethodId; // 0x30
	private int finalizeMethodId; // 0x34
	private int getHashCodeMethodId; // 0x38
	private int toStringMethodId; // 0x3C

	// Methods

	// RVA: 0x87E7D24 Offset: 0x87E7D24 VA: 0x87E7D24
	public void .ctor(int fieldNum, int[] fieldTypes, int typeID, int[] vTable, VirtualMachine virtualMachine) { }

	// RVA: 0x87E8010 Offset: 0x87E8010 VA: 0x87E8010
	internal void Ldfld(int fieldIndex, Value* evaluationStackBase, Value* evaluationStackPointer, object[] managedStack) { }

	// RVA: 0x87E8120 Offset: 0x87E8120 VA: 0x87E8120
	internal void Stfld(int fieldIndex, Value* evaluationStackBase, Value* evaluationStackPointer, object[] managedStack) { }

	// RVA: 0x87E8218 Offset: 0x87E8218 VA: 0x87E8218
	internal object Get(int fieldIndex, Type type, VirtualMachine virtualMachine, bool valueTypeClone) { }

	// RVA: 0x87E8F38 Offset: 0x87E8F38 VA: 0x87E8F38
	internal void Set(int fieldIndex, object obj, Type type, VirtualMachine virtualMachine) { }

	// RVA: 0x87E92A0 Offset: 0x87E92A0 VA: 0x87E92A0
	public bool ObjectEquals(object obj) { }

	// RVA: 0x87E92A8 Offset: 0x87E92A8 VA: 0x87E92A8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x87E9514 Offset: 0x87E9514 VA: 0x87E9514
	public int ObjectGetHashCode() { }

	// RVA: 0x87E951C Offset: 0x87E951C VA: 0x87E951C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x87E95D8 Offset: 0x87E95D8 VA: 0x87E95D8
	public string ObjectToString() { }

	// RVA: 0x87E95E0 Offset: 0x87E95E0 VA: 0x87E95E0 Slot: 3
	public override string ToString() { }

	// RVA: 0x87E96A4 Offset: 0x87E96A4 VA: 0x87E96A4 Slot: 1
	protected override void Finalize() { }
}
