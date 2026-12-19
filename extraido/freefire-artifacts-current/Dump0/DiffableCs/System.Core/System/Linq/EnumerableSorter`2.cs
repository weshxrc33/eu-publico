// Dll : System.Core.dll
// Namespace: System.Linq
internal class EnumerableSorter<TElement, TKey> : EnumerableSorter<TElement> // TypeDefIndex: 43895
{

	// Fields
	internal Func<TElement, TKey> keySelector; // 0x0
	internal IComparer<TKey> comparer; // 0x0
	internal bool descending; // 0x0
	internal EnumerableSorter<TElement> next; // 0x0
	internal TKey[] keys; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending, EnumerableSorter<TElement> next) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ECF6FC Offset: 0x7ECF6FC VA: 0x7ECF6FC
	|-EnumerableSorter<KeyValuePair<object, object>, ulong>..ctor
	|
	|-RVA: 0x7ECFAB8 Offset: 0x7ECFAB8 VA: 0x7ECFAB8
	|-EnumerableSorter<KeyValuePair<uint, bool>, bool>..ctor
	|
	|-RVA: 0x7ECFE58 Offset: 0x7ECFE58 VA: 0x7ECFE58
	|-EnumerableSorter<byte, byte>..ctor
	|
	|-RVA: 0x7ED01F8 Offset: 0x7ED01F8 VA: 0x7ED01F8
	|-EnumerableSorter<object, bool>..ctor
	|
	|-RVA: 0x7ED0598 Offset: 0x7ED0598 VA: 0x7ED0598
	|-EnumerableSorter<object, DateTime>..ctor
	|
	|-RVA: 0x7ED0938 Offset: 0x7ED0938 VA: 0x7ED0938
	|-EnumerableSorter<object, int>..ctor
	|
	|-RVA: 0x7ED0CD8 Offset: 0x7ED0CD8 VA: 0x7ED0CD8
	|-EnumerableSorter<object, float>..ctor
	|
	|-RVA: 0x7ED1078 Offset: 0x7ED1078 VA: 0x7ED1078
	|-EnumerableSorter<object, uint>..ctor
	|
	|-RVA: 0x7ED1418 Offset: 0x7ED1418 VA: 0x7ED1418
	|-EnumerableSorter<object, ulong>..ctor
	|
	|-RVA: 0x7ED17B8 Offset: 0x7ED17B8 VA: 0x7ED17B8
	|-EnumerableSorter<float, float>..ctor
	|
	|-RVA: 0x7ED1B64 Offset: 0x7ED1B64 VA: 0x7ED1B64
	|-EnumerableSorter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	internal override void ComputeKeys(TElement[] elements, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ECF78C Offset: 0x7ECF78C VA: 0x7ECF78C
	|-EnumerableSorter<KeyValuePair<object, object>, ulong>.ComputeKeys
	|
	|-RVA: 0x7ECFB48 Offset: 0x7ECFB48 VA: 0x7ECFB48
	|-EnumerableSorter<KeyValuePair<uint, bool>, bool>.ComputeKeys
	|
	|-RVA: 0x7ECFEE8 Offset: 0x7ECFEE8 VA: 0x7ECFEE8
	|-EnumerableSorter<byte, byte>.ComputeKeys
	|
	|-RVA: 0x7ED0288 Offset: 0x7ED0288 VA: 0x7ED0288
	|-EnumerableSorter<object, bool>.ComputeKeys
	|
	|-RVA: 0x7ED0628 Offset: 0x7ED0628 VA: 0x7ED0628
	|-EnumerableSorter<object, DateTime>.ComputeKeys
	|
	|-RVA: 0x7ED09C8 Offset: 0x7ED09C8 VA: 0x7ED09C8
	|-EnumerableSorter<object, int>.ComputeKeys
	|
	|-RVA: 0x7ED0D68 Offset: 0x7ED0D68 VA: 0x7ED0D68
	|-EnumerableSorter<object, float>.ComputeKeys
	|
	|-RVA: 0x7ED1108 Offset: 0x7ED1108 VA: 0x7ED1108
	|-EnumerableSorter<object, uint>.ComputeKeys
	|
	|-RVA: 0x7ED14A8 Offset: 0x7ED14A8 VA: 0x7ED14A8
	|-EnumerableSorter<object, ulong>.ComputeKeys
	|
	|-RVA: 0x7ED1848 Offset: 0x7ED1848 VA: 0x7ED1848
	|-EnumerableSorter<float, float>.ComputeKeys
	|
	|-RVA: 0x7ED1C24 Offset: 0x7ED1C24 VA: 0x7ED1C24
	|-EnumerableSorter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ComputeKeys
	*/

	// RVA: -1 Offset: -1 Slot: 5
	internal override int CompareKeys(int index1, int index2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7ECF904 Offset: 0x7ECF904 VA: 0x7ECF904
	|-EnumerableSorter<KeyValuePair<object, object>, ulong>.CompareKeys
	|
	|-RVA: 0x7ECFCA4 Offset: 0x7ECFCA4 VA: 0x7ECFCA4
	|-EnumerableSorter<KeyValuePair<uint, bool>, bool>.CompareKeys
	|
	|-RVA: 0x7ED0044 Offset: 0x7ED0044 VA: 0x7ED0044
	|-EnumerableSorter<byte, byte>.CompareKeys
	|
	|-RVA: 0x7ED03E4 Offset: 0x7ED03E4 VA: 0x7ED03E4
	|-EnumerableSorter<object, bool>.CompareKeys
	|
	|-RVA: 0x7ED0784 Offset: 0x7ED0784 VA: 0x7ED0784
	|-EnumerableSorter<object, DateTime>.CompareKeys
	|
	|-RVA: 0x7ED0B24 Offset: 0x7ED0B24 VA: 0x7ED0B24
	|-EnumerableSorter<object, int>.CompareKeys
	|
	|-RVA: 0x7ED0EC4 Offset: 0x7ED0EC4 VA: 0x7ED0EC4
	|-EnumerableSorter<object, float>.CompareKeys
	|
	|-RVA: 0x7ED1264 Offset: 0x7ED1264 VA: 0x7ED1264
	|-EnumerableSorter<object, uint>.CompareKeys
	|
	|-RVA: 0x7ED1604 Offset: 0x7ED1604 VA: 0x7ED1604
	|-EnumerableSorter<object, ulong>.CompareKeys
	|
	|-RVA: 0x7ED19B0 Offset: 0x7ED19B0 VA: 0x7ED19B0
	|-EnumerableSorter<float, float>.CompareKeys
	|
	|-RVA: 0x7ED1F4C Offset: 0x7ED1F4C VA: 0x7ED1F4C
	|-EnumerableSorter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CompareKeys
	*/
}
