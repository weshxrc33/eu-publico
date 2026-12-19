// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingActivityConfig : IMessage // TypeDefIndex: 10352
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string start_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string end_time; // 0x20
	[ProtoMember(4)]
	public ERanking.ActivityType activity_type; // 0x28
	[ProtoMember(101)]
	public uint start_timestamp; // 0x2C
	[ProtoMember(102)]
	public uint end_timestamp; // 0x30

	// Methods

	// RVA: 0x3EBC744 Offset: 0x3EBC744 VA: 0x3EBC744
	public void .ctor() { }

	// RVA: 0x3EBC7C8 Offset: 0x3EBC7C8 VA: 0x3EBC7C8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
