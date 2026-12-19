// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FastGroupInvite : FastMessage // TypeDefIndex: 25541
{

	// Fields
	public ulong GroupID; // 0x18
	public uint Group; // 0x20
	public uint[] Map; // 0x28
	public uint Game; // 0x30
	public uint Match; // 0x34
	public uint MemberNum; // 0x38
	public uint RequireRankMin; // 0x3C
	public uint RequireRankMax; // 0x40
	public uint CSSpecialModeEventId; // 0x44
	public string GroupTag; // 0x48
	public string SecretCode; // 0x50
	public string RecruitCode; // 0x58
	public FastGroupInvite.EGameBuffIconType showGameBuf; // 0x60
	public bool hasLuckyBuf; // 0x64
	public bool hasMapBonus; // 0x65

	// Methods

	// RVA: 0x4740234 Offset: 0x4740234 VA: 0x4740234
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGameBuffIconType // TypeDefIndex: 25540
{

	// Fields
	public int value__; // 0x0
	public const FastGroupInvite.EGameBuffIconType None = 0;
	public const FastGroupInvite.EGameBuffIconType SocialBuff = 1;
	public const FastGroupInvite.EGameBuffIconType CallBackBuff = 2;
}
