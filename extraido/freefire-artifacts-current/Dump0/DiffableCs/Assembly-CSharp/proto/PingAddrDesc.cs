// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PingAddrDesc : IMessage // TypeDefIndex: 8296
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string tcp_ip; // 0x10
	[ProtoMember(2)]
	public bool is_traceroute; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string udp_ip_port; // 0x20

	// Methods

	// RVA: 0x3BB30AC Offset: 0x3BB30AC VA: 0x3BB30AC
	public void .ctor() { }

	// RVA: 0x3BB3120 Offset: 0x3BB3120 VA: 0x3BB3120 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
