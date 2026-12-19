// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVELeaderboardMailInfo : IMessage // TypeDefIndex: 6632
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string start_time; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string end_time; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x20
	[ProtoMember(4)]
	public uint position; // 0x24

	// Methods

	// RVA: 0x398BE90 Offset: 0x398BE90 VA: 0x398BE90
	public void .ctor() { }

	// RVA: 0x398BF04 Offset: 0x398BF04 VA: 0x398BF04 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
