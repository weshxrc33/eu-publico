// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameMasterInfo // TypeDefIndex: 7474
{

	// Fields
	[ProtoMember(1)]
	public bool is_gm; // 0x10
	[ProtoMember(2)]
	public GameMasterGMInfo gm; // 0x18
	[ProtoMember(3)]
	public byte[] preset_data; // 0x20
	[ProtoMember(4)]
	public List<GameMasterRewardInfo> reward_infos; // 0x28

	// Methods

	// RVA: 0x3A93570 Offset: 0x3A93570 VA: 0x3A93570
	public void .ctor() { }
}
