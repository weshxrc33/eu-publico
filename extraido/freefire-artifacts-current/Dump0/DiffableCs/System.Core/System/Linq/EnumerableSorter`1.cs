// Dll : System.Core.dll
// Namespace: System.Linq
internal abstract class EnumerableSorter<TElement> // TypeDefIndex: 43894
{

	// Methods

	//  Slot: 4
	internal abstract void ComputeKeys(TElement[] elements, int count);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-EnumerableSorter<__Il2CppFullySharedGenericType>.ComputeKeys
	*/

	//  Slot: 5
	internal abstract int CompareKeys(int index1, int index2);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-EnumerableSorter<__Il2CppFullySharedGenericType>.CompareKeys
	*/

	// RVA: -1 Offset: -1
	internal int[] Sort(TElement[] elements, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ECE220 Offset: 0x7ECE220 VA: 0x7ECE220
	|-EnumerableSorter<KeyValuePair<object, object>>.Sort
	|
	|-RVA: 0x7ECE584 Offset: 0x7ECE584 VA: 0x7ECE584
	|-EnumerableSorter<KeyValuePair<uint, bool>>.Sort
	|
	|-RVA: 0x7ECE8E8 Offset: 0x7ECE8E8 VA: 0x7ECE8E8
	|-EnumerableSorter<byte>.Sort
	|
	|-RVA: 0x7ECEC4C Offset: 0x7ECEC4C VA: 0x7ECEC4C
	|-EnumerableSorter<object>.Sort
	|
	|-RVA: 0x7ECEFB0 Offset: 0x7ECEFB0 VA: 0x7ECEFB0
	|-EnumerableSorter<float>.Sort
	|
	|-RVA: 0x7ECF314 Offset: 0x7ECF314 VA: 0x7ECF314
	|-EnumerableSorter<__Il2CppFullySharedGenericType>.Sort
	*/

	// RVA: -1 Offset: -1
	private void QuickSort(int[] map, int left, int right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ECE37C Offset: 0x7ECE37C VA: 0x7ECE37C
	|-EnumerableSorter<KeyValuePair<object, object>>.QuickSort
	|
	|-RVA: 0x7ECE6E0 Offset: 0x7ECE6E0 VA: 0x7ECE6E0
	|-EnumerableSorter<KeyValuePair<uint, bool>>.QuickSort
	|
	|-RVA: 0x7ECEA44 Offset: 0x7ECEA44 VA: 0x7ECEA44
	|-EnumerableSorter<byte>.QuickSort
	|
	|-RVA: 0x7ECEDA8 Offset: 0x7ECEDA8 VA: 0x7ECEDA8
	|-EnumerableSorter<object>.QuickSort
	|
	|-RVA: 0x7ECF10C Offset: 0x7ECF10C VA: 0x7ECF10C
	|-EnumerableSorter<float>.QuickSort
	|
	|-RVA: 0x7ECF49C Offset: 0x7ECF49C VA: 0x7ECF49C
	|-EnumerableSorter<__Il2CppFullySharedGenericType>.QuickSort
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ECE57C Offset: 0x7ECE57C VA: 0x7ECE57C
	|-EnumerableSorter<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7ECE8E0 Offset: 0x7ECE8E0 VA: 0x7ECE8E0
	|-EnumerableSorter<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x7ECEC44 Offset: 0x7ECEC44 VA: 0x7ECEC44
	|-EnumerableSorter<byte>..ctor
	|
	|-RVA: 0x7ECEFA8 Offset: 0x7ECEFA8 VA: 0x7ECEFA8
	|-EnumerableSorter<object>..ctor
	|
	|-RVA: 0x7ECF30C Offset: 0x7ECF30C VA: 0x7ECF30C
	|-EnumerableSorter<float>..ctor
	|
	|-RVA: 0x7ECF6F4 Offset: 0x7ECF6F4 VA: 0x7ECF6F4
	|-EnumerableSorter<__Il2CppFullySharedGenericType>..ctor
	*/
}
