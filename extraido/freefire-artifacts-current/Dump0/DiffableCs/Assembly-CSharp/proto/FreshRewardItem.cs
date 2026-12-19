// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FreshRewardItem // TypeDefIndex: 8496
{

	// Fields
	[ProtoMember(1)]
	public uint day; // 0x10
	[ProtoMember(2)]
	public bool if_signed; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> signin_awards; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string tab_cdn_url; // 0x20
	[ProtoMember(5)]
	public uint achievement_id; // 0x28
	public bool IsAllMissionRewardsFinished; // 0x2C
	public bool IsAllRewardsClaimed; // 0x2D
	public bool HasMissionRewardsToClaim; // 0x2E
	public int NormalMissionHasFinishedCount; // 0x30

	// Methods

	// RVA: 0x3C99F0C Offset: 0x3C99F0C VA: 0x3C99F0C
	public void .ctor() { }
}
