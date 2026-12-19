// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLoginGetAccountInfoRes : IMessage // TypeDefIndex: 9552
{

	// Fields
	[ProtoMember(1)]
	public bool championship_is_in_blacklist; // 0x10
	[ProtoMember(2)]
	public CSGetActivityDescRes activity_res; // 0x18
	[ProtoMember(3)]
	public CSGetAdvertRes advert_res; // 0x20
	[ProtoMember(4)]
	public RankingTipsABTestDesc ranking_tips_ab_test_desc; // 0x28
	[ProtoMember(5)]
	public List<GameplayFeedbackDesc> gameplay_feedback_descs; // 0x30

	// Methods

	// RVA: 0x3DAE484 Offset: 0x3DAE484 VA: 0x3DAE484
	public void .ctor() { }

	// RVA: 0x3DAE510 Offset: 0x3DAE510 VA: 0x3DAE510 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
