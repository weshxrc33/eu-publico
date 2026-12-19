// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewTeamLabelDesc : IMessage // TypeDefIndex: 10278
{

	// Fields
	[ProtoMember(1)]
	public uint label_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string label_desc; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string label_icon; // 0x20
	[ProtoMember(4)]
	public bool is_default; // 0x28
	[ProtoMember(5)]
	public uint occupation_id; // 0x2C

	// Methods

	// RVA: 0x3DC0504 Offset: 0x3DC0504 VA: 0x3DC0504
	public void .ctor() { }

	// RVA: 0x3DC0578 Offset: 0x3DC0578 VA: 0x3DC0578 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
