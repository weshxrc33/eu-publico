// Dll : IFix.Core.dll
// Namespace: IFix.Core
public interface WrappersManager // TypeDefIndex: 43944
{

	// Methods

	//  Slot: 0
	public abstract Delegate CreateDelegate(Type type, int id, object anon);

	//  Slot: 1
	public abstract AnonymousStorey CreateBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] slots, VirtualMachine virtualMachine);

	//  Slot: 2
	public abstract object CreateWrapper(int id);

	//  Slot: 3
	public abstract object InitWrapperArray(int len);
}
