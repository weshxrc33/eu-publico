// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WeaponPowerTitleInfo : IMessage // TypeDefIndex: 2357
{

	// Fields
	[ProtoMember(1)]
	public uint title_cfg_id; // 0x10
	[ProtoMember(2)]
	public ulong leaderboard_id; // 0x18
	[ProtoMember(3)]
	public uint weapon_id; // 0x20
	[ProtoMember(4)]
	public uint rank; // 0x24
	[ProtoMember(5)]
	public long expire_time; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string region; // 0x30

	// Methods

	// RVA: 0x23127D4 Offset: 0x23127D4 VA: 0x23127D4
	public void .ctor() { }

	// RVA: 0x2312838 Offset: 0x2312838 VA: 0x2312838 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
