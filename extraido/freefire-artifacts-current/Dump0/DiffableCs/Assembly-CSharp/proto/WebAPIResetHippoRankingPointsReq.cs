// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WebAPIResetHippoRankingPointsReq // TypeDefIndex: 9078
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string lock_region; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public uint reason; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string ban_type; // 0x28

	// Methods

	// RVA: 0x3CAB684 Offset: 0x3CAB684 VA: 0x3CAB684
	public void .ctor() { }
}
