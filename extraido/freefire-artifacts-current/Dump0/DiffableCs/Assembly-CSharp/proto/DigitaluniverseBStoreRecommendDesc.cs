// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DigitaluniverseBStoreRecommendDesc // TypeDefIndex: 10587
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint reward_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string gopos_key; // 0x18
	[ProtoMember(4)]
	public uint gopos; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string sub_gopos; // 0x28
	[ProtoMember(6)]
	public long start_time; // 0x30
	[ProtoMember(7)]
	public long end_time; // 0x38
	[ProtoMember(8)]
	public uint default_options; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string des_key; // 0x48

	// Methods

	// RVA: 0x3FB9E68 Offset: 0x3FB9E68 VA: 0x3FB9E68
	public void .ctor() { }
}
