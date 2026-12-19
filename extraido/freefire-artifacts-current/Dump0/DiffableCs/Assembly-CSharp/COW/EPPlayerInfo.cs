// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class EPPlayerInfo // TypeDefIndex: 26568
{

	// Fields
	public ulong userID; // 0x10
	public HMGPJFPFGNN playerID; // 0x18
	public string playerName; // 0x30
	public uint badgeCount; // 0x38
	public uint badgeId; // 0x3C
	public bool isAI; // 0x40
	public uint pinId; // 0x44
	public AvatarManager.GPLKFKCPKLO avatarData; // 0x48
	public uint role; // 0x50
	public BadgeInfoInGame BadgeInfoInGame; // 0x58
	public bool isFP; // 0x60

	// Methods

	// RVA: 0x4ADBBDC Offset: 0x4ADBBDC VA: 0x4ADBBDC
	public void .ctor(ulong uID, HMGPJFPFGNN pID, bool isBot, INDIHBDAAGN info, bool isReplay = false) { }

	// RVA: 0x4ADC09C Offset: 0x4ADC09C VA: 0x4ADC09C
	public void .ctor(ulong uID, HMGPJFPFGNN pID, bool isBot, AvatarManager.GPLKFKCPKLO avatar) { }

	// RVA: 0x4ADBFCC Offset: 0x4ADBFCC VA: 0x4ADBFCC
	public bool IsLocalPlayer() { }

	// RVA: 0x4ADC10C Offset: 0x4ADC10C VA: 0x4ADC10C
	public bool IsCelebrity() { }

	// RVA: 0x4ADC1C4 Offset: 0x4ADC1C4 VA: 0x4ADC1C4
	public bool IsFemale() { }

	// RVA: 0x4ADC2D4 Offset: 0x4ADC2D4 VA: 0x4ADC2D4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x4ADC3E8 Offset: 0x4ADC3E8 VA: 0x4ADC3E8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x4ADC44C Offset: 0x4ADC44C VA: 0x4ADC44C
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x4ADC454 Offset: 0x4ADC454 VA: 0x4ADC454
	public int <>iFixBaseProxy_GetHashCode() { }
}
