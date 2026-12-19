// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
public interface IEqualityComparer<T> // TypeDefIndex: 41366
{

	// Methods

	//  Slot: 0
	public abstract bool Equals(T x, T y);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IEqualityComparer<__Il2CppFullySharedGenericType>.Equals
	*/

	//  Slot: 1
	public abstract int GetHashCode(T obj);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IEqualityComparer<__Il2CppFullySharedGenericType>.GetHashCode
	*/
}
