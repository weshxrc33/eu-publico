// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityESportsDesc : IMessage // TypeDefIndex: 11129
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string esports_url; // 0x10
	[ProtoMember(2)]
	public bool is_open; // 0x18
	[ProtoMember(3)]
	public uint cache_time; // 0x1C
	[DefaultValue("")]
	[ProtoMember(4)]
	public string api_token; // 0x20

	// Methods

	// RVA: 0x41B2394 Offset: 0x41B2394 VA: 0x41B2394
	public void .ctor() { }

	// RVA: 0x41B2408 Offset: 0x41B2408 VA: 0x41B2408 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
