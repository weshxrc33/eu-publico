// Dll : Assembly-CSharp.dll
// Namespace: IFix
public class WrappersManagerImpl : WrappersManager // TypeDefIndex: 39813
{

	// Fields
	private VirtualMachine virtualMachine; // 0x10

	// Methods

	// RVA: 0x7792CF8 Offset: 0x7792CF8 VA: 0x7792CF8
	public void .ctor(VirtualMachine virtualMachine) { }

	// RVA: 0x7781E74 Offset: 0x7781E74 VA: 0x7781E74
	public static ILFixDynamicMethodWrapper GetPatch(int id) { }

	// RVA: 0x7781D8C Offset: 0x7781D8C VA: 0x7781D8C
	public static bool IsPatched(int id) { }

	// RVA: 0x7792D2C Offset: 0x7792D2C VA: 0x7792D2C Slot: 4
	public Delegate CreateDelegate(Type type, int id, object anon) { }

	// RVA: 0x7792E00 Offset: 0x7792E00 VA: 0x7792E00 Slot: 6
	public object CreateWrapper(int id) { }

	// RVA: 0x7792E78 Offset: 0x7792E78 VA: 0x7792E78 Slot: 7
	public object InitWrapperArray(int len) { }

	// RVA: 0x7792F18 Offset: 0x7792F18 VA: 0x7792F18 Slot: 5
	public AnonymousStorey CreateBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] slots, VirtualMachine virtualMachine) { }
}
