// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ItemIntimacyOverrideDesc : IMessage // TypeDefIndex: 10454
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string item_name; // 0x18
	[ProtoMember(3)]
	public uint item_intimacy_value; // 0x20

	// Methods

	// RVA: 0x3EC6310 Offset: 0x3EC6310 VA: 0x3EC6310
	public void .ctor() { }

	// RVA: 0x3EC6374 Offset: 0x3EC6374 VA: 0x3EC6374 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
