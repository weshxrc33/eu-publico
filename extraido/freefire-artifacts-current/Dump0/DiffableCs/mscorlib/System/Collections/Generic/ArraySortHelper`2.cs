// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
internal class ArraySortHelper<TKey, TValue> // TypeDefIndex: 41395
{

	// Fields
	private static readonly ArraySortHelper<TKey, TValue> s_defaultArraySortHelper; // 0x0

	// Properties
	public static ArraySortHelper<TKey, TValue> Default { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void Sort(TKey[] keys, TValue[] values, int index, int length, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8195E90 Offset: 0x8195E90 VA: 0x8195E90
	|-ArraySortHelper<int, object>.Sort
	|
	|-RVA: 0x8197C84 Offset: 0x8197C84 VA: 0x8197C84
	|-ArraySortHelper<uint, object>.Sort
	|
	|-RVA: 0x8199A78 Offset: 0x8199A78 VA: 0x8199A78
	|-ArraySortHelper<uint, uint>.Sort
	|
	|-RVA: 0x819B8D4 Offset: 0x819B8D4 VA: 0x819B8D4
	|-ArraySortHelper<ulong, object>.Sort
	|
	|-RVA: 0x819D6C4 Offset: 0x819D6C4 VA: 0x819D6C4
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Sort
	*/

	// RVA: -1 Offset: -1
	private static void SwapIfGreaterWithItems(TKey[] keys, TValue[] values, IComparer<TKey> comparer, int a, int b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81960E0 Offset: 0x81960E0 VA: 0x81960E0
	|-ArraySortHelper<int, object>.SwapIfGreaterWithItems
	|
	|-RVA: 0x8197ED4 Offset: 0x8197ED4 VA: 0x8197ED4
	|-ArraySortHelper<uint, object>.SwapIfGreaterWithItems
	|
	|-RVA: 0x8199CC8 Offset: 0x8199CC8 VA: 0x8199CC8
	|-ArraySortHelper<uint, uint>.SwapIfGreaterWithItems
	|
	|-RVA: 0x819BB24 Offset: 0x819BB24 VA: 0x819BB24
	|-ArraySortHelper<ulong, object>.SwapIfGreaterWithItems
	|
	|-RVA: 0x819D9A0 Offset: 0x819D9A0 VA: 0x819D9A0
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SwapIfGreaterWithItems
	*/

	// RVA: -1 Offset: -1
	private static void Swap(TKey[] keys, TValue[] values, int i, int j) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8196300 Offset: 0x8196300 VA: 0x8196300
	|-ArraySortHelper<int, object>.Swap
	|
	|-RVA: 0x81980F4 Offset: 0x81980F4 VA: 0x81980F4
	|-ArraySortHelper<uint, object>.Swap
	|
	|-RVA: 0x8199E84 Offset: 0x8199E84 VA: 0x8199E84
	|-ArraySortHelper<uint, uint>.Swap
	|
	|-RVA: 0x819BD44 Offset: 0x819BD44 VA: 0x819BD44
	|-ArraySortHelper<ulong, object>.Swap
	|
	|-RVA: 0x819E11C Offset: 0x819E11C VA: 0x819E11C
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Swap
	*/

	// RVA: -1 Offset: -1
	internal static void IntrospectiveSort(TKey[] keys, TValue[] values, int left, int length, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81963CC Offset: 0x81963CC VA: 0x81963CC
	|-ArraySortHelper<int, object>.IntrospectiveSort
	|
	|-RVA: 0x81981C0 Offset: 0x81981C0 VA: 0x81981C0
	|-ArraySortHelper<uint, object>.IntrospectiveSort
	|
	|-RVA: 0x8199EFC Offset: 0x8199EFC VA: 0x8199EFC
	|-ArraySortHelper<uint, uint>.IntrospectiveSort
	|
	|-RVA: 0x819BE10 Offset: 0x819BE10 VA: 0x819BE10
	|-ArraySortHelper<ulong, object>.IntrospectiveSort
	|
	|-RVA: 0x819E660 Offset: 0x819E660 VA: 0x819E660
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IntrospectiveSort
	*/

	// RVA: -1 Offset: -1
	private static void IntroSort(TKey[] keys, TValue[] values, int lo, int hi, int depthLimit, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81964F0 Offset: 0x81964F0 VA: 0x81964F0
	|-ArraySortHelper<int, object>.IntroSort
	|
	|-RVA: 0x81982E4 Offset: 0x81982E4 VA: 0x81982E4
	|-ArraySortHelper<uint, object>.IntroSort
	|
	|-RVA: 0x819A020 Offset: 0x819A020 VA: 0x819A020
	|-ArraySortHelper<uint, uint>.IntroSort
	|
	|-RVA: 0x819BF34 Offset: 0x819BF34 VA: 0x819BF34
	|-ArraySortHelper<ulong, object>.IntroSort
	|
	|-RVA: 0x819E7E0 Offset: 0x819E7E0 VA: 0x819E7E0
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.IntroSort
	*/

	// RVA: -1 Offset: -1
	private static int PickPivotAndPartition(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8196A98 Offset: 0x8196A98 VA: 0x8196A98
	|-ArraySortHelper<int, object>.PickPivotAndPartition
	|
	|-RVA: 0x819888C Offset: 0x819888C VA: 0x819888C
	|-ArraySortHelper<uint, object>.PickPivotAndPartition
	|
	|-RVA: 0x819A5C8 Offset: 0x819A5C8 VA: 0x819A5C8
	|-ArraySortHelper<uint, uint>.PickPivotAndPartition
	|
	|-RVA: 0x819C4DC Offset: 0x819C4DC VA: 0x819C4DC
	|-ArraySortHelper<ulong, object>.PickPivotAndPartition
	|
	|-RVA: 0x819F058 Offset: 0x819F058 VA: 0x819F058
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.PickPivotAndPartition
	*/

	// RVA: -1 Offset: -1
	private static void Heapsort(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81970BC Offset: 0x81970BC VA: 0x81970BC
	|-ArraySortHelper<int, object>.Heapsort
	|
	|-RVA: 0x8198EB0 Offset: 0x8198EB0 VA: 0x8198EB0
	|-ArraySortHelper<uint, object>.Heapsort
	|
	|-RVA: 0x819ACF4 Offset: 0x819ACF4 VA: 0x819ACF4
	|-ArraySortHelper<uint, uint>.Heapsort
	|
	|-RVA: 0x819CB00 Offset: 0x819CB00 VA: 0x819CB00
	|-ArraySortHelper<ulong, object>.Heapsort
	|
	|-RVA: 0x819FB88 Offset: 0x819FB88 VA: 0x819FB88
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Heapsort
	*/

	// RVA: -1 Offset: -1
	private static void DownHeap(TKey[] keys, TValue[] values, int i, int n, int lo, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x819732C Offset: 0x819732C VA: 0x819732C
	|-ArraySortHelper<int, object>.DownHeap
	|
	|-RVA: 0x8199120 Offset: 0x8199120 VA: 0x8199120
	|-ArraySortHelper<uint, object>.DownHeap
	|
	|-RVA: 0x819AFD8 Offset: 0x819AFD8 VA: 0x819AFD8
	|-ArraySortHelper<uint, uint>.DownHeap
	|
	|-RVA: 0x819CD70 Offset: 0x819CD70 VA: 0x819CD70
	|-ArraySortHelper<ulong, object>.DownHeap
	|
	|-RVA: 0x819FEFC Offset: 0x819FEFC VA: 0x819FEFC
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.DownHeap
	*/

	// RVA: -1 Offset: -1
	private static void InsertionSort(TKey[] keys, TValue[] values, int lo, int hi, IComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81976E4 Offset: 0x81976E4 VA: 0x81976E4
	|-ArraySortHelper<int, object>.InsertionSort
	|
	|-RVA: 0x81994D8 Offset: 0x81994D8 VA: 0x81994D8
	|-ArraySortHelper<uint, object>.InsertionSort
	|
	|-RVA: 0x819B354 Offset: 0x819B354 VA: 0x819B354
	|-ArraySortHelper<uint, uint>.InsertionSort
	|
	|-RVA: 0x819D124 Offset: 0x819D124 VA: 0x819D124
	|-ArraySortHelper<ulong, object>.InsertionSort
	|
	|-RVA: 0x81A0934 Offset: 0x81A0934 VA: 0x81A0934
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.InsertionSort
	*/

	// RVA: -1 Offset: -1
	public static ArraySortHelper<TKey, TValue> get_Default() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x81979A0 Offset: 0x81979A0 VA: 0x81979A0
	|-ArraySortHelper<int, object>.get_Default
	|
	|-RVA: 0x8199794 Offset: 0x8199794 VA: 0x8199794
	|-ArraySortHelper<uint, object>.get_Default
	|
	|-RVA: 0x819B5F0 Offset: 0x819B5F0 VA: 0x819B5F0
	|-ArraySortHelper<uint, uint>.get_Default
	|
	|-RVA: 0x819D3E0 Offset: 0x819D3E0 VA: 0x819D3E0
	|-ArraySortHelper<ulong, object>.get_Default
	|
	|-RVA: 0x81A1188 Offset: 0x81A1188 VA: 0x81A1188
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Default
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8197AAC Offset: 0x8197AAC VA: 0x8197AAC
	|-ArraySortHelper<int, object>..ctor
	|
	|-RVA: 0x81998A0 Offset: 0x81998A0 VA: 0x81998A0
	|-ArraySortHelper<uint, object>..ctor
	|
	|-RVA: 0x819B6FC Offset: 0x819B6FC VA: 0x819B6FC
	|-ArraySortHelper<uint, uint>..ctor
	|
	|-RVA: 0x819D4EC Offset: 0x819D4EC VA: 0x819D4EC
	|-ArraySortHelper<ulong, object>..ctor
	|
	|-RVA: 0x81A1294 Offset: 0x81A1294 VA: 0x81A1294
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8197AB4 Offset: 0x8197AB4 VA: 0x8197AB4
	|-ArraySortHelper<int, object>..cctor
	|
	|-RVA: 0x81998A8 Offset: 0x81998A8 VA: 0x81998A8
	|-ArraySortHelper<uint, object>..cctor
	|
	|-RVA: 0x819B704 Offset: 0x819B704 VA: 0x819B704
	|-ArraySortHelper<uint, uint>..cctor
	|
	|-RVA: 0x819D4F4 Offset: 0x819D4F4 VA: 0x819D4F4
	|-ArraySortHelper<ulong, object>..cctor
	|
	|-RVA: 0x81A129C Offset: 0x81A129C VA: 0x81A129C
	|-ArraySortHelper<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..cctor
	*/
}
