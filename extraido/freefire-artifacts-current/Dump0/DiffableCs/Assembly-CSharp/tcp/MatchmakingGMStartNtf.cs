// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchmakingGMStartNtf // TypeDefIndex: 1991
{

	// Fields
	[ProtoMember(1)]
	public EMatch.GMEntryType entry_type; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint match_mode; // 0x18
	[ProtoMember(4)]
	public uint group_mode; // 0x1C
	[ProtoMember(5)]
	public uint map_id; // 0x20
	[ProtoMember(6)]
	public uint difficulty; // 0x24

	// Methods

	// RVA: 0x220B060 Offset: 0x220B060 VA: 0x220B060
	public void .ctor() { }
}
