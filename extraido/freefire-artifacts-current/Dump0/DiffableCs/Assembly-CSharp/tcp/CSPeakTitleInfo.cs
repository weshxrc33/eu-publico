// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CSPeakTitleInfo : IMessage // TypeDefIndex: 2361
{

	// Fields
	[ProtoMember(1)]
	public uint title_cfg_id; // 0x10
	[ProtoMember(2)]
	public ulong leaderboard_id; // 0x18
	[ProtoMember(3)]
	public uint rank; // 0x20
	[ProtoMember(4)]
	public long expire_time; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string region; // 0x30

	// Methods

	// RVA: 0x2312CB4 Offset: 0x2312CB4 VA: 0x2312CB4
	public void .ctor() { }

	// RVA: 0x2312D18 Offset: 0x2312D18 VA: 0x2312D18 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
