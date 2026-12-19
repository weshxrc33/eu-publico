// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LevelRewardsDesc // TypeDefIndex: 10353
{

	// Fields
	[ProtoMember(1)]
	public uint target_level; // 0x10
	[ProtoMember(2)]
	public List<AwardDesc> awards; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string award_show; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string award_icon; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string award_icon_big; // 0x30
	[ProtoMember(6)]
	public List<ExchangedAward> exchange_awards; // 0x38
	[ProtoMember(7)]
	public AwardDesc display_fresh_awards; // 0x40

	// Methods

	// RVA: 0x3EBC8E4 Offset: 0x3EBC8E4 VA: 0x3EBC8E4
	public void .ctor() { }
}
