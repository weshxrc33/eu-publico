// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CrateTreasureGroupDesc : IMessage // TypeDefIndex: 10260
{

	// Fields
	[ProtoMember(1)]
	public uint group_id; // 0x10
	[ProtoMember(2)]
	public uint num_group; // 0x14
	[ProtoMember(3)]
	public bool is_repeatable; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string icon; // 0x20

	// Methods

	// RVA: 0x3DBE284 Offset: 0x3DBE284 VA: 0x3DBE284
	public void .ctor() { }

	// RVA: 0x3DBE2E8 Offset: 0x3DBE2E8 VA: 0x3DBE2E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
