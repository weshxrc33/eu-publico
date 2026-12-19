// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterLand23BSettingRes // TypeDefIndex: 9367
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public WinterLand23BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<WinterLand23BDrawInfo> draw_awards; // 0x28
	[ProtoMember(5)]
	public List<AwardDesc> basic_awards; // 0x30
	[ProtoMember(6)]
	public List<AwardDesc> random_awards; // 0x38
	[ProtoMember(7)]
	public List<AwardDesc> big_prize_awards; // 0x40

	// Methods

	// RVA: 0x3CB3394 Offset: 0x3CB3394 VA: 0x3CB3394
	public void .ctor() { }
}
