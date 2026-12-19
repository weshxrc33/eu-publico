// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RateAppSwitchDesc : IMessage // TypeDefIndex: 10612
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public bool ios_open; // 0x18
	[ProtoMember(3)]
	public bool gp_open; // 0x19
	[ProtoMember(4)]
	public bool huawei_open; // 0x1A
	[ProtoMember(5)]
	public bool xiaomi_open; // 0x1B
	[ProtoMember(6)]
	public uint game_mode1; // 0x1C
	[ProtoMember(7)]
	public uint rank1; // 0x20
	[ProtoMember(8)]
	public uint game_mode2; // 0x24
	[ProtoMember(9)]
	public uint rank2; // 0x28
	[ProtoMember(10)]
	public uint cd; // 0x2C

	// Methods

	// RVA: 0x3FBAA40 Offset: 0x3FBAA40 VA: 0x3FBAA40
	public void .ctor() { }

	// RVA: 0x3FBAAA4 Offset: 0x3FBAAA4 VA: 0x3FBAAA4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
