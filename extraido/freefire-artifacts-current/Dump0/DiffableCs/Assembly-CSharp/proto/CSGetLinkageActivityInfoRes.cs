// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLinkageActivityInfoRes // TypeDefIndex: 8523
{

	// Fields
	[ProtoMember(1)]
	public uint day; // 0x10
	[ProtoMember(2)]
	public uint activity_id; // 0x14
	[ProtoMember(3)]
	public uint activity_type; // 0x18
	[ProtoMember(4)]
	public uint today_data; // 0x1C
	[ProtoMember(5)]
	public uint total_data; // 0x20
	[ProtoMember(6)]
	public EActivity.State state; // 0x24
	[ProtoMember(7)]
	public long timezone_offset_secs; // 0x28
	[ProtoMember(8)]
	public ulong global_ep_badges; // 0x30
	[ProtoMember(9)]
	public List<LinkageProcessRewards> process_rewards; // 0x38
	[ProtoMember(10)]
	[DefaultValue("")]
	public string cdn_url; // 0x40

	// Methods

	// RVA: 0x3C9A9A0 Offset: 0x3C9A9A0 VA: 0x3C9A9A0
	public void .ctor() { }
}
