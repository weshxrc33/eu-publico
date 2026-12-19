// Dll : protobuf-net.dll
// Namespace: ProtoBuf.Meta
[DefaultMember("Item")]
internal class BasicList : FastAccessContainer, IEnumerable // TypeDefIndex: 43543
{

	// Fields
	private static readonly BasicList.Node nil; // 0x0
	protected BasicList.Node head; // 0x10

	// Properties
	public object Item { get; }
	public int Count { get; }

	// Methods

	// RVA: 0x8C472C4 Offset: 0x8C472C4 VA: 0x8C472C4
	public void CopyTo(Array array, int offset) { }

	// RVA: 0x8C47328 Offset: 0x8C47328 VA: 0x8C47328 Slot: 5
	public int Add(object value) { }

	// RVA: 0x8C4394C Offset: 0x8C4394C VA: 0x8C4394C Slot: 4
	public object get_Item(int index) { }

	// RVA: 0x8C47540 Offset: 0x8C47540 VA: 0x8C47540
	public void Trim() { }

	// RVA: 0x8C43930 Offset: 0x8C43930 VA: 0x8C43930 Slot: 8
	public int get_Count() { }

	// RVA: 0x8C476D4 Offset: 0x8C476D4 VA: 0x8C476D4 Slot: 7
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x8C438D8 Offset: 0x8C438D8 VA: 0x8C438D8
	public BasicList.NodeEnumerator GetEnumerator() { }

	// RVA: 0x8C47768 Offset: 0x8C47768 VA: 0x8C47768 Slot: 6
	public int IndexOf(RuntimeTypeModel.MatchPredicate predicate, object ctx) { }

	// RVA: 0x8C478B4 Offset: 0x8C478B4 VA: 0x8C478B4
	internal int IndexOfReference(object instance) { }

	// RVA: 0x8C47974 Offset: 0x8C47974 VA: 0x8C47974
	internal bool Contains(object value) { }

	// RVA: 0x8C435C8 Offset: 0x8C435C8 VA: 0x8C435C8
	internal static BasicList GetContiguousGroups(int[] keys, object[] values) { }

	// RVA: 0x8C4688C Offset: 0x8C4688C VA: 0x8C4688C
	public void .ctor() { }

	// RVA: 0x8C47AE4 Offset: 0x8C47AE4 VA: 0x8C47AE4
	private static void .cctor() { }
}

// Dll : protobuf-net.dll
// Namespace: 
public struct NodeEnumerator : IEnumerator // TypeDefIndex: 43540
{

	// Fields
	private int position; // 0x0
	private readonly BasicList.Node node; // 0x8

	// Properties
	public object Current { get; }

	// Methods

	// RVA: 0x8C47758 Offset: 0x8C47758 VA: 0x8C47758
	internal void .ctor(BasicList.Node node) { }

	// RVA: 0x8C47CDC Offset: 0x8C47CDC VA: 0x8C47CDC Slot: 6
	private void System.Collections.IEnumerator.Reset() { }

	// RVA: 0x8C43910 Offset: 0x8C43910 VA: 0x8C43910 Slot: 5
	public object get_Current() { }

	// RVA: 0x8C43EF4 Offset: 0x8C43EF4 VA: 0x8C43EF4 Slot: 4
	public bool MoveNext() { }
}

// Dll : protobuf-net.dll
// Namespace: 
[DefaultMember("Item")]
internal sealed class Node // TypeDefIndex: 43541
{

	// Fields
	private readonly object[] data; // 0x10
	private int length; // 0x18

	// Properties
	public object Item { get; set; }
	public int Length { get; }

	// Methods

	// RVA: 0x8C46460 Offset: 0x8C46460 VA: 0x8C46460
	public object get_Item(int index) { }

	// RVA: 0x8C46568 Offset: 0x8C46568 VA: 0x8C46568
	public void set_Item(int index, object value) { }

	// RVA: 0x8C47538 Offset: 0x8C47538 VA: 0x8C47538
	public int get_Length() { }

	// RVA: 0x8C47BC0 Offset: 0x8C47BC0 VA: 0x8C47BC0
	internal void .ctor(object[] data, int length) { }

	// RVA: 0x8C466EC Offset: 0x8C466EC VA: 0x8C466EC
	public void RemoveLastWithMutate() { }

	// RVA: 0x8C47374 Offset: 0x8C47374 VA: 0x8C47374
	public BasicList.Node Append(object value) { }

	// RVA: 0x8C47578 Offset: 0x8C47578 VA: 0x8C47578
	public BasicList.Node Trim() { }

	// RVA: 0x8C47918 Offset: 0x8C47918 VA: 0x8C47918
	internal int IndexOfReference(object instance) { }

	// RVA: 0x8C47810 Offset: 0x8C47810 VA: 0x8C47810
	internal int IndexOf(RuntimeTypeModel.MatchPredicate predicate, object ctx) { }

	// RVA: 0x8C47300 Offset: 0x8C47300 VA: 0x8C47300
	internal void CopyTo(Array array, int offset) { }

	// RVA: 0x8C46780 Offset: 0x8C46780 VA: 0x8C46780
	internal void Clear() { }
}

// Dll : protobuf-net.dll
// Namespace: 
internal sealed class Group // TypeDefIndex: 43542
{

	// Fields
	public readonly int First; // 0x10
	public readonly BasicList Items; // 0x18

	// Methods

	// RVA: 0x8C47A18 Offset: 0x8C47A18 VA: 0x8C47A18
	public void .ctor(int first) { }
}
