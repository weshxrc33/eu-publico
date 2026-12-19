// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSTargetDesc // TypeDefIndex: 10632
{

	// Fields
	[ProtoMember(1)]
	public EMiniGame.FFWS03ManagerStageType stage_type; // 0x10
	[ProtoMember(2)]
	public uint target; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x18
	[ProtoMember(4)]
	public uint pre_target; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string key; // 0x28

	// Methods

	// RVA: 0x3FBB960 Offset: 0x3FBB960 VA: 0x3FBB960
	public void .ctor() { }
}
