// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class JoinGeneralChanNtf // TypeDefIndex: 1633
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
	public EChannel.ChannelType channel_type; // 0x2C

	// Methods

	// RVA: 0x2201058 Offset: 0x2201058 VA: 0x2201058
	public void .ctor() { }
}
