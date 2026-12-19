// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SingleDrawReward // TypeDefIndex: 6801
{

	// Fields
	[ProtoMember(1)]
	public uint draw_counter; // 0x10
	[ProtoMember(2)]
	public List<ExchangedAward> lottery_goods; // 0x18
	[ProtoMember(3)]
	public List<ExchangedAward> reward_goods; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string err_msg; // 0x28

	// Methods

	// RVA: 0x3A87784 Offset: 0x3A87784 VA: 0x3A87784
	public void .ctor() { }
}
