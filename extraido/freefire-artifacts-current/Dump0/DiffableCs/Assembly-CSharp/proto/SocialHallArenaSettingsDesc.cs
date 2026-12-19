// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SocialHallArenaSettingsDesc // TypeDefIndex: 11123
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string start_time; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string end_time; // 0x18
	[ProtoMember(3)]
	public long start_timestamp; // 0x20
	[ProtoMember(4)]
	public long end_timestamp; // 0x28
	[ProtoMember(5)]
	public uint period_time; // 0x30
	[ProtoMember(6)]
	public uint title_winstreak; // 0x34

	// Methods

	// RVA: 0x41B201C Offset: 0x41B201C VA: 0x41B201C
	public void .ctor() { }
}
