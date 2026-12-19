// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FlashStoreDesc // TypeDefIndex: 10420
{

	// Fields
	[ProtoMember(1)]
	public uint flash_store_activity_id; // 0x10
	[ProtoMember(2)]
	public long start_time; // 0x18
	[ProtoMember(3)]
	public long end_time; // 0x20
	[ProtoMember(4)]
	public uint flash_store_id; // 0x28
	[ProtoMember(5)]
	public uint flash_gem_id; // 0x2C
	[ProtoMember(6)]
	public List<FlashStorePeriodInfo> period_infos; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string store_title_url; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string mission_title_url; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string language; // 0x48

	// Methods

	// RVA: 0x3EC3CBC Offset: 0x3EC3CBC VA: 0x3EC3CBC
	public void .ctor() { }
}
