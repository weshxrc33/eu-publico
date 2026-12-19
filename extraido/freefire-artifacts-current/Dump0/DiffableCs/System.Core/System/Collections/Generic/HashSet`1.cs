// Dll : System.Core.dll
// Namespace: System.Collections.Generic
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy]
[Serializable]
public class HashSet<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ISet<T>, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback // TypeDefIndex: 43901
{

	// Fields
	private const int Lower31BitMask = 255878147;
	private const int StackAllocThreshold = 100;
	private const int ShrinkThreshold = 3;
	private const string CapacityName = "Capacity";
	private const string ElementsName = "Elements";
	private const string ComparerName = "Comparer";
	private const string VersionName = "Version";
	private int[] _buckets; // 0x0
	private HashSet.Slot<T>[] _slots; // 0x0
	private int _count; // 0x0
	private int _lastIndex; // 0x0
	private int _freeList; // 0x0
	private IEqualityComparer<T> _comparer; // 0x0
	private int _version; // 0x0
	private SerializationInfo _siInfo; // 0x0

	// Properties
	public int Count { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }
	public IEqualityComparer<T> Comparer { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CC860 Offset: 0x80CC860 VA: 0x80CC860
	|-HashSet<byte>..ctor
	|
	|-RVA: 0x80D0E98 Offset: 0x80D0E98 VA: 0x80D0E98
	|-HashSet<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x80D57A4 Offset: 0x80D57A4 VA: 0x80D57A4
	|-HashSet<int>..ctor
	|
	|-RVA: 0x80D9DD4 Offset: 0x80D9DD4 VA: 0x80D9DD4
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x80DE404 Offset: 0x80DE404 VA: 0x80DE404
	|-HashSet<long>..ctor
	|
	|-RVA: 0x80E29B0 Offset: 0x80E29B0 VA: 0x80E29B0
	|-HashSet<object>..ctor
	|
	|-RVA: 0x80E7024 Offset: 0x80E7024 VA: 0x80E7024
	|-HashSet<ResourceID>..ctor
	|
	|-RVA: 0x80EB658 Offset: 0x80EB658 VA: 0x80EB658
	|-HashSet<float>..ctor
	|
	|-RVA: 0x80EFCB8 Offset: 0x80EFCB8 VA: 0x80EFCB8
	|-HashSet<ushort>..ctor
	|
	|-RVA: 0x80F42E4 Offset: 0x80F42E4 VA: 0x80F42E4
	|-HashSet<uint>..ctor
	|
	|-RVA: 0x80F8914 Offset: 0x80F8914 VA: 0x80F8914
	|-HashSet<ulong>..ctor
	|
	|-RVA: 0x80FCEC0 Offset: 0x80FCEC0 VA: 0x80FCEC0
	|-HashSet<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x81041C0 Offset: 0x81041C0 VA: 0x81041C0
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEqualityComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CC948 Offset: 0x80CC948 VA: 0x80CC948
	|-HashSet<byte>..ctor
	|
	|-RVA: 0x80D0F80 Offset: 0x80D0F80 VA: 0x80D0F80
	|-HashSet<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x80D588C Offset: 0x80D588C VA: 0x80D588C
	|-HashSet<int>..ctor
	|
	|-RVA: 0x80D9EBC Offset: 0x80D9EBC VA: 0x80D9EBC
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x80DE4EC Offset: 0x80DE4EC VA: 0x80DE4EC
	|-HashSet<long>..ctor
	|
	|-RVA: 0x80E2A98 Offset: 0x80E2A98 VA: 0x80E2A98
	|-HashSet<object>..ctor
	|
	|-RVA: 0x80E710C Offset: 0x80E710C VA: 0x80E710C
	|-HashSet<ResourceID>..ctor
	|
	|-RVA: 0x80EB740 Offset: 0x80EB740 VA: 0x80EB740
	|-HashSet<float>..ctor
	|
	|-RVA: 0x80EFDA0 Offset: 0x80EFDA0 VA: 0x80EFDA0
	|-HashSet<ushort>..ctor
	|
	|-RVA: 0x80F43CC Offset: 0x80F43CC VA: 0x80F43CC
	|-HashSet<uint>..ctor
	|
	|-RVA: 0x80F89FC Offset: 0x80F89FC VA: 0x80F89FC
	|-HashSet<ulong>..ctor
	|
	|-RVA: 0x80FCF9C Offset: 0x80FCF9C VA: 0x80FCF9C
	|-HashSet<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x81042A8 Offset: 0x81042A8 VA: 0x81042A8
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CC9C4 Offset: 0x80CC9C4 VA: 0x80CC9C4
	|-HashSet<byte>..ctor
	|
	|-RVA: 0x80D0FFC Offset: 0x80D0FFC VA: 0x80D0FFC
	|-HashSet<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x80D5908 Offset: 0x80D5908 VA: 0x80D5908
	|-HashSet<int>..ctor
	|
	|-RVA: 0x80D9F38 Offset: 0x80D9F38 VA: 0x80D9F38
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x80DE568 Offset: 0x80DE568 VA: 0x80DE568
	|-HashSet<long>..ctor
	|
	|-RVA: 0x80E2B14 Offset: 0x80E2B14 VA: 0x80E2B14
	|-HashSet<object>..ctor
	|
	|-RVA: 0x80E7188 Offset: 0x80E7188 VA: 0x80E7188
	|-HashSet<ResourceID>..ctor
	|
	|-RVA: 0x80EB7BC Offset: 0x80EB7BC VA: 0x80EB7BC
	|-HashSet<float>..ctor
	|
	|-RVA: 0x80EFE1C Offset: 0x80EFE1C VA: 0x80EFE1C
	|-HashSet<ushort>..ctor
	|
	|-RVA: 0x80F4448 Offset: 0x80F4448 VA: 0x80F4448
	|-HashSet<uint>..ctor
	|
	|-RVA: 0x80F8A78 Offset: 0x80F8A78 VA: 0x80F8A78
	|-HashSet<ulong>..ctor
	|
	|-RVA: 0x80FD048 Offset: 0x80FD048 VA: 0x80FD048
	|-HashSet<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x8104324 Offset: 0x8104324 VA: 0x8104324
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(IEnumerable<T> collection, IEqualityComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CCA3C Offset: 0x80CCA3C VA: 0x80CCA3C
	|-HashSet<byte>..ctor
	|
	|-RVA: 0x80D1074 Offset: 0x80D1074 VA: 0x80D1074
	|-HashSet<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x80D5980 Offset: 0x80D5980 VA: 0x80D5980
	|-HashSet<int>..ctor
	|
	|-RVA: 0x80D9FB0 Offset: 0x80D9FB0 VA: 0x80D9FB0
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x80DE5E0 Offset: 0x80DE5E0 VA: 0x80DE5E0
	|-HashSet<long>..ctor
	|
	|-RVA: 0x80E2B8C Offset: 0x80E2B8C VA: 0x80E2B8C
	|-HashSet<object>..ctor
	|
	|-RVA: 0x80E7200 Offset: 0x80E7200 VA: 0x80E7200
	|-HashSet<ResourceID>..ctor
	|
	|-RVA: 0x80EB834 Offset: 0x80EB834 VA: 0x80EB834
	|-HashSet<float>..ctor
	|
	|-RVA: 0x80EFE94 Offset: 0x80EFE94 VA: 0x80EFE94
	|-HashSet<ushort>..ctor
	|
	|-RVA: 0x80F44C0 Offset: 0x80F44C0 VA: 0x80F44C0
	|-HashSet<uint>..ctor
	|
	|-RVA: 0x80F8AF0 Offset: 0x80F8AF0 VA: 0x80F8AF0
	|-HashSet<ulong>..ctor
	|
	|-RVA: 0x80FD12C Offset: 0x80FD12C VA: 0x80FD12C
	|-HashSet<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x810439C Offset: 0x810439C VA: 0x810439C
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CCDEC Offset: 0x80CCDEC VA: 0x80CCDEC
	|-HashSet<byte>..ctor
	|
	|-RVA: 0x80D1424 Offset: 0x80D1424 VA: 0x80D1424
	|-HashSet<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x80D5D30 Offset: 0x80D5D30 VA: 0x80D5D30
	|-HashSet<int>..ctor
	|
	|-RVA: 0x80DA360 Offset: 0x80DA360 VA: 0x80DA360
	|-HashSet<Int32Enum>..ctor
	|
	|-RVA: 0x80DE990 Offset: 0x80DE990 VA: 0x80DE990
	|-HashSet<long>..ctor
	|
	|-RVA: 0x80E2F3C Offset: 0x80E2F3C VA: 0x80E2F3C
	|-HashSet<object>..ctor
	|
	|-RVA: 0x80E75B0 Offset: 0x80E75B0 VA: 0x80E75B0
	|-HashSet<ResourceID>..ctor
	|
	|-RVA: 0x80EBBE4 Offset: 0x80EBBE4 VA: 0x80EBBE4
	|-HashSet<float>..ctor
	|
	|-RVA: 0x80F0244 Offset: 0x80F0244 VA: 0x80F0244
	|-HashSet<ushort>..ctor
	|
	|-RVA: 0x80F4870 Offset: 0x80F4870 VA: 0x80F4870
	|-HashSet<uint>..ctor
	|
	|-RVA: 0x80F8EA0 Offset: 0x80F8EA0 VA: 0x80F8EA0
	|-HashSet<ulong>..ctor
	|
	|-RVA: 0x80FD5B4 Offset: 0x80FD5B4 VA: 0x80FD5B4
	|-HashSet<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x810474C Offset: 0x810474C VA: 0x810474C
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>..ctor
	*/

	// RVA: -1 Offset: -1
	private void CopyFrom(HashSet<T> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CCE20 Offset: 0x80CCE20 VA: 0x80CCE20
	|-HashSet<byte>.CopyFrom
	|
	|-RVA: 0x80D1458 Offset: 0x80D1458 VA: 0x80D1458
	|-HashSet<HMGPJFPFGNN>.CopyFrom
	|
	|-RVA: 0x80D5D64 Offset: 0x80D5D64 VA: 0x80D5D64
	|-HashSet<int>.CopyFrom
	|
	|-RVA: 0x80DA394 Offset: 0x80DA394 VA: 0x80DA394
	|-HashSet<Int32Enum>.CopyFrom
	|
	|-RVA: 0x80DE9C4 Offset: 0x80DE9C4 VA: 0x80DE9C4
	|-HashSet<long>.CopyFrom
	|
	|-RVA: 0x80E2F70 Offset: 0x80E2F70 VA: 0x80E2F70
	|-HashSet<object>.CopyFrom
	|
	|-RVA: 0x80E75E4 Offset: 0x80E75E4 VA: 0x80E75E4
	|-HashSet<ResourceID>.CopyFrom
	|
	|-RVA: 0x80EBC18 Offset: 0x80EBC18 VA: 0x80EBC18
	|-HashSet<float>.CopyFrom
	|
	|-RVA: 0x80F0278 Offset: 0x80F0278 VA: 0x80F0278
	|-HashSet<ushort>.CopyFrom
	|
	|-RVA: 0x80F48A4 Offset: 0x80F48A4 VA: 0x80F48A4
	|-HashSet<uint>.CopyFrom
	|
	|-RVA: 0x80F8ED4 Offset: 0x80F8ED4 VA: 0x80F8ED4
	|-HashSet<ulong>.CopyFrom
	|
	|-RVA: 0x80FD5E8 Offset: 0x80FD5E8 VA: 0x80FD5E8
	|-HashSet<__Il2CppFullySharedGenericType>.CopyFrom
	|
	|-RVA: 0x8104780 Offset: 0x8104780 VA: 0x8104780
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.CopyFrom
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.Generic.ICollection<T>.Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD194 Offset: 0x80CD194 VA: 0x80CD194
	|-HashSet<byte>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80D17A4 Offset: 0x80D17A4 VA: 0x80D17A4
	|-HashSet<HMGPJFPFGNN>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80D60D8 Offset: 0x80D60D8 VA: 0x80D60D8
	|-HashSet<int>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80DA708 Offset: 0x80DA708 VA: 0x80DA708
	|-HashSet<Int32Enum>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80DED24 Offset: 0x80DED24 VA: 0x80DED24
	|-HashSet<long>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80E3298 Offset: 0x80E3298 VA: 0x80E3298
	|-HashSet<object>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80E7958 Offset: 0x80E7958 VA: 0x80E7958
	|-HashSet<ResourceID>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80EBF84 Offset: 0x80EBF84 VA: 0x80EBF84
	|-HashSet<float>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80F05EC Offset: 0x80F05EC VA: 0x80F05EC
	|-HashSet<ushort>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80F4C18 Offset: 0x80F4C18 VA: 0x80F4C18
	|-HashSet<uint>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80F9234 Offset: 0x80F9234 VA: 0x80F9234
	|-HashSet<ulong>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x80FDAE8 Offset: 0x80FDAE8 VA: 0x80FDAE8
	|-HashSet<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x8104ABC Offset: 0x8104ABC VA: 0x8104ABC
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.ICollection<T>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD1DC Offset: 0x80CD1DC VA: 0x80CD1DC
	|-HashSet<byte>.Clear
	|
	|-RVA: 0x80D1804 Offset: 0x80D1804 VA: 0x80D1804
	|-HashSet<HMGPJFPFGNN>.Clear
	|
	|-RVA: 0x80D6120 Offset: 0x80D6120 VA: 0x80D6120
	|-HashSet<int>.Clear
	|
	|-RVA: 0x80DA750 Offset: 0x80DA750 VA: 0x80DA750
	|-HashSet<Int32Enum>.Clear
	|
	|-RVA: 0x80DED6C Offset: 0x80DED6C VA: 0x80DED6C
	|-HashSet<long>.Clear
	|
	|-RVA: 0x80E32E0 Offset: 0x80E32E0 VA: 0x80E32E0
	|-HashSet<object>.Clear
	|
	|-RVA: 0x80E79A0 Offset: 0x80E79A0 VA: 0x80E79A0
	|-HashSet<ResourceID>.Clear
	|
	|-RVA: 0x80EBFD4 Offset: 0x80EBFD4 VA: 0x80EBFD4
	|-HashSet<float>.Clear
	|
	|-RVA: 0x80F0634 Offset: 0x80F0634 VA: 0x80F0634
	|-HashSet<ushort>.Clear
	|
	|-RVA: 0x80F4C60 Offset: 0x80F4C60 VA: 0x80F4C60
	|-HashSet<uint>.Clear
	|
	|-RVA: 0x80F927C Offset: 0x80F927C VA: 0x80F927C
	|-HashSet<ulong>.Clear
	|
	|-RVA: 0x80FDC88 Offset: 0x80FDC88 VA: 0x80FDC88
	|-HashSet<__Il2CppFullySharedGenericType>.Clear
	|
	|-RVA: 0x8104B14 Offset: 0x8104B14 VA: 0x8104B14
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD248 Offset: 0x80CD248 VA: 0x80CD248
	|-HashSet<byte>.Contains
	|
	|-RVA: 0x80D1870 Offset: 0x80D1870 VA: 0x80D1870
	|-HashSet<HMGPJFPFGNN>.Contains
	|
	|-RVA: 0x80D618C Offset: 0x80D618C VA: 0x80D618C
	|-HashSet<int>.Contains
	|
	|-RVA: 0x80DA7BC Offset: 0x80DA7BC VA: 0x80DA7BC
	|-HashSet<Int32Enum>.Contains
	|
	|-RVA: 0x80DEDD8 Offset: 0x80DEDD8 VA: 0x80DEDD8
	|-HashSet<long>.Contains
	|
	|-RVA: 0x80E334C Offset: 0x80E334C VA: 0x80E334C
	|-HashSet<object>.Contains
	|
	|-RVA: 0x80E7A0C Offset: 0x80E7A0C VA: 0x80E7A0C
	|-HashSet<ResourceID>.Contains
	|
	|-RVA: 0x80EC040 Offset: 0x80EC040 VA: 0x80EC040
	|-HashSet<float>.Contains
	|
	|-RVA: 0x80F06A0 Offset: 0x80F06A0 VA: 0x80F06A0
	|-HashSet<ushort>.Contains
	|
	|-RVA: 0x80F4CCC Offset: 0x80F4CCC VA: 0x80F4CCC
	|-HashSet<uint>.Contains
	|
	|-RVA: 0x80F92E8 Offset: 0x80F92E8 VA: 0x80F92E8
	|-HashSet<ulong>.Contains
	|
	|-RVA: 0x80FDCF4 Offset: 0x80FDCF4 VA: 0x80FDCF4
	|-HashSet<__Il2CppFullySharedGenericType>.Contains
	|
	|-RVA: 0x8104B80 Offset: 0x8104B80 VA: 0x8104B80
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD480 Offset: 0x80CD480 VA: 0x80CD480
	|-HashSet<byte>.CopyTo
	|
	|-RVA: 0x80D1AFC Offset: 0x80D1AFC VA: 0x80D1AFC
	|-HashSet<HMGPJFPFGNN>.CopyTo
	|
	|-RVA: 0x80D63C4 Offset: 0x80D63C4 VA: 0x80D63C4
	|-HashSet<int>.CopyTo
	|
	|-RVA: 0x80DA9F4 Offset: 0x80DA9F4 VA: 0x80DA9F4
	|-HashSet<Int32Enum>.CopyTo
	|
	|-RVA: 0x80DF000 Offset: 0x80DF000 VA: 0x80DF000
	|-HashSet<long>.CopyTo
	|
	|-RVA: 0x80E3574 Offset: 0x80E3574 VA: 0x80E3574
	|-HashSet<object>.CopyTo
	|
	|-RVA: 0x80E7C4C Offset: 0x80E7C4C VA: 0x80E7C4C
	|-HashSet<ResourceID>.CopyTo
	|
	|-RVA: 0x80EC298 Offset: 0x80EC298 VA: 0x80EC298
	|-HashSet<float>.CopyTo
	|
	|-RVA: 0x80F08D8 Offset: 0x80F08D8 VA: 0x80F08D8
	|-HashSet<ushort>.CopyTo
	|
	|-RVA: 0x80F4F04 Offset: 0x80F4F04 VA: 0x80F4F04
	|-HashSet<uint>.CopyTo
	|
	|-RVA: 0x80F9510 Offset: 0x80F9510 VA: 0x80F9510
	|-HashSet<ulong>.CopyTo
	|
	|-RVA: 0x80FE214 Offset: 0x80FE214 VA: 0x80FE214
	|-HashSet<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x8104DC4 Offset: 0x8104DC4 VA: 0x8104DC4
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD4E0 Offset: 0x80CD4E0 VA: 0x80CD4E0
	|-HashSet<byte>.Remove
	|
	|-RVA: 0x80D1B5C Offset: 0x80D1B5C VA: 0x80D1B5C
	|-HashSet<HMGPJFPFGNN>.Remove
	|
	|-RVA: 0x80D6424 Offset: 0x80D6424 VA: 0x80D6424
	|-HashSet<int>.Remove
	|
	|-RVA: 0x80DAA54 Offset: 0x80DAA54 VA: 0x80DAA54
	|-HashSet<Int32Enum>.Remove
	|
	|-RVA: 0x80DF060 Offset: 0x80DF060 VA: 0x80DF060
	|-HashSet<long>.Remove
	|
	|-RVA: 0x80E35D4 Offset: 0x80E35D4 VA: 0x80E35D4
	|-HashSet<object>.Remove
	|
	|-RVA: 0x80E7CAC Offset: 0x80E7CAC VA: 0x80E7CAC
	|-HashSet<ResourceID>.Remove
	|
	|-RVA: 0x80EC2F8 Offset: 0x80EC2F8 VA: 0x80EC2F8
	|-HashSet<float>.Remove
	|
	|-RVA: 0x80F0938 Offset: 0x80F0938 VA: 0x80F0938
	|-HashSet<ushort>.Remove
	|
	|-RVA: 0x80F4F64 Offset: 0x80F4F64 VA: 0x80F4F64
	|-HashSet<uint>.Remove
	|
	|-RVA: 0x80F9570 Offset: 0x80F9570 VA: 0x80F9570
	|-HashSet<ulong>.Remove
	|
	|-RVA: 0x80FE2B8 Offset: 0x80FE2B8 VA: 0x80FE2B8
	|-HashSet<__Il2CppFullySharedGenericType>.Remove
	|
	|-RVA: 0x8104E24 Offset: 0x8104E24 VA: 0x8104E24
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD7EC Offset: 0x80CD7EC VA: 0x80CD7EC
	|-HashSet<byte>.get_Count
	|
	|-RVA: 0x80D1EBC Offset: 0x80D1EBC VA: 0x80D1EBC
	|-HashSet<HMGPJFPFGNN>.get_Count
	|
	|-RVA: 0x80D6730 Offset: 0x80D6730 VA: 0x80D6730
	|-HashSet<int>.get_Count
	|
	|-RVA: 0x80DAD60 Offset: 0x80DAD60 VA: 0x80DAD60
	|-HashSet<Int32Enum>.get_Count
	|
	|-RVA: 0x80DF360 Offset: 0x80DF360 VA: 0x80DF360
	|-HashSet<long>.get_Count
	|
	|-RVA: 0x80E38D8 Offset: 0x80E38D8 VA: 0x80E38D8
	|-HashSet<object>.get_Count
	|
	|-RVA: 0x80E7FC0 Offset: 0x80E7FC0 VA: 0x80E7FC0
	|-HashSet<ResourceID>.get_Count
	|
	|-RVA: 0x80EC5EC Offset: 0x80EC5EC VA: 0x80EC5EC
	|-HashSet<float>.get_Count
	|
	|-RVA: 0x80F0C44 Offset: 0x80F0C44 VA: 0x80F0C44
	|-HashSet<ushort>.get_Count
	|
	|-RVA: 0x80F5270 Offset: 0x80F5270 VA: 0x80F5270
	|-HashSet<uint>.get_Count
	|
	|-RVA: 0x80F9870 Offset: 0x80F9870 VA: 0x80F9870
	|-HashSet<ulong>.get_Count
	|
	|-RVA: 0x80FEAA8 Offset: 0x80FEAA8 VA: 0x80FEAA8
	|-HashSet<__Il2CppFullySharedGenericType>.get_Count
	|
	|-RVA: 0x810511C Offset: 0x810511C VA: 0x810511C
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD7F4 Offset: 0x80CD7F4 VA: 0x80CD7F4
	|-HashSet<byte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80D1EC4 Offset: 0x80D1EC4 VA: 0x80D1EC4
	|-HashSet<HMGPJFPFGNN>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80D6738 Offset: 0x80D6738 VA: 0x80D6738
	|-HashSet<int>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80DAD68 Offset: 0x80DAD68 VA: 0x80DAD68
	|-HashSet<Int32Enum>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80DF368 Offset: 0x80DF368 VA: 0x80DF368
	|-HashSet<long>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80E38E0 Offset: 0x80E38E0 VA: 0x80E38E0
	|-HashSet<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80E7FC8 Offset: 0x80E7FC8 VA: 0x80E7FC8
	|-HashSet<ResourceID>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80EC5F4 Offset: 0x80EC5F4 VA: 0x80EC5F4
	|-HashSet<float>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80F0C4C Offset: 0x80F0C4C VA: 0x80F0C4C
	|-HashSet<ushort>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80F5278 Offset: 0x80F5278 VA: 0x80F5278
	|-HashSet<uint>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80F9878 Offset: 0x80F9878 VA: 0x80F9878
	|-HashSet<ulong>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x80FEAB0 Offset: 0x80FEAB0 VA: 0x80FEAB0
	|-HashSet<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8105124 Offset: 0x8105124 VA: 0x8105124
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1
	public HashSet.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD7FC Offset: 0x80CD7FC VA: 0x80CD7FC
	|-HashSet<byte>.GetEnumerator
	|
	|-RVA: 0x80D1ECC Offset: 0x80D1ECC VA: 0x80D1ECC
	|-HashSet<HMGPJFPFGNN>.GetEnumerator
	|
	|-RVA: 0x80D6740 Offset: 0x80D6740 VA: 0x80D6740
	|-HashSet<int>.GetEnumerator
	|
	|-RVA: 0x80DAD70 Offset: 0x80DAD70 VA: 0x80DAD70
	|-HashSet<Int32Enum>.GetEnumerator
	|
	|-RVA: 0x80DF370 Offset: 0x80DF370 VA: 0x80DF370
	|-HashSet<long>.GetEnumerator
	|
	|-RVA: 0x80E38E8 Offset: 0x80E38E8 VA: 0x80E38E8
	|-HashSet<object>.GetEnumerator
	|
	|-RVA: 0x80E7FD0 Offset: 0x80E7FD0 VA: 0x80E7FD0
	|-HashSet<ResourceID>.GetEnumerator
	|
	|-RVA: 0x80EC5FC Offset: 0x80EC5FC VA: 0x80EC5FC
	|-HashSet<float>.GetEnumerator
	|
	|-RVA: 0x80F0C54 Offset: 0x80F0C54 VA: 0x80F0C54
	|-HashSet<ushort>.GetEnumerator
	|
	|-RVA: 0x80F5280 Offset: 0x80F5280 VA: 0x80F5280
	|-HashSet<uint>.GetEnumerator
	|
	|-RVA: 0x80F9880 Offset: 0x80F9880 VA: 0x80F9880
	|-HashSet<ulong>.GetEnumerator
	|
	|-RVA: 0x80FEAB8 Offset: 0x80FEAB8 VA: 0x80FEAB8
	|-HashSet<__Il2CppFullySharedGenericType>.GetEnumerator
	|
	|-RVA: 0x810512C Offset: 0x810512C VA: 0x810512C
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD848 Offset: 0x80CD848 VA: 0x80CD848
	|-HashSet<byte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80D1F1C Offset: 0x80D1F1C VA: 0x80D1F1C
	|-HashSet<HMGPJFPFGNN>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80D678C Offset: 0x80D678C VA: 0x80D678C
	|-HashSet<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80DADBC Offset: 0x80DADBC VA: 0x80DADBC
	|-HashSet<Int32Enum>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80DF3BC Offset: 0x80DF3BC VA: 0x80DF3BC
	|-HashSet<long>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80E3934 Offset: 0x80E3934 VA: 0x80E3934
	|-HashSet<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80E801C Offset: 0x80E801C VA: 0x80E801C
	|-HashSet<ResourceID>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80EC648 Offset: 0x80EC648 VA: 0x80EC648
	|-HashSet<float>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80F0CA0 Offset: 0x80F0CA0 VA: 0x80F0CA0
	|-HashSet<ushort>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80F52CC Offset: 0x80F52CC VA: 0x80F52CC
	|-HashSet<uint>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80F98CC Offset: 0x80F98CC VA: 0x80F98CC
	|-HashSet<ulong>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x80FEBA0 Offset: 0x80FEBA0 VA: 0x80FEBA0
	|-HashSet<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8105178 Offset: 0x8105178 VA: 0x8105178
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD8D8 Offset: 0x80CD8D8 VA: 0x80CD8D8
	|-HashSet<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80D1FB0 Offset: 0x80D1FB0 VA: 0x80D1FB0
	|-HashSet<HMGPJFPFGNN>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80D681C Offset: 0x80D681C VA: 0x80D681C
	|-HashSet<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80DAE4C Offset: 0x80DAE4C VA: 0x80DAE4C
	|-HashSet<Int32Enum>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80DF44C Offset: 0x80DF44C VA: 0x80DF44C
	|-HashSet<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80E39C4 Offset: 0x80E39C4 VA: 0x80E39C4
	|-HashSet<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80E80AC Offset: 0x80E80AC VA: 0x80E80AC
	|-HashSet<ResourceID>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80EC6D8 Offset: 0x80EC6D8 VA: 0x80EC6D8
	|-HashSet<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80F0D30 Offset: 0x80F0D30 VA: 0x80F0D30
	|-HashSet<ushort>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80F535C Offset: 0x80F535C VA: 0x80F535C
	|-HashSet<uint>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80F995C Offset: 0x80F995C VA: 0x80F995C
	|-HashSet<ulong>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x80FEC90 Offset: 0x80FEC90 VA: 0x80FEC90
	|-HashSet<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8105200 Offset: 0x8105200 VA: 0x8105200
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CD968 Offset: 0x80CD968 VA: 0x80CD968
	|-HashSet<byte>.GetObjectData
	|
	|-RVA: 0x80D2044 Offset: 0x80D2044 VA: 0x80D2044
	|-HashSet<HMGPJFPFGNN>.GetObjectData
	|
	|-RVA: 0x80D68AC Offset: 0x80D68AC VA: 0x80D68AC
	|-HashSet<int>.GetObjectData
	|
	|-RVA: 0x80DAEDC Offset: 0x80DAEDC VA: 0x80DAEDC
	|-HashSet<Int32Enum>.GetObjectData
	|
	|-RVA: 0x80DF4DC Offset: 0x80DF4DC VA: 0x80DF4DC
	|-HashSet<long>.GetObjectData
	|
	|-RVA: 0x80E3A54 Offset: 0x80E3A54 VA: 0x80E3A54
	|-HashSet<object>.GetObjectData
	|
	|-RVA: 0x80E813C Offset: 0x80E813C VA: 0x80E813C
	|-HashSet<ResourceID>.GetObjectData
	|
	|-RVA: 0x80EC768 Offset: 0x80EC768 VA: 0x80EC768
	|-HashSet<float>.GetObjectData
	|
	|-RVA: 0x80F0DC0 Offset: 0x80F0DC0 VA: 0x80F0DC0
	|-HashSet<ushort>.GetObjectData
	|
	|-RVA: 0x80F53EC Offset: 0x80F53EC VA: 0x80F53EC
	|-HashSet<uint>.GetObjectData
	|
	|-RVA: 0x80F99EC Offset: 0x80F99EC VA: 0x80F99EC
	|-HashSet<ulong>.GetObjectData
	|
	|-RVA: 0x80FED80 Offset: 0x80FED80 VA: 0x80FED80
	|-HashSet<__Il2CppFullySharedGenericType>.GetObjectData
	|
	|-RVA: 0x8105288 Offset: 0x8105288 VA: 0x8105288
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.GetObjectData
	*/

	// RVA: -1 Offset: -1 Slot: 17
	public virtual void OnDeserialization(object sender) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CDC08 Offset: 0x80CDC08 VA: 0x80CDC08
	|-HashSet<byte>.OnDeserialization
	|
	|-RVA: 0x80D22E4 Offset: 0x80D22E4 VA: 0x80D22E4
	|-HashSet<HMGPJFPFGNN>.OnDeserialization
	|
	|-RVA: 0x80D6B4C Offset: 0x80D6B4C VA: 0x80D6B4C
	|-HashSet<int>.OnDeserialization
	|
	|-RVA: 0x80DB17C Offset: 0x80DB17C VA: 0x80DB17C
	|-HashSet<Int32Enum>.OnDeserialization
	|
	|-RVA: 0x80DF77C Offset: 0x80DF77C VA: 0x80DF77C
	|-HashSet<long>.OnDeserialization
	|
	|-RVA: 0x80E3CF4 Offset: 0x80E3CF4 VA: 0x80E3CF4
	|-HashSet<object>.OnDeserialization
	|
	|-RVA: 0x80E83DC Offset: 0x80E83DC VA: 0x80E83DC
	|-HashSet<ResourceID>.OnDeserialization
	|
	|-RVA: 0x80ECA08 Offset: 0x80ECA08 VA: 0x80ECA08
	|-HashSet<float>.OnDeserialization
	|
	|-RVA: 0x80F1060 Offset: 0x80F1060 VA: 0x80F1060
	|-HashSet<ushort>.OnDeserialization
	|
	|-RVA: 0x80F568C Offset: 0x80F568C VA: 0x80F568C
	|-HashSet<uint>.OnDeserialization
	|
	|-RVA: 0x80F9C8C Offset: 0x80F9C8C VA: 0x80F9C8C
	|-HashSet<ulong>.OnDeserialization
	|
	|-RVA: 0x80FF024 Offset: 0x80FF024 VA: 0x80FF024
	|-HashSet<__Il2CppFullySharedGenericType>.OnDeserialization
	|
	|-RVA: 0x8105528 Offset: 0x8105528 VA: 0x8105528
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.OnDeserialization
	*/

	// RVA: -1 Offset: -1 Slot: 18
	public bool Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CE0C0 Offset: 0x80CE0C0 VA: 0x80CE0C0
	|-HashSet<byte>.Add
	|
	|-RVA: 0x80D27C8 Offset: 0x80D27C8 VA: 0x80D27C8
	|-HashSet<HMGPJFPFGNN>.Add
	|
	|-RVA: 0x80D7004 Offset: 0x80D7004 VA: 0x80D7004
	|-HashSet<int>.Add
	|
	|-RVA: 0x80DB634 Offset: 0x80DB634 VA: 0x80DB634
	|-HashSet<Int32Enum>.Add
	|
	|-RVA: 0x80DFC34 Offset: 0x80DFC34 VA: 0x80DFC34
	|-HashSet<long>.Add
	|
	|-RVA: 0x80E41AC Offset: 0x80E41AC VA: 0x80E41AC
	|-HashSet<object>.Add
	|
	|-RVA: 0x80E8894 Offset: 0x80E8894 VA: 0x80E8894
	|-HashSet<ResourceID>.Add
	|
	|-RVA: 0x80ECECC Offset: 0x80ECECC VA: 0x80ECECC
	|-HashSet<float>.Add
	|
	|-RVA: 0x80F1518 Offset: 0x80F1518 VA: 0x80F1518
	|-HashSet<ushort>.Add
	|
	|-RVA: 0x80F5B44 Offset: 0x80F5B44 VA: 0x80F5B44
	|-HashSet<uint>.Add
	|
	|-RVA: 0x80FA144 Offset: 0x80FA144 VA: 0x80FA144
	|-HashSet<ulong>.Add
	|
	|-RVA: 0x80FF5D8 Offset: 0x80FF5D8 VA: 0x80FF5D8
	|-HashSet<__Il2CppFullySharedGenericType>.Add
	|
	|-RVA: 0x81059E8 Offset: 0x81059E8 VA: 0x81059E8
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public void UnionWith(IEnumerable<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CE108 Offset: 0x80CE108 VA: 0x80CE108
	|-HashSet<byte>.UnionWith
	|
	|-RVA: 0x80D2828 Offset: 0x80D2828 VA: 0x80D2828
	|-HashSet<HMGPJFPFGNN>.UnionWith
	|
	|-RVA: 0x80D704C Offset: 0x80D704C VA: 0x80D704C
	|-HashSet<int>.UnionWith
	|
	|-RVA: 0x80DB67C Offset: 0x80DB67C VA: 0x80DB67C
	|-HashSet<Int32Enum>.UnionWith
	|
	|-RVA: 0x80DFC7C Offset: 0x80DFC7C VA: 0x80DFC7C
	|-HashSet<long>.UnionWith
	|
	|-RVA: 0x80E41F4 Offset: 0x80E41F4 VA: 0x80E41F4
	|-HashSet<object>.UnionWith
	|
	|-RVA: 0x80E88DC Offset: 0x80E88DC VA: 0x80E88DC
	|-HashSet<ResourceID>.UnionWith
	|
	|-RVA: 0x80ECF1C Offset: 0x80ECF1C VA: 0x80ECF1C
	|-HashSet<float>.UnionWith
	|
	|-RVA: 0x80F1560 Offset: 0x80F1560 VA: 0x80F1560
	|-HashSet<ushort>.UnionWith
	|
	|-RVA: 0x80F5B8C Offset: 0x80F5B8C VA: 0x80F5B8C
	|-HashSet<uint>.UnionWith
	|
	|-RVA: 0x80FA18C Offset: 0x80FA18C VA: 0x80FA18C
	|-HashSet<ulong>.UnionWith
	|
	|-RVA: 0x80FF77C Offset: 0x80FF77C VA: 0x80FF77C
	|-HashSet<__Il2CppFullySharedGenericType>.UnionWith
	|
	|-RVA: 0x8105A40 Offset: 0x8105A40 VA: 0x8105A40
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.UnionWith
	*/

	// RVA: -1 Offset: -1 Slot: 20
	public void IntersectWith(IEnumerable<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CE4A0 Offset: 0x80CE4A0 VA: 0x80CE4A0
	|-HashSet<byte>.IntersectWith
	|
	|-RVA: 0x80D2BE0 Offset: 0x80D2BE0 VA: 0x80D2BE0
	|-HashSet<HMGPJFPFGNN>.IntersectWith
	|
	|-RVA: 0x80D73E4 Offset: 0x80D73E4 VA: 0x80D73E4
	|-HashSet<int>.IntersectWith
	|
	|-RVA: 0x80DBA14 Offset: 0x80DBA14 VA: 0x80DBA14
	|-HashSet<Int32Enum>.IntersectWith
	|
	|-RVA: 0x80E0014 Offset: 0x80E0014 VA: 0x80E0014
	|-HashSet<long>.IntersectWith
	|
	|-RVA: 0x80E458C Offset: 0x80E458C VA: 0x80E458C
	|-HashSet<object>.IntersectWith
	|
	|-RVA: 0x80E8C74 Offset: 0x80E8C74 VA: 0x80E8C74
	|-HashSet<ResourceID>.IntersectWith
	|
	|-RVA: 0x80ED2BC Offset: 0x80ED2BC VA: 0x80ED2BC
	|-HashSet<float>.IntersectWith
	|
	|-RVA: 0x80F18F8 Offset: 0x80F18F8 VA: 0x80F18F8
	|-HashSet<ushort>.IntersectWith
	|
	|-RVA: 0x80F5F24 Offset: 0x80F5F24 VA: 0x80F5F24
	|-HashSet<uint>.IntersectWith
	|
	|-RVA: 0x80FA524 Offset: 0x80FA524 VA: 0x80FA524
	|-HashSet<ulong>.IntersectWith
	|
	|-RVA: 0x80FFC4C Offset: 0x80FFC4C VA: 0x80FFC4C
	|-HashSet<__Il2CppFullySharedGenericType>.IntersectWith
	|
	|-RVA: 0x8105DE0 Offset: 0x8105DE0 VA: 0x8105DE0
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.IntersectWith
	*/

	// RVA: -1 Offset: -1 Slot: 21
	public bool SetEquals(IEnumerable<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CE7DC Offset: 0x80CE7DC VA: 0x80CE7DC
	|-HashSet<byte>.SetEquals
	|
	|-RVA: 0x80D2F1C Offset: 0x80D2F1C VA: 0x80D2F1C
	|-HashSet<HMGPJFPFGNN>.SetEquals
	|
	|-RVA: 0x80D7720 Offset: 0x80D7720 VA: 0x80D7720
	|-HashSet<int>.SetEquals
	|
	|-RVA: 0x80DBD50 Offset: 0x80DBD50 VA: 0x80DBD50
	|-HashSet<Int32Enum>.SetEquals
	|
	|-RVA: 0x80E0350 Offset: 0x80E0350 VA: 0x80E0350
	|-HashSet<long>.SetEquals
	|
	|-RVA: 0x80E48C8 Offset: 0x80E48C8 VA: 0x80E48C8
	|-HashSet<object>.SetEquals
	|
	|-RVA: 0x80E8FB0 Offset: 0x80E8FB0 VA: 0x80E8FB0
	|-HashSet<ResourceID>.SetEquals
	|
	|-RVA: 0x80ED5F8 Offset: 0x80ED5F8 VA: 0x80ED5F8
	|-HashSet<float>.SetEquals
	|
	|-RVA: 0x80F1C34 Offset: 0x80F1C34 VA: 0x80F1C34
	|-HashSet<ushort>.SetEquals
	|
	|-RVA: 0x80F6260 Offset: 0x80F6260 VA: 0x80F6260
	|-HashSet<uint>.SetEquals
	|
	|-RVA: 0x80FA860 Offset: 0x80FA860 VA: 0x80FA860
	|-HashSet<ulong>.SetEquals
	|
	|-RVA: 0x80FFFFC Offset: 0x80FFFFC VA: 0x80FFFFC
	|-HashSet<__Il2CppFullySharedGenericType>.SetEquals
	|
	|-RVA: 0x810611C Offset: 0x810611C VA: 0x810611C
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.SetEquals
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CEB10 Offset: 0x80CEB10 VA: 0x80CEB10
	|-HashSet<byte>.CopyTo
	|
	|-RVA: 0x80D3250 Offset: 0x80D3250 VA: 0x80D3250
	|-HashSet<HMGPJFPFGNN>.CopyTo
	|
	|-RVA: 0x80D7A54 Offset: 0x80D7A54 VA: 0x80D7A54
	|-HashSet<int>.CopyTo
	|
	|-RVA: 0x80DC084 Offset: 0x80DC084 VA: 0x80DC084
	|-HashSet<Int32Enum>.CopyTo
	|
	|-RVA: 0x80E0684 Offset: 0x80E0684 VA: 0x80E0684
	|-HashSet<long>.CopyTo
	|
	|-RVA: 0x80E4BFC Offset: 0x80E4BFC VA: 0x80E4BFC
	|-HashSet<object>.CopyTo
	|
	|-RVA: 0x80E92E4 Offset: 0x80E92E4 VA: 0x80E92E4
	|-HashSet<ResourceID>.CopyTo
	|
	|-RVA: 0x80ED92C Offset: 0x80ED92C VA: 0x80ED92C
	|-HashSet<float>.CopyTo
	|
	|-RVA: 0x80F1F68 Offset: 0x80F1F68 VA: 0x80F1F68
	|-HashSet<ushort>.CopyTo
	|
	|-RVA: 0x80F6594 Offset: 0x80F6594 VA: 0x80F6594
	|-HashSet<uint>.CopyTo
	|
	|-RVA: 0x80FAB94 Offset: 0x80FAB94 VA: 0x80FAB94
	|-HashSet<ulong>.CopyTo
	|
	|-RVA: 0x8100400 Offset: 0x8100400 VA: 0x8100400
	|-HashSet<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x8106450 Offset: 0x8106450 VA: 0x8106450
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array, int arrayIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CEB6C Offset: 0x80CEB6C VA: 0x80CEB6C
	|-HashSet<byte>.CopyTo
	|
	|-RVA: 0x80D32AC Offset: 0x80D32AC VA: 0x80D32AC
	|-HashSet<HMGPJFPFGNN>.CopyTo
	|
	|-RVA: 0x80D7AB0 Offset: 0x80D7AB0 VA: 0x80D7AB0
	|-HashSet<int>.CopyTo
	|
	|-RVA: 0x80DC0E0 Offset: 0x80DC0E0 VA: 0x80DC0E0
	|-HashSet<Int32Enum>.CopyTo
	|
	|-RVA: 0x80E06E0 Offset: 0x80E06E0 VA: 0x80E06E0
	|-HashSet<long>.CopyTo
	|
	|-RVA: 0x80E4C58 Offset: 0x80E4C58 VA: 0x80E4C58
	|-HashSet<object>.CopyTo
	|
	|-RVA: 0x80E9340 Offset: 0x80E9340 VA: 0x80E9340
	|-HashSet<ResourceID>.CopyTo
	|
	|-RVA: 0x80ED988 Offset: 0x80ED988 VA: 0x80ED988
	|-HashSet<float>.CopyTo
	|
	|-RVA: 0x80F1FC4 Offset: 0x80F1FC4 VA: 0x80F1FC4
	|-HashSet<ushort>.CopyTo
	|
	|-RVA: 0x80F65F0 Offset: 0x80F65F0 VA: 0x80F65F0
	|-HashSet<uint>.CopyTo
	|
	|-RVA: 0x80FABF0 Offset: 0x80FABF0 VA: 0x80FABF0
	|-HashSet<ulong>.CopyTo
	|
	|-RVA: 0x8100498 Offset: 0x8100498 VA: 0x8100498
	|-HashSet<__Il2CppFullySharedGenericType>.CopyTo
	|
	|-RVA: 0x81064AC Offset: 0x81064AC VA: 0x81064AC
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public int RemoveWhere(Predicate<T> match) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CED6C Offset: 0x80CED6C VA: 0x80CED6C
	|-HashSet<byte>.RemoveWhere
	|
	|-RVA: 0x80D34BC Offset: 0x80D34BC VA: 0x80D34BC
	|-HashSet<HMGPJFPFGNN>.RemoveWhere
	|
	|-RVA: 0x80D7CA8 Offset: 0x80D7CA8 VA: 0x80D7CA8
	|-HashSet<int>.RemoveWhere
	|
	|-RVA: 0x80DC2D8 Offset: 0x80DC2D8 VA: 0x80DC2D8
	|-HashSet<Int32Enum>.RemoveWhere
	|
	|-RVA: 0x80E08D4 Offset: 0x80E08D4 VA: 0x80E08D4
	|-HashSet<long>.RemoveWhere
	|
	|-RVA: 0x80E4E80 Offset: 0x80E4E80 VA: 0x80E4E80
	|-HashSet<object>.RemoveWhere
	|
	|-RVA: 0x80E9538 Offset: 0x80E9538 VA: 0x80E9538
	|-HashSet<ResourceID>.RemoveWhere
	|
	|-RVA: 0x80EDB7C Offset: 0x80EDB7C VA: 0x80EDB7C
	|-HashSet<float>.RemoveWhere
	|
	|-RVA: 0x80F21B8 Offset: 0x80F21B8 VA: 0x80F21B8
	|-HashSet<ushort>.RemoveWhere
	|
	|-RVA: 0x80F67E8 Offset: 0x80F67E8 VA: 0x80F67E8
	|-HashSet<uint>.RemoveWhere
	|
	|-RVA: 0x80FADE4 Offset: 0x80FADE4 VA: 0x80FADE4
	|-HashSet<ulong>.RemoveWhere
	|
	|-RVA: 0x8100858 Offset: 0x8100858 VA: 0x8100858
	|-HashSet<__Il2CppFullySharedGenericType>.RemoveWhere
	|
	|-RVA: 0x81066AC Offset: 0x81066AC VA: 0x81066AC
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.RemoveWhere
	*/

	// RVA: -1 Offset: -1
	public IEqualityComparer<T> get_Comparer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CEEAC Offset: 0x80CEEAC VA: 0x80CEEAC
	|-HashSet<byte>.get_Comparer
	|
	|-RVA: 0x80D3638 Offset: 0x80D3638 VA: 0x80D3638
	|-HashSet<HMGPJFPFGNN>.get_Comparer
	|
	|-RVA: 0x80D7DE8 Offset: 0x80D7DE8 VA: 0x80D7DE8
	|-HashSet<int>.get_Comparer
	|
	|-RVA: 0x80DC418 Offset: 0x80DC418 VA: 0x80DC418
	|-HashSet<Int32Enum>.get_Comparer
	|
	|-RVA: 0x80E0A14 Offset: 0x80E0A14 VA: 0x80E0A14
	|-HashSet<long>.get_Comparer
	|
	|-RVA: 0x80E4FC0 Offset: 0x80E4FC0 VA: 0x80E4FC0
	|-HashSet<object>.get_Comparer
	|
	|-RVA: 0x80E9678 Offset: 0x80E9678 VA: 0x80E9678
	|-HashSet<ResourceID>.get_Comparer
	|
	|-RVA: 0x80EDCBC Offset: 0x80EDCBC VA: 0x80EDCBC
	|-HashSet<float>.get_Comparer
	|
	|-RVA: 0x80F22F8 Offset: 0x80F22F8 VA: 0x80F22F8
	|-HashSet<ushort>.get_Comparer
	|
	|-RVA: 0x80F6928 Offset: 0x80F6928 VA: 0x80F6928
	|-HashSet<uint>.get_Comparer
	|
	|-RVA: 0x80FAF24 Offset: 0x80FAF24 VA: 0x80FAF24
	|-HashSet<ulong>.get_Comparer
	|
	|-RVA: 0x8100BF8 Offset: 0x8100BF8 VA: 0x8100BF8
	|-HashSet<__Il2CppFullySharedGenericType>.get_Comparer
	|
	|-RVA: 0x81067F4 Offset: 0x81067F4 VA: 0x81067F4
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.get_Comparer
	*/

	// RVA: -1 Offset: -1
	public void TrimExcess() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CEEB4 Offset: 0x80CEEB4 VA: 0x80CEEB4
	|-HashSet<byte>.TrimExcess
	|
	|-RVA: 0x80D3640 Offset: 0x80D3640 VA: 0x80D3640
	|-HashSet<HMGPJFPFGNN>.TrimExcess
	|
	|-RVA: 0x80D7DF0 Offset: 0x80D7DF0 VA: 0x80D7DF0
	|-HashSet<int>.TrimExcess
	|
	|-RVA: 0x80DC420 Offset: 0x80DC420 VA: 0x80DC420
	|-HashSet<Int32Enum>.TrimExcess
	|
	|-RVA: 0x80E0A1C Offset: 0x80E0A1C VA: 0x80E0A1C
	|-HashSet<long>.TrimExcess
	|
	|-RVA: 0x80E4FC8 Offset: 0x80E4FC8 VA: 0x80E4FC8
	|-HashSet<object>.TrimExcess
	|
	|-RVA: 0x80E9680 Offset: 0x80E9680 VA: 0x80E9680
	|-HashSet<ResourceID>.TrimExcess
	|
	|-RVA: 0x80EDCC4 Offset: 0x80EDCC4 VA: 0x80EDCC4
	|-HashSet<float>.TrimExcess
	|
	|-RVA: 0x80F2300 Offset: 0x80F2300 VA: 0x80F2300
	|-HashSet<ushort>.TrimExcess
	|
	|-RVA: 0x80F6930 Offset: 0x80F6930 VA: 0x80F6930
	|-HashSet<uint>.TrimExcess
	|
	|-RVA: 0x80FAF2C Offset: 0x80FAF2C VA: 0x80FAF2C
	|-HashSet<ulong>.TrimExcess
	|
	|-RVA: 0x8100C00 Offset: 0x8100C00 VA: 0x8100C00
	|-HashSet<__Il2CppFullySharedGenericType>.TrimExcess
	|
	|-RVA: 0x81067FC Offset: 0x81067FC VA: 0x81067FC
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.TrimExcess
	*/

	// RVA: -1 Offset: -1
	private int Initialize(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CF150 Offset: 0x80CF150 VA: 0x80CF150
	|-HashSet<byte>.Initialize
	|
	|-RVA: 0x80D38D0 Offset: 0x80D38D0 VA: 0x80D38D0
	|-HashSet<HMGPJFPFGNN>.Initialize
	|
	|-RVA: 0x80D808C Offset: 0x80D808C VA: 0x80D808C
	|-HashSet<int>.Initialize
	|
	|-RVA: 0x80DC6BC Offset: 0x80DC6BC VA: 0x80DC6BC
	|-HashSet<Int32Enum>.Initialize
	|
	|-RVA: 0x80E0C8C Offset: 0x80E0C8C VA: 0x80E0C8C
	|-HashSet<long>.Initialize
	|
	|-RVA: 0x80E5274 Offset: 0x80E5274 VA: 0x80E5274
	|-HashSet<object>.Initialize
	|
	|-RVA: 0x80E991C Offset: 0x80E991C VA: 0x80E991C
	|-HashSet<ResourceID>.Initialize
	|
	|-RVA: 0x80EDF60 Offset: 0x80EDF60 VA: 0x80EDF60
	|-HashSet<float>.Initialize
	|
	|-RVA: 0x80F259C Offset: 0x80F259C VA: 0x80F259C
	|-HashSet<ushort>.Initialize
	|
	|-RVA: 0x80F6BCC Offset: 0x80F6BCC VA: 0x80F6BCC
	|-HashSet<uint>.Initialize
	|
	|-RVA: 0x80FB19C Offset: 0x80FB19C VA: 0x80FB19C
	|-HashSet<ulong>.Initialize
	|
	|-RVA: 0x81010D4 Offset: 0x81010D4 VA: 0x81010D4
	|-HashSet<__Il2CppFullySharedGenericType>.Initialize
	|
	|-RVA: 0x8106A98 Offset: 0x8106A98 VA: 0x8106A98
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.Initialize
	*/

	// RVA: -1 Offset: -1
	private void IncreaseCapacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CF248 Offset: 0x80CF248 VA: 0x80CF248
	|-HashSet<byte>.IncreaseCapacity
	|
	|-RVA: 0x80D39C8 Offset: 0x80D39C8 VA: 0x80D39C8
	|-HashSet<HMGPJFPFGNN>.IncreaseCapacity
	|
	|-RVA: 0x80D8184 Offset: 0x80D8184 VA: 0x80D8184
	|-HashSet<int>.IncreaseCapacity
	|
	|-RVA: 0x80DC7B4 Offset: 0x80DC7B4 VA: 0x80DC7B4
	|-HashSet<Int32Enum>.IncreaseCapacity
	|
	|-RVA: 0x80E0D84 Offset: 0x80E0D84 VA: 0x80E0D84
	|-HashSet<long>.IncreaseCapacity
	|
	|-RVA: 0x80E536C Offset: 0x80E536C VA: 0x80E536C
	|-HashSet<object>.IncreaseCapacity
	|
	|-RVA: 0x80E9A14 Offset: 0x80E9A14 VA: 0x80E9A14
	|-HashSet<ResourceID>.IncreaseCapacity
	|
	|-RVA: 0x80EE058 Offset: 0x80EE058 VA: 0x80EE058
	|-HashSet<float>.IncreaseCapacity
	|
	|-RVA: 0x80F2694 Offset: 0x80F2694 VA: 0x80F2694
	|-HashSet<ushort>.IncreaseCapacity
	|
	|-RVA: 0x80F6CC4 Offset: 0x80F6CC4 VA: 0x80F6CC4
	|-HashSet<uint>.IncreaseCapacity
	|
	|-RVA: 0x80FB294 Offset: 0x80FB294 VA: 0x80FB294
	|-HashSet<ulong>.IncreaseCapacity
	|
	|-RVA: 0x81011CC Offset: 0x81011CC VA: 0x81011CC
	|-HashSet<__Il2CppFullySharedGenericType>.IncreaseCapacity
	|
	|-RVA: 0x8106B90 Offset: 0x8106B90 VA: 0x8106B90
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.IncreaseCapacity
	*/

	// RVA: -1 Offset: -1
	private void SetCapacity(int newSize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CF350 Offset: 0x80CF350 VA: 0x80CF350
	|-HashSet<byte>.SetCapacity
	|
	|-RVA: 0x80D3AD0 Offset: 0x80D3AD0 VA: 0x80D3AD0
	|-HashSet<HMGPJFPFGNN>.SetCapacity
	|
	|-RVA: 0x80D828C Offset: 0x80D828C VA: 0x80D828C
	|-HashSet<int>.SetCapacity
	|
	|-RVA: 0x80DC8BC Offset: 0x80DC8BC VA: 0x80DC8BC
	|-HashSet<Int32Enum>.SetCapacity
	|
	|-RVA: 0x80E0E8C Offset: 0x80E0E8C VA: 0x80E0E8C
	|-HashSet<long>.SetCapacity
	|
	|-RVA: 0x80E5474 Offset: 0x80E5474 VA: 0x80E5474
	|-HashSet<object>.SetCapacity
	|
	|-RVA: 0x80E9B1C Offset: 0x80E9B1C VA: 0x80E9B1C
	|-HashSet<ResourceID>.SetCapacity
	|
	|-RVA: 0x80EE160 Offset: 0x80EE160 VA: 0x80EE160
	|-HashSet<float>.SetCapacity
	|
	|-RVA: 0x80F279C Offset: 0x80F279C VA: 0x80F279C
	|-HashSet<ushort>.SetCapacity
	|
	|-RVA: 0x80F6DCC Offset: 0x80F6DCC VA: 0x80F6DCC
	|-HashSet<uint>.SetCapacity
	|
	|-RVA: 0x80FB39C Offset: 0x80FB39C VA: 0x80FB39C
	|-HashSet<ulong>.SetCapacity
	|
	|-RVA: 0x8101310 Offset: 0x8101310 VA: 0x8101310
	|-HashSet<__Il2CppFullySharedGenericType>.SetCapacity
	|
	|-RVA: 0x8106C98 Offset: 0x8106C98 VA: 0x8106C98
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.SetCapacity
	*/

	// RVA: -1 Offset: -1
	private bool AddIfNotPresent(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CF4C8 Offset: 0x80CF4C8 VA: 0x80CF4C8
	|-HashSet<byte>.AddIfNotPresent
	|
	|-RVA: 0x80D3C48 Offset: 0x80D3C48 VA: 0x80D3C48
	|-HashSet<HMGPJFPFGNN>.AddIfNotPresent
	|
	|-RVA: 0x80D8404 Offset: 0x80D8404 VA: 0x80D8404
	|-HashSet<int>.AddIfNotPresent
	|
	|-RVA: 0x80DCA34 Offset: 0x80DCA34 VA: 0x80DCA34
	|-HashSet<Int32Enum>.AddIfNotPresent
	|
	|-RVA: 0x80E1004 Offset: 0x80E1004 VA: 0x80E1004
	|-HashSet<long>.AddIfNotPresent
	|
	|-RVA: 0x80E55EC Offset: 0x80E55EC VA: 0x80E55EC
	|-HashSet<object>.AddIfNotPresent
	|
	|-RVA: 0x80E9C94 Offset: 0x80E9C94 VA: 0x80E9C94
	|-HashSet<ResourceID>.AddIfNotPresent
	|
	|-RVA: 0x80EE2D8 Offset: 0x80EE2D8 VA: 0x80EE2D8
	|-HashSet<float>.AddIfNotPresent
	|
	|-RVA: 0x80F2914 Offset: 0x80F2914 VA: 0x80F2914
	|-HashSet<ushort>.AddIfNotPresent
	|
	|-RVA: 0x80F6F44 Offset: 0x80F6F44 VA: 0x80F6F44
	|-HashSet<uint>.AddIfNotPresent
	|
	|-RVA: 0x80FB514 Offset: 0x80FB514 VA: 0x80FB514
	|-HashSet<ulong>.AddIfNotPresent
	|
	|-RVA: 0x8101590 Offset: 0x8101590 VA: 0x8101590
	|-HashSet<__Il2CppFullySharedGenericType>.AddIfNotPresent
	|
	|-RVA: 0x8106E10 Offset: 0x8106E10 VA: 0x8106E10
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.AddIfNotPresent
	*/

	// RVA: -1 Offset: -1
	private void AddValue(int index, int hashCode, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CF86C Offset: 0x80CF86C VA: 0x80CF86C
	|-HashSet<byte>.AddValue
	|
	|-RVA: 0x80D4020 Offset: 0x80D4020 VA: 0x80D4020
	|-HashSet<HMGPJFPFGNN>.AddValue
	|
	|-RVA: 0x80D87A8 Offset: 0x80D87A8 VA: 0x80D87A8
	|-HashSet<int>.AddValue
	|
	|-RVA: 0x80DCDD8 Offset: 0x80DCDD8 VA: 0x80DCDD8
	|-HashSet<Int32Enum>.AddValue
	|
	|-RVA: 0x80E1398 Offset: 0x80E1398 VA: 0x80E1398
	|-HashSet<long>.AddValue
	|
	|-RVA: 0x80E59A0 Offset: 0x80E59A0 VA: 0x80E59A0
	|-HashSet<object>.AddValue
	|
	|-RVA: 0x80EA02C Offset: 0x80EA02C VA: 0x80EA02C
	|-HashSet<ResourceID>.AddValue
	|
	|-RVA: 0x80EE668 Offset: 0x80EE668 VA: 0x80EE668
	|-HashSet<float>.AddValue
	|
	|-RVA: 0x80F2CB8 Offset: 0x80F2CB8 VA: 0x80F2CB8
	|-HashSet<ushort>.AddValue
	|
	|-RVA: 0x80F72E8 Offset: 0x80F72E8 VA: 0x80F72E8
	|-HashSet<uint>.AddValue
	|
	|-RVA: 0x80FB8A8 Offset: 0x80FB8A8 VA: 0x80FB8A8
	|-HashSet<ulong>.AddValue
	|
	|-RVA: 0x8101DEC Offset: 0x8101DEC VA: 0x8101DEC
	|-HashSet<__Il2CppFullySharedGenericType>.AddValue
	|
	|-RVA: 0x81071AC Offset: 0x81071AC VA: 0x81071AC
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.AddValue
	*/

	// RVA: -1 Offset: -1
	private bool ContainsAllElements(IEnumerable<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CF8DC Offset: 0x80CF8DC VA: 0x80CF8DC
	|-HashSet<byte>.ContainsAllElements
	|
	|-RVA: 0x80D40C0 Offset: 0x80D40C0 VA: 0x80D40C0
	|-HashSet<HMGPJFPFGNN>.ContainsAllElements
	|
	|-RVA: 0x80D8818 Offset: 0x80D8818 VA: 0x80D8818
	|-HashSet<int>.ContainsAllElements
	|
	|-RVA: 0x80DCE48 Offset: 0x80DCE48 VA: 0x80DCE48
	|-HashSet<Int32Enum>.ContainsAllElements
	|
	|-RVA: 0x80E1404 Offset: 0x80E1404 VA: 0x80E1404
	|-HashSet<long>.ContainsAllElements
	|
	|-RVA: 0x80E5A60 Offset: 0x80E5A60 VA: 0x80E5A60
	|-HashSet<object>.ContainsAllElements
	|
	|-RVA: 0x80EA09C Offset: 0x80EA09C VA: 0x80EA09C
	|-HashSet<ResourceID>.ContainsAllElements
	|
	|-RVA: 0x80EE6D8 Offset: 0x80EE6D8 VA: 0x80EE6D8
	|-HashSet<float>.ContainsAllElements
	|
	|-RVA: 0x80F2D28 Offset: 0x80F2D28 VA: 0x80F2D28
	|-HashSet<ushort>.ContainsAllElements
	|
	|-RVA: 0x80F7358 Offset: 0x80F7358 VA: 0x80F7358
	|-HashSet<uint>.ContainsAllElements
	|
	|-RVA: 0x80FB914 Offset: 0x80FB914 VA: 0x80FB914
	|-HashSet<ulong>.ContainsAllElements
	|
	|-RVA: 0x8102088 Offset: 0x8102088 VA: 0x8102088
	|-HashSet<__Il2CppFullySharedGenericType>.ContainsAllElements
	|
	|-RVA: 0x8107248 Offset: 0x8107248 VA: 0x8107248
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.ContainsAllElements
	*/

	// RVA: -1 Offset: -1
	private void IntersectWithHashSetWithSameEC(HashSet<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CFC58 Offset: 0x80CFC58 VA: 0x80CFC58
	|-HashSet<byte>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80D4464 Offset: 0x80D4464 VA: 0x80D4464
	|-HashSet<HMGPJFPFGNN>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80D8B94 Offset: 0x80D8B94 VA: 0x80D8B94
	|-HashSet<int>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80DD1C4 Offset: 0x80DD1C4 VA: 0x80DD1C4
	|-HashSet<Int32Enum>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80E1780 Offset: 0x80E1780 VA: 0x80E1780
	|-HashSet<long>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80E5DDC Offset: 0x80E5DDC VA: 0x80E5DDC
	|-HashSet<object>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80EA418 Offset: 0x80EA418 VA: 0x80EA418
	|-HashSet<ResourceID>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80EEA5C Offset: 0x80EEA5C VA: 0x80EEA5C
	|-HashSet<float>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80F30A4 Offset: 0x80F30A4 VA: 0x80F30A4
	|-HashSet<ushort>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80F76D4 Offset: 0x80F76D4 VA: 0x80F76D4
	|-HashSet<uint>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x80FBC90 Offset: 0x80FBC90 VA: 0x80FBC90
	|-HashSet<ulong>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x8102540 Offset: 0x8102540 VA: 0x8102540
	|-HashSet<__Il2CppFullySharedGenericType>.IntersectWithHashSetWithSameEC
	|
	|-RVA: 0x81075CC Offset: 0x81075CC VA: 0x81075CC
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.IntersectWithHashSetWithSameEC
	*/

	// RVA: -1 Offset: -1
	private void IntersectWithEnumerable(IEnumerable<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CFD74 Offset: 0x80CFD74 VA: 0x80CFD74
	|-HashSet<byte>.IntersectWithEnumerable
	|
	|-RVA: 0x80D45C4 Offset: 0x80D45C4 VA: 0x80D45C4
	|-HashSet<HMGPJFPFGNN>.IntersectWithEnumerable
	|
	|-RVA: 0x80D8CB0 Offset: 0x80D8CB0 VA: 0x80D8CB0
	|-HashSet<int>.IntersectWithEnumerable
	|
	|-RVA: 0x80DD2E0 Offset: 0x80DD2E0 VA: 0x80DD2E0
	|-HashSet<Int32Enum>.IntersectWithEnumerable
	|
	|-RVA: 0x80E189C Offset: 0x80E189C VA: 0x80E189C
	|-HashSet<long>.IntersectWithEnumerable
	|
	|-RVA: 0x80E5EF8 Offset: 0x80E5EF8 VA: 0x80E5EF8
	|-HashSet<object>.IntersectWithEnumerable
	|
	|-RVA: 0x80EA534 Offset: 0x80EA534 VA: 0x80EA534
	|-HashSet<ResourceID>.IntersectWithEnumerable
	|
	|-RVA: 0x80EEB80 Offset: 0x80EEB80 VA: 0x80EEB80
	|-HashSet<float>.IntersectWithEnumerable
	|
	|-RVA: 0x80F31C0 Offset: 0x80F31C0 VA: 0x80F31C0
	|-HashSet<ushort>.IntersectWithEnumerable
	|
	|-RVA: 0x80F77F0 Offset: 0x80F77F0 VA: 0x80F77F0
	|-HashSet<uint>.IntersectWithEnumerable
	|
	|-RVA: 0x80FBDAC Offset: 0x80FBDAC VA: 0x80FBDAC
	|-HashSet<ulong>.IntersectWithEnumerable
	|
	|-RVA: 0x8102880 Offset: 0x8102880 VA: 0x8102880
	|-HashSet<__Il2CppFullySharedGenericType>.IntersectWithEnumerable
	|
	|-RVA: 0x81076F8 Offset: 0x81076F8 VA: 0x81076F8
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.IntersectWithEnumerable
	*/

	// RVA: -1 Offset: -1
	private int InternalIndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80D02D4 Offset: 0x80D02D4 VA: 0x80D02D4
	|-HashSet<byte>.InternalIndexOf
	|
	|-RVA: 0x80D4B64 Offset: 0x80D4B64 VA: 0x80D4B64
	|-HashSet<HMGPJFPFGNN>.InternalIndexOf
	|
	|-RVA: 0x80D9210 Offset: 0x80D9210 VA: 0x80D9210
	|-HashSet<int>.InternalIndexOf
	|
	|-RVA: 0x80DD840 Offset: 0x80DD840 VA: 0x80DD840
	|-HashSet<Int32Enum>.InternalIndexOf
	|
	|-RVA: 0x80E1DFC Offset: 0x80E1DFC VA: 0x80E1DFC
	|-HashSet<long>.InternalIndexOf
	|
	|-RVA: 0x80E6458 Offset: 0x80E6458 VA: 0x80E6458
	|-HashSet<object>.InternalIndexOf
	|
	|-RVA: 0x80EAA94 Offset: 0x80EAA94 VA: 0x80EAA94
	|-HashSet<ResourceID>.InternalIndexOf
	|
	|-RVA: 0x80EF0E8 Offset: 0x80EF0E8 VA: 0x80EF0E8
	|-HashSet<float>.InternalIndexOf
	|
	|-RVA: 0x80F3720 Offset: 0x80F3720 VA: 0x80F3720
	|-HashSet<ushort>.InternalIndexOf
	|
	|-RVA: 0x80F7D50 Offset: 0x80F7D50 VA: 0x80F7D50
	|-HashSet<uint>.InternalIndexOf
	|
	|-RVA: 0x80FC30C Offset: 0x80FC30C VA: 0x80FC30C
	|-HashSet<ulong>.InternalIndexOf
	|
	|-RVA: 0x8102FA0 Offset: 0x8102FA0 VA: 0x8102FA0
	|-HashSet<__Il2CppFullySharedGenericType>.InternalIndexOf
	|
	|-RVA: 0x8107C64 Offset: 0x8107C64 VA: 0x8107C64
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.InternalIndexOf
	*/

	// RVA: -1 Offset: -1
	private HashSet.ElementCount<T> CheckUniqueAndUnfoundElements(IEnumerable<T> other, bool returnIfUnfound) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80D0514 Offset: 0x80D0514 VA: 0x80D0514
	|-HashSet<byte>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80D4DD0 Offset: 0x80D4DD0 VA: 0x80D4DD0
	|-HashSet<HMGPJFPFGNN>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80D9450 Offset: 0x80D9450 VA: 0x80D9450
	|-HashSet<int>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80DDA80 Offset: 0x80DDA80 VA: 0x80DDA80
	|-HashSet<Int32Enum>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80E202C Offset: 0x80E202C VA: 0x80E202C
	|-HashSet<long>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80E6688 Offset: 0x80E6688 VA: 0x80E6688
	|-HashSet<object>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80EACD4 Offset: 0x80EACD4 VA: 0x80EACD4
	|-HashSet<ResourceID>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80EF324 Offset: 0x80EF324 VA: 0x80EF324
	|-HashSet<float>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80F3960 Offset: 0x80F3960 VA: 0x80F3960
	|-HashSet<ushort>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80F7F90 Offset: 0x80F7F90 VA: 0x80F7F90
	|-HashSet<uint>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x80FC53C Offset: 0x80FC53C VA: 0x80FC53C
	|-HashSet<ulong>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x81034D8 Offset: 0x81034D8 VA: 0x81034D8
	|-HashSet<__Il2CppFullySharedGenericType>.CheckUniqueAndUnfoundElements
	|
	|-RVA: 0x8107E94 Offset: 0x8107E94 VA: 0x8107E94
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.CheckUniqueAndUnfoundElements
	*/

	// RVA: -1 Offset: -1
	private static bool AreEqualityComparersEqual(HashSet<T> set1, HashSet<T> set2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80D0CD0 Offset: 0x80D0CD0 VA: 0x80D0CD0
	|-HashSet<byte>.AreEqualityComparersEqual
	|
	|-RVA: 0x80D55B4 Offset: 0x80D55B4 VA: 0x80D55B4
	|-HashSet<HMGPJFPFGNN>.AreEqualityComparersEqual
	|
	|-RVA: 0x80D9C0C Offset: 0x80D9C0C VA: 0x80D9C0C
	|-HashSet<int>.AreEqualityComparersEqual
	|
	|-RVA: 0x80DE23C Offset: 0x80DE23C VA: 0x80DE23C
	|-HashSet<Int32Enum>.AreEqualityComparersEqual
	|
	|-RVA: 0x80E27E8 Offset: 0x80E27E8 VA: 0x80E27E8
	|-HashSet<long>.AreEqualityComparersEqual
	|
	|-RVA: 0x80E6E44 Offset: 0x80E6E44 VA: 0x80E6E44
	|-HashSet<object>.AreEqualityComparersEqual
	|
	|-RVA: 0x80EB490 Offset: 0x80EB490 VA: 0x80EB490
	|-HashSet<ResourceID>.AreEqualityComparersEqual
	|
	|-RVA: 0x80EFAE8 Offset: 0x80EFAE8 VA: 0x80EFAE8
	|-HashSet<float>.AreEqualityComparersEqual
	|
	|-RVA: 0x80F411C Offset: 0x80F411C VA: 0x80F411C
	|-HashSet<ushort>.AreEqualityComparersEqual
	|
	|-RVA: 0x80F874C Offset: 0x80F874C VA: 0x80F874C
	|-HashSet<uint>.AreEqualityComparersEqual
	|
	|-RVA: 0x80FCCF8 Offset: 0x80FCCF8 VA: 0x80FCCF8
	|-HashSet<ulong>.AreEqualityComparersEqual
	|
	|-RVA: 0x8103DA8 Offset: 0x8103DA8 VA: 0x8103DA8
	|-HashSet<__Il2CppFullySharedGenericType>.AreEqualityComparersEqual
	|
	|-RVA: 0x8108658 Offset: 0x8108658 VA: 0x8108658
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.AreEqualityComparersEqual
	*/

	// RVA: -1 Offset: -1
	private int InternalGetHashCode(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80D0DA0 Offset: 0x80D0DA0 VA: 0x80D0DA0
	|-HashSet<byte>.InternalGetHashCode
	|
	|-RVA: 0x80D5684 Offset: 0x80D5684 VA: 0x80D5684
	|-HashSet<HMGPJFPFGNN>.InternalGetHashCode
	|
	|-RVA: 0x80D9CDC Offset: 0x80D9CDC VA: 0x80D9CDC
	|-HashSet<int>.InternalGetHashCode
	|
	|-RVA: 0x80DE30C Offset: 0x80DE30C VA: 0x80DE30C
	|-HashSet<Int32Enum>.InternalGetHashCode
	|
	|-RVA: 0x80E28B8 Offset: 0x80E28B8 VA: 0x80E28B8
	|-HashSet<long>.InternalGetHashCode
	|
	|-RVA: 0x80E6F14 Offset: 0x80E6F14 VA: 0x80E6F14
	|-HashSet<object>.InternalGetHashCode
	|
	|-RVA: 0x80EB560 Offset: 0x80EB560 VA: 0x80EB560
	|-HashSet<ResourceID>.InternalGetHashCode
	|
	|-RVA: 0x80EFBB8 Offset: 0x80EFBB8 VA: 0x80EFBB8
	|-HashSet<float>.InternalGetHashCode
	|
	|-RVA: 0x80F41EC Offset: 0x80F41EC VA: 0x80F41EC
	|-HashSet<ushort>.InternalGetHashCode
	|
	|-RVA: 0x80F881C Offset: 0x80F881C VA: 0x80F881C
	|-HashSet<uint>.InternalGetHashCode
	|
	|-RVA: 0x80FCDC8 Offset: 0x80FCDC8 VA: 0x80FCDC8
	|-HashSet<ulong>.InternalGetHashCode
	|
	|-RVA: 0x8103F40 Offset: 0x8103F40 VA: 0x8103F40
	|-HashSet<__Il2CppFullySharedGenericType>.InternalGetHashCode
	|
	|-RVA: 0x8108728 Offset: 0x8108728 VA: 0x8108728
	|-HashSet<AdminAbuseChatHistoryFeed.StableKey>.InternalGetHashCode
	*/
}

// Dll : System.Core.dll
// Namespace: 
internal struct ElementCount<T> // TypeDefIndex: 43898
{

	// Fields
	internal int uniqueCount; // 0x0
	internal int unfoundCount; // 0x0
}

// Dll : System.Core.dll
// Namespace: 
internal struct Slot<T> // TypeDefIndex: 43899
{

	// Fields
	internal int hashCode; // 0x0
	internal int next; // 0x0
	internal T value; // 0x0
}

// Dll : System.Core.dll
// Namespace: 
[Serializable]
public struct Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 43900
{

	// Fields
	private HashSet<T> _set; // 0x0
	private int _index; // 0x0
	private int _version; // 0x0
	private T _current; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(HashSet<T> set) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE0458 Offset: 0x7EE0458 VA: 0x7EE0458
	|-HashSet.Enumerator<byte>..ctor
	|
	|-RVA: 0x7EE53A8 Offset: 0x7EE53A8 VA: 0x7EE53A8
	|-HashSet.Enumerator<HMGPJFPFGNN>..ctor
	|
	|-RVA: 0x7EE6F00 Offset: 0x7EE6F00 VA: 0x7EE6F00
	|-HashSet.Enumerator<int>..ctor
	|
	|-RVA: 0x7EE8628 Offset: 0x7EE8628 VA: 0x7EE8628
	|-HashSet.Enumerator<Int32Enum>..ctor
	|
	|-RVA: 0x7EE9300 Offset: 0x7EE9300 VA: 0x7EE9300
	|-HashSet.Enumerator<long>..ctor
	|
	|-RVA: 0x7EED164 Offset: 0x7EED164 VA: 0x7EED164
	|-HashSet.Enumerator<object>..ctor
	|
	|-RVA: 0x7EF1984 Offset: 0x7EF1984 VA: 0x7EF1984
	|-HashSet.Enumerator<ResourceID>..ctor
	|
	|-RVA: 0x7EF3348 Offset: 0x7EF3348 VA: 0x7EF3348
	|-HashSet.Enumerator<float>..ctor
	|
	|-RVA: 0x7EF5B58 Offset: 0x7EF5B58 VA: 0x7EF5B58
	|-HashSet.Enumerator<ushort>..ctor
	|
	|-RVA: 0x7EF6DE8 Offset: 0x7EF6DE8 VA: 0x7EF6DE8
	|-HashSet.Enumerator<uint>..ctor
	|
	|-RVA: 0x7EF83C8 Offset: 0x7EF83C8 VA: 0x7EF83C8
	|-HashSet.Enumerator<ulong>..ctor
	|
	|-RVA: 0x7EFFF40 Offset: 0x7EFFF40 VA: 0x7EFFF40
	|-HashSet.Enumerator<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x7F090E8 Offset: 0x7F090E8 VA: 0x7F090E8
	|-HashSet.Enumerator<AdminAbuseChatHistoryFeed.StableKey>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE04E8 Offset: 0x7EE04E8 VA: 0x7EE04E8
	|-HashSet.Enumerator<byte>.Dispose
	|
	|-RVA: 0x7EE5440 Offset: 0x7EE5440 VA: 0x7EE5440
	|-HashSet.Enumerator<HMGPJFPFGNN>.Dispose
	|
	|-RVA: 0x7EE6F88 Offset: 0x7EE6F88 VA: 0x7EE6F88
	|-HashSet.Enumerator<int>.Dispose
	|
	|-RVA: 0x7EE86B0 Offset: 0x7EE86B0 VA: 0x7EE86B0
	|-HashSet.Enumerator<Int32Enum>.Dispose
	|
	|-RVA: 0x7EE9390 Offset: 0x7EE9390 VA: 0x7EE9390
	|-HashSet.Enumerator<long>.Dispose
	|
	|-RVA: 0x7EED1F4 Offset: 0x7EED1F4 VA: 0x7EED1F4
	|-HashSet.Enumerator<object>.Dispose
	|
	|-RVA: 0x7EF1A0C Offset: 0x7EF1A0C VA: 0x7EF1A0C
	|-HashSet.Enumerator<ResourceID>.Dispose
	|
	|-RVA: 0x7EF33D0 Offset: 0x7EF33D0 VA: 0x7EF33D0
	|-HashSet.Enumerator<float>.Dispose
	|
	|-RVA: 0x7EF5BE8 Offset: 0x7EF5BE8 VA: 0x7EF5BE8
	|-HashSet.Enumerator<ushort>.Dispose
	|
	|-RVA: 0x7EF6E70 Offset: 0x7EF6E70 VA: 0x7EF6E70
	|-HashSet.Enumerator<uint>.Dispose
	|
	|-RVA: 0x7EF8458 Offset: 0x7EF8458 VA: 0x7EF8458
	|-HashSet.Enumerator<ulong>.Dispose
	|
	|-RVA: 0x7F00150 Offset: 0x7F00150 VA: 0x7F00150
	|-HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose
	|
	|-RVA: 0x7F09178 Offset: 0x7F09178 VA: 0x7F09178
	|-HashSet.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE04F0 Offset: 0x7EE04F0 VA: 0x7EE04F0
	|-HashSet.Enumerator<byte>.MoveNext
	|
	|-RVA: 0x7EE5448 Offset: 0x7EE5448 VA: 0x7EE5448
	|-HashSet.Enumerator<HMGPJFPFGNN>.MoveNext
	|
	|-RVA: 0x7EE6F90 Offset: 0x7EE6F90 VA: 0x7EE6F90
	|-HashSet.Enumerator<int>.MoveNext
	|
	|-RVA: 0x7EE86B8 Offset: 0x7EE86B8 VA: 0x7EE86B8
	|-HashSet.Enumerator<Int32Enum>.MoveNext
	|
	|-RVA: 0x7EE9398 Offset: 0x7EE9398 VA: 0x7EE9398
	|-HashSet.Enumerator<long>.MoveNext
	|
	|-RVA: 0x7EED1FC Offset: 0x7EED1FC VA: 0x7EED1FC
	|-HashSet.Enumerator<object>.MoveNext
	|
	|-RVA: 0x7EF1A14 Offset: 0x7EF1A14 VA: 0x7EF1A14
	|-HashSet.Enumerator<ResourceID>.MoveNext
	|
	|-RVA: 0x7EF33D8 Offset: 0x7EF33D8 VA: 0x7EF33D8
	|-HashSet.Enumerator<float>.MoveNext
	|
	|-RVA: 0x7EF5BF0 Offset: 0x7EF5BF0 VA: 0x7EF5BF0
	|-HashSet.Enumerator<ushort>.MoveNext
	|
	|-RVA: 0x7EF6E78 Offset: 0x7EF6E78 VA: 0x7EF6E78
	|-HashSet.Enumerator<uint>.MoveNext
	|
	|-RVA: 0x7EF8460 Offset: 0x7EF8460 VA: 0x7EF8460
	|-HashSet.Enumerator<ulong>.MoveNext
	|
	|-RVA: 0x7F00158 Offset: 0x7F00158 VA: 0x7F00158
	|-HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext
	|
	|-RVA: 0x7F09180 Offset: 0x7F09180 VA: 0x7F09180
	|-HashSet.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE0614 Offset: 0x7EE0614 VA: 0x7EE0614
	|-HashSet.Enumerator<byte>.get_Current
	|
	|-RVA: 0x7EE5574 Offset: 0x7EE5574 VA: 0x7EE5574
	|-HashSet.Enumerator<HMGPJFPFGNN>.get_Current
	|
	|-RVA: 0x7EE70B4 Offset: 0x7EE70B4 VA: 0x7EE70B4
	|-HashSet.Enumerator<int>.get_Current
	|
	|-RVA: 0x7EE87DC Offset: 0x7EE87DC VA: 0x7EE87DC
	|-HashSet.Enumerator<Int32Enum>.get_Current
	|
	|-RVA: 0x7EE94B8 Offset: 0x7EE94B8 VA: 0x7EE94B8
	|-HashSet.Enumerator<long>.get_Current
	|
	|-RVA: 0x7EED32C Offset: 0x7EED32C VA: 0x7EED32C
	|-HashSet.Enumerator<object>.get_Current
	|
	|-RVA: 0x7EF1B38 Offset: 0x7EF1B38 VA: 0x7EF1B38
	|-HashSet.Enumerator<ResourceID>.get_Current
	|
	|-RVA: 0x7EF34FC Offset: 0x7EF34FC VA: 0x7EF34FC
	|-HashSet.Enumerator<float>.get_Current
	|
	|-RVA: 0x7EF5D14 Offset: 0x7EF5D14 VA: 0x7EF5D14
	|-HashSet.Enumerator<ushort>.get_Current
	|
	|-RVA: 0x7EF6F9C Offset: 0x7EF6F9C VA: 0x7EF6F9C
	|-HashSet.Enumerator<uint>.get_Current
	|
	|-RVA: 0x7EF8580 Offset: 0x7EF8580 VA: 0x7EF8580
	|-HashSet.Enumerator<ulong>.get_Current
	|
	|-RVA: 0x7F008E8 Offset: 0x7F008E8 VA: 0x7F008E8
	|-HashSet.Enumerator<__Il2CppFullySharedGenericType>.get_Current
	|
	|-RVA: 0x7F092A4 Offset: 0x7F092A4 VA: 0x7F092A4
	|-HashSet.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE0624 Offset: 0x7EE0624 VA: 0x7EE0624
	|-HashSet.Enumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE559C Offset: 0x7EE559C VA: 0x7EE559C
	|-HashSet.Enumerator<HMGPJFPFGNN>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE70C4 Offset: 0x7EE70C4 VA: 0x7EE70C4
	|-HashSet.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE87EC Offset: 0x7EE87EC VA: 0x7EE87EC
	|-HashSet.Enumerator<Int32Enum>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE94C8 Offset: 0x7EE94C8 VA: 0x7EE94C8
	|-HashSet.Enumerator<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EED33C Offset: 0x7EED33C VA: 0x7EED33C
	|-HashSet.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF1B48 Offset: 0x7EF1B48 VA: 0x7EF1B48
	|-HashSet.Enumerator<ResourceID>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF350C Offset: 0x7EF350C VA: 0x7EF350C
	|-HashSet.Enumerator<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF5D24 Offset: 0x7EF5D24 VA: 0x7EF5D24
	|-HashSet.Enumerator<ushort>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF6FAC Offset: 0x7EF6FAC VA: 0x7EF6FAC
	|-HashSet.Enumerator<uint>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EF8590 Offset: 0x7EF8590 VA: 0x7EF8590
	|-HashSet.Enumerator<ulong>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F00AA0 Offset: 0x7F00AA0 VA: 0x7F00AA0
	|-HashSet.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F092BC Offset: 0x7F092BC VA: 0x7F092BC
	|-HashSet.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE0764 Offset: 0x7EE0764 VA: 0x7EE0764
	|-HashSet.Enumerator<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE56BC Offset: 0x7EE56BC VA: 0x7EE56BC
	|-HashSet.Enumerator<HMGPJFPFGNN>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE7204 Offset: 0x7EE7204 VA: 0x7EE7204
	|-HashSet.Enumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE892C Offset: 0x7EE892C VA: 0x7EE892C
	|-HashSet.Enumerator<Int32Enum>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE9608 Offset: 0x7EE9608 VA: 0x7EE9608
	|-HashSet.Enumerator<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EED40C Offset: 0x7EED40C VA: 0x7EED40C
	|-HashSet.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF1C88 Offset: 0x7EF1C88 VA: 0x7EF1C88
	|-HashSet.Enumerator<ResourceID>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF364C Offset: 0x7EF364C VA: 0x7EF364C
	|-HashSet.Enumerator<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF5E64 Offset: 0x7EF5E64 VA: 0x7EF5E64
	|-HashSet.Enumerator<ushort>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF70EC Offset: 0x7EF70EC VA: 0x7EF70EC
	|-HashSet.Enumerator<uint>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EF86D0 Offset: 0x7EF86D0 VA: 0x7EF86D0
	|-HashSet.Enumerator<ulong>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F00D9C Offset: 0x7F00D9C VA: 0x7F00D9C
	|-HashSet.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F093F4 Offset: 0x7F093F4 VA: 0x7F093F4
	|-HashSet.Enumerator<AdminAbuseChatHistoryFeed.StableKey>.System.Collections.IEnumerator.Reset
	*/
}
