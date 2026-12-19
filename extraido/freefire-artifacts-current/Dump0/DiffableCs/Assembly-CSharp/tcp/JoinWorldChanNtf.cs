// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class JoinWorldChanNtf // TypeDefIndex: 1631
{

	// Fields
	[ProtoMember(1)]
	public ulong channel_id; // 0x10
	[ProtoMember(2)]
	public uint left_talk_times_default; // 0x18
	[ProtoMember(3)]
	public uint left_talk_times_fast; // 0x1C
	[ProtoMember(4)]
	public uint daily_msg_limit_default; // 0x20
	[ProtoMember(5)]
	public uint daily_msg_limit_fast; // 0x24
	[ProtoMember(6)]
	public bool enable_custom_msg; // 0x28
	[ProtoMember(7)]
	public uint level_limit; // 0x2C
	[ProtoMember(8)]
	public bool unbind_limit; // 0x30

	// Methods

	// RVA: 0x2200FCC Offset: 0x2200FCC VA: 0x2200FCC
	public void .ctor() { }
}
