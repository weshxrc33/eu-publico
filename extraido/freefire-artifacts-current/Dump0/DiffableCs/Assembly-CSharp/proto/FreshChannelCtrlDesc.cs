// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FreshChannelCtrlDesc // TypeDefIndex: 10492
{

	// Fields
	[ProtoMember(1)]
	public bool enable; // 0x10
	[ProtoMember(2)]
	public uint channel_capacity; // 0x14
	[ProtoMember(3)]
	public uint daily_msg_limit_default; // 0x18
	[ProtoMember(4)]
	public uint daily_msg_limit_fast; // 0x1C
	[ProtoMember(5)]
	public bool enable_custom_msg; // 0x20
	[ProtoMember(6)]
	public uint level_limit; // 0x24
	[ProtoMember(7)]
	public bool unbind_limit; // 0x28

	// Methods

	// RVA: 0x3FB5738 Offset: 0x3FB5738 VA: 0x3FB5738
	public void .ctor() { }
}
