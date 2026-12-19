// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUnlockHyperBookPageReq // TypeDefIndex: 9154
{

	// Fields
	[ProtoMember(1)]
	public uint book_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] auto_sort_ids; // 0x18

	// Methods

	// RVA: 0x3CAD0FC Offset: 0x3CAD0FC VA: 0x3CAD0FC
	public void .ctor() { }
}
