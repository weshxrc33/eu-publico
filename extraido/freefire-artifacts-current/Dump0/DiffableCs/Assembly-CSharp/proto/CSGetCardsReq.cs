// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCardsReq // TypeDefIndex: 8229
{

	// Fields
	[ProtoMember(1)]
	public uint lottery_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] id_list; // 0x18

	// Methods

	// RVA: 0x3BAD588 Offset: 0x3BAD588 VA: 0x3BAD588
	public void .ctor() { }
}
