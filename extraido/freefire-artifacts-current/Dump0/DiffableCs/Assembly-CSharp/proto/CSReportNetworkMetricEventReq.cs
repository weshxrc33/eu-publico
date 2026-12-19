// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSReportNetworkMetricEventReq // TypeDefIndex: 9178
{

	// Fields
	[ProtoMember(1)]
	public NetworkMetricEvent network_metric_event; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string network_detail; // 0x18
	[ProtoMember(3)]
	public uint match_mode; // 0x20
	[ProtoMember(4)]
	public uint game_mode; // 0x24
	[ProtoMember(5)]
	public uint group_mode; // 0x28
	[ProtoMember(6)]
	public uint map_id; // 0x2C

	// Methods

	// RVA: 0x3CAE754 Offset: 0x3CAE754 VA: 0x3CAE754
	public void .ctor() { }
}
