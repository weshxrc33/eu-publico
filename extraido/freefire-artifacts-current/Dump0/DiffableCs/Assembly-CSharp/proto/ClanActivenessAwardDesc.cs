// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanActivenessAwardDesc : IMessage // TypeDefIndex: 10328
{

	// Fields
	[ProtoMember(1)]
	public EClan.ActivenessType activeness_type; // 0x10
	[ProtoMember(2)]
	public uint clan_level; // 0x14
	[ProtoMember(3)]
	public uint activeness_level; // 0x18
	[ProtoMember(4)]
	public uint activeness_value; // 0x1C
	[ProtoMember(5)]
	public List<AwardDesc> awards; // 0x20
	[ProtoMember(6)]
	public uint activeness_limit; // 0x28

	// Methods

	// RVA: 0x3DC2878 Offset: 0x3DC2878 VA: 0x3DC2878
	public void .ctor() { }

	// RVA: 0x3DC2904 Offset: 0x3DC2904 VA: 0x3DC2904 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
