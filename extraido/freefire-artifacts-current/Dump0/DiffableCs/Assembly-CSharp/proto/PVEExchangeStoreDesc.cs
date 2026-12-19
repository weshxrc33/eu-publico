// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVEExchangeStoreDesc : IMessage // TypeDefIndex: 10425
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint commodity_id; // 0x14
	[ProtoMember(3)]
	public uint store_type; // 0x18

	// Methods

	// RVA: 0x3EC40DC Offset: 0x3EC40DC VA: 0x3EC40DC
	public void .ctor() { }

	// RVA: 0x3EC40E4 Offset: 0x3EC40E4 VA: 0x3EC40E4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
