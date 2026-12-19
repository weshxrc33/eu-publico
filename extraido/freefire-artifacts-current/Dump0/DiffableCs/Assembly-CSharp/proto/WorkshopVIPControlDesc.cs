// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopVIPControlDesc // TypeDefIndex: 10702
{

	// Fields
	[ProtoMember(1)]
	public bool available_weekly_vip; // 0x10
	[ProtoMember(2)]
	public uint weekly_vip_price_show; // 0x14
	[ProtoMember(3)]
	public bool available_monthly_vip; // 0x18
	[ProtoMember(4)]
	public uint monthly_vip_price_show; // 0x1C
	[ProtoMember(5)]
	public bool available_benefit1; // 0x20
	[ProtoMember(6)]
	public bool available_benefit2; // 0x21
	[ProtoMember(7)]
	public bool available_benefit3; // 0x22
	[ProtoMember(8)]
	public long auto_deduction_start_time; // 0x28
	[ProtoMember(9)]
	public long auto_deduction_end_time; // 0x30

	// Methods

	// RVA: 0x3FBE09C Offset: 0x3FBE09C VA: 0x3FBE09C
	public void .ctor() { }
}
