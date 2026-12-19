// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BundleUpdateLocalDesc : IMessage // TypeDefIndex: 10235
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint award_unique_id; // 0x14
	[ProtoMember(3)]
	public EInventory.AwardType return_type; // 0x18
	[ProtoMember(4)]
	public uint return_id; // 0x1C
	[ProtoMember(5)]
	public uint return_num; // 0x20

	// Methods

	// RVA: 0x3DBCA40 Offset: 0x3DBCA40 VA: 0x3DBCA40
	public void .ctor() { }

	// RVA: 0x3DBCA48 Offset: 0x3DBCA48 VA: 0x3DBCA48 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
