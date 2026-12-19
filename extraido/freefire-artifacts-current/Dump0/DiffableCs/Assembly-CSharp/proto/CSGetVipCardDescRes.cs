// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetVipCardDescRes : IMessage // TypeDefIndex: 8975
{

	// Fields
	[ProtoMember(1)]
	public List<VipCardDailyAwardDesc> daily_awards; // 0x10
	[ProtoMember(2)]
	public List<VipCardInitAwardDesc> init_awards; // 0x18
	[ProtoMember(3)]
	public List<VipCardDesc> descs; // 0x20
	[ProtoMember(5)]
	public List<VipCardRebateDesc> rebates; // 0x28
	[ProtoMember(6)]
	public uint resign_coins; // 0x30

	// Methods

	// RVA: 0x3CA63B0 Offset: 0x3CA63B0 VA: 0x3CA63B0
	public void .ctor() { }

	// RVA: 0x3CA6538 Offset: 0x3CA6538 VA: 0x3CA6538 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
