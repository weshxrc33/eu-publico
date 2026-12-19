// Dll : System.Core.dll
// Namespace: System.Linq
internal class OrderedEnumerable<TElement, TKey> : OrderedEnumerable<TElement> // TypeDefIndex: 43893
{

	// Fields
	internal OrderedEnumerable<TElement> parent; // 0x0
	internal Func<TElement, TKey> keySelector; // 0x0
	internal IComparer<TKey> comparer; // 0x0
	internal bool descending; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84AC3E8 Offset: 0x84AC3E8 VA: 0x84AC3E8
	|-OrderedEnumerable<KeyValuePair<object, object>, ulong>..ctor
	|
	|-RVA: 0x84AC60C Offset: 0x84AC60C VA: 0x84AC60C
	|-OrderedEnumerable<KeyValuePair<uint, bool>, bool>..ctor
	|
	|-RVA: 0x84AC830 Offset: 0x84AC830 VA: 0x84AC830
	|-OrderedEnumerable<byte, byte>..ctor
	|
	|-RVA: 0x84ACA54 Offset: 0x84ACA54 VA: 0x84ACA54
	|-OrderedEnumerable<object, bool>..ctor
	|
	|-RVA: 0x84ACC78 Offset: 0x84ACC78 VA: 0x84ACC78
	|-OrderedEnumerable<object, DateTime>..ctor
	|
	|-RVA: 0x84ACE9C Offset: 0x84ACE9C VA: 0x84ACE9C
	|-OrderedEnumerable<object, int>..ctor
	|
	|-RVA: 0x84AD0C0 Offset: 0x84AD0C0 VA: 0x84AD0C0
	|-OrderedEnumerable<object, float>..ctor
	|
	|-RVA: 0x84AD2E4 Offset: 0x84AD2E4 VA: 0x84AD2E4
	|-OrderedEnumerable<object, uint>..ctor
	|
	|-RVA: 0x84AD508 Offset: 0x84AD508 VA: 0x84AD508
	|-OrderedEnumerable<object, ulong>..ctor
	|
	|-RVA: 0x84AD72C Offset: 0x84AD72C VA: 0x84AD72C
	|-OrderedEnumerable<float, float>..ctor
	|
	|-RVA: 0x84AD950 Offset: 0x84AD950 VA: 0x84AD950
	|-OrderedEnumerable<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 7
	internal override EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84AC4F8 Offset: 0x84AC4F8 VA: 0x84AC4F8
	|-OrderedEnumerable<KeyValuePair<object, object>, ulong>.GetEnumerableSorter
	|
	|-RVA: 0x84AC71C Offset: 0x84AC71C VA: 0x84AC71C
	|-OrderedEnumerable<KeyValuePair<uint, bool>, bool>.GetEnumerableSorter
	|
	|-RVA: 0x84AC940 Offset: 0x84AC940 VA: 0x84AC940
	|-OrderedEnumerable<byte, byte>.GetEnumerableSorter
	|
	|-RVA: 0x84ACB64 Offset: 0x84ACB64 VA: 0x84ACB64
	|-OrderedEnumerable<object, bool>.GetEnumerableSorter
	|
	|-RVA: 0x84ACD88 Offset: 0x84ACD88 VA: 0x84ACD88
	|-OrderedEnumerable<object, DateTime>.GetEnumerableSorter
	|
	|-RVA: 0x84ACFAC Offset: 0x84ACFAC VA: 0x84ACFAC
	|-OrderedEnumerable<object, int>.GetEnumerableSorter
	|
	|-RVA: 0x84AD1D0 Offset: 0x84AD1D0 VA: 0x84AD1D0
	|-OrderedEnumerable<object, float>.GetEnumerableSorter
	|
	|-RVA: 0x84AD3F4 Offset: 0x84AD3F4 VA: 0x84AD3F4
	|-OrderedEnumerable<object, uint>.GetEnumerableSorter
	|
	|-RVA: 0x84AD618 Offset: 0x84AD618 VA: 0x84AD618
	|-OrderedEnumerable<object, ulong>.GetEnumerableSorter
	|
	|-RVA: 0x84AD83C Offset: 0x84AD83C VA: 0x84AD83C
	|-OrderedEnumerable<float, float>.GetEnumerableSorter
	|
	|-RVA: 0x84ADAC4 Offset: 0x84ADAC4 VA: 0x84ADAC4
	|-OrderedEnumerable<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerableSorter
	*/
}
