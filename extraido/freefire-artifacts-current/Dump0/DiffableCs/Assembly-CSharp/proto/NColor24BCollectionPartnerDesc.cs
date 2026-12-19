// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NColor24BCollectionPartnerDesc // TypeDefIndex: 10920
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public long start_timestamp; // 0x18
	[ProtoMember(3)]
	public long end_timestamp; // 0x20
	[ProtoMember(4)]
	public uint go_pos; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string sub_go_pos; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string local_ntf_content; // 0x38
	[ProtoMember(7)]
	public uint partner_type; // 0x40
	[ProtoMember(8)]
	public uint go_pos_progress_value; // 0x44

	// Methods

	// RVA: 0x40ABB94 Offset: 0x40ABB94 VA: 0x40ABB94
	public void .ctor() { }
}
