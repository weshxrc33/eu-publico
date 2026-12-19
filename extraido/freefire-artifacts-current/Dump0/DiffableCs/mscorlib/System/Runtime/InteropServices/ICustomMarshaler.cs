// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
public interface ICustomMarshaler // TypeDefIndex: 40837
{

	// Methods

	//  Slot: 0
	public abstract object MarshalNativeToManaged(IntPtr pNativeData);

	//  Slot: 1
	public abstract IntPtr MarshalManagedToNative(object ManagedObj);

	//  Slot: 2
	public abstract void CleanUpNativeData(IntPtr pNativeData);

	//  Slot: 3
	public abstract void CleanUpManagedData(object ManagedObj);

	//  Slot: 4
	public abstract int GetNativeDataSize();
}
