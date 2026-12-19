// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseEmoteReq // TypeDefIndex: 7779
{

	// Fields
	[ProtoMember(3)]
	public ulong group_id; // 0x10
	[ProtoMember(4)]
	public ulong room_id; // 0x18
	[ProtoMember(6)]
	public List<ChoosedEmote> choosed_emotes; // 0x20
	[ProtoMember(7)]
	public ulong shard_key; // 0x28
	[ProtoMember(8)]
	public uint game_mode; // 0x30

	// Methods

	// RVA: 0x3A9B080 Offset: 0x3A9B080 VA: 0x3A9B080
	public void .ctor() { }
}
