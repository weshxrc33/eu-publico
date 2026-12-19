// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchGameMasterRewardInfo // TypeDefIndex: 2319
{

	// Fields
	[ProtoMember(1)]
	public uint reward_id; // 0x10
	[ProtoMember(2)]
	public ulong cnt; // 0x18
	[ProtoMember(3)]
	public ulong limited_cnt; // 0x20
	[ProtoMember(4)]
	public long start_time; // 0x28
	[ProtoMember(5)]
	public long end_time; // 0x30

	// Methods

	// RVA: 0x22100E0 Offset: 0x22100E0 VA: 0x22100E0
	public void .ctor() { }
}
