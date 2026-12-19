// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ExtraPlayerDataForMatchResult // TypeDefIndex: 17860
{

	// Fields
	public ulong accountID; // 0x10
	public string nickName; // 0x18
	public bool isSamoAI; // 0x20
	public uint likedCount; // 0x24
	public bool hasLike; // 0x28
	public bool isFriend; // 0x29
	public bool isSelf; // 0x2A
	public bool hasAddFriend; // 0x2B
	public bool hasReport; // 0x2C
	public bool hasBlock; // 0x2D
	public bool hasInvite; // 0x2E
	public float inviteTimestamp; // 0x30
	public MatchLikeSource likeSource; // 0x34
	public string region; // 0x38
	public bool isSameTeam; // 0x40
	public List<SpectatorInteractionInfo> spectatorDataList; // 0x48
	public List<SpectatorInteractionInfo> MatchResultDataList; // 0x50

	// Methods

	// RVA: 0x249FAF8 Offset: 0x249FAF8 VA: 0x249FAF8
	public void .ctor() { }
}
