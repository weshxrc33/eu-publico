// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ItemTagInfo : IMessage // TypeDefIndex: 7333
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public uint series_id; // 0x14
	[ProtoMember(3)]
	public uint num_id; // 0x18

	// Methods

	// RVA: 0x3A90974 Offset: 0x3A90974 VA: 0x3A90974
	public void .ctor() { }

	// RVA: 0x3A9097C Offset: 0x3A9097C VA: 0x3A9097C Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x3A90A18 Offset: 0x3A90A18 VA: 0x3A90A18
	public static ItemTagInfo op_Implicit(ItemTagInfo tcp) { }
}
