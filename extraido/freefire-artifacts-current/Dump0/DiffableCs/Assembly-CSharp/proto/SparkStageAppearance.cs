// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SparkStageAppearance : IMessage // TypeDefIndex: 7419
{

	// Fields
	[ProtoMember(1)]
	public uint stage_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] appearance_item_ids; // 0x18

	// Methods

	// RVA: 0x3A92500 Offset: 0x3A92500 VA: 0x3A92500
	public void .ctor() { }

	// RVA: 0x3A92508 Offset: 0x3A92508 VA: 0x3A92508 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
