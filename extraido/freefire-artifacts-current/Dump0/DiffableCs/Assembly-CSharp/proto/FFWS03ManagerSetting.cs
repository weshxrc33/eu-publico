// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWS03ManagerSetting // TypeDefIndex: 8758
{

	// Fields
	[ProtoMember(1)]
	public List<FFWSCharacterDesc> character_desc; // 0x10
	[ProtoMember(2)]
	public List<FFWSMatchRewardsDesc> match_rewards_desc; // 0x18
	[ProtoMember(3)]
	public List<FFWSTargetDesc> target_desc; // 0x20
	[ProtoMember(4)]
	public List<FFWSMatchDesc> match_desc; // 0x28
	[ProtoMember(5)]
	public FFWSTrainDesc train_desc; // 0x30

	// Methods

	// RVA: 0x3CA1240 Offset: 0x3CA1240 VA: 0x3CA1240
	public void .ctor() { }
}
