// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BroadcastMessage // TypeDefIndex: 8183
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string nickname; // 0x10
	[ProtoMember(2)]
	public EAnnouncement.NavigationType navigation_type; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string source; // 0x20
	[ProtoMember(4)]
	public uint item_id; // 0x28
	[ProtoMember(5)]
	public long time_stamp; // 0x30
	[ProtoMember(6)]
	public uint source_id; // 0x38
	[ProtoMember(7)]
	public uint left_expire_time; // 0x3C

	// Methods

	// RVA: 0x3BA96F0 Offset: 0x3BA96F0 VA: 0x3BA96F0
	public void .ctor() { }
}
