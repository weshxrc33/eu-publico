// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HuntingGroundLikePVERecords : IMessage // TypeDefIndex: 2356
{

	// Fields
	[ProtoMember(1)]
	public uint difficulty; // 0x10
	[ProtoMember(2)]
	public uint max_round; // 0x14
	[ProtoMember(3)]
	public long fastest_time; // 0x18
	[ProtoMember(4)]
	public uint max_damage; // 0x20
	[ProtoMember(5)]
	public uint total_score; // 0x24
	[ProtoMember(6)]
	public uint highest_score; // 0x28

	// Methods

	// RVA: 0x23126D4 Offset: 0x23126D4 VA: 0x23126D4
	public void .ctor() { }

	// RVA: 0x23126DC Offset: 0x23126DC VA: 0x23126DC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
