// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanActiveShowDesc : IMessage // TypeDefIndex: 10329
{

	// Fields
	[ProtoMember(1)]
	public uint active_show_type; // 0x10
	[ProtoMember(2)]
	public uint range_down; // 0x14
	[ProtoMember(3)]
	public uint range_up; // 0x18

	// Methods

	// RVA: 0x3DC2B88 Offset: 0x3DC2B88 VA: 0x3DC2B88
	public void .ctor() { }

	// RVA: 0x3DC2B90 Offset: 0x3DC2B90 VA: 0x3DC2B90 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
