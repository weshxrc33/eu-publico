// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WishSettingDesc : IMessage // TypeDefIndex: 10888
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public bool is_open; // 0x18
	[ProtoMember(3)]
	public uint wish_max; // 0x1C
	[ProtoMember(4)]
	public uint end_time; // 0x20
	[ProtoMember(5)]
	public bool is_show_wish_value; // 0x24
	[ProtoMember(6)]
	public bool is_open_ranking; // 0x25
	[ProtoMember(7)]
	public uint ranking_number; // 0x28

	// Methods

	// RVA: 0x40A9A28 Offset: 0x40A9A28 VA: 0x40A9A28
	public void .ctor() { }

	// RVA: 0x40A9A8C Offset: 0x40A9A8C VA: 0x40A9A8C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
