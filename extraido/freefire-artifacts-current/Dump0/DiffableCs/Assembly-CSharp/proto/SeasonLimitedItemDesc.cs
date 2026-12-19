// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeasonLimitedItemDesc : IMessage // TypeDefIndex: 10986
{

	// Fields
	[ProtoMember(1)]
	public uint general_item_id; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x14
	[ProtoMember(3)]
	public List<PUint32KeyVal> season_item_ids; // 0x18

	// Methods

	// RVA: 0x40AE148 Offset: 0x40AE148 VA: 0x40AE148
	public void .ctor() { }

	// RVA: 0x40AE1D4 Offset: 0x40AE1D4 VA: 0x40AE1D4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
