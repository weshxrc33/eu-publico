// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUnlockHyperBookPageRes // TypeDefIndex: 9155
{

	// Fields
	[ProtoMember(1)]
	public uint book_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public ExchangeChangeData award; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] auto_sort_ids; // 0x20

	// Methods

	// RVA: 0x3CAD104 Offset: 0x3CAD104 VA: 0x3CAD104
	public void .ctor() { }
}
