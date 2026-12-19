// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class StartMatchmakingContext : IEventContext // TypeDefIndex: 12343
{

	// Fields
	public readonly MatchmakingStartNtf Ntf; // 0x10
	public readonly bool HasNtf; // 0x18
	public readonly bool IsFirstGuideMatch; // 0x19
	public readonly bool HasIsFirstGuideMatch; // 0x1A
	public readonly bool IsFriendSpectate; // 0x1B
	public readonly bool HasIsFriendSpectate; // 0x1C
	public readonly uint GameMode; // 0x20
	public readonly bool HasGameMode; // 0x24
	public readonly uint MatchMode; // 0x28
	public readonly bool HasMatchMode; // 0x2C

	// Methods

	// RVA: 0x54049D4 Offset: 0x54049D4 VA: 0x54049D4
	public void .ctor(MatchmakingStartNtf ntf) { }

	// RVA: 0x5404AD4 Offset: 0x5404AD4 VA: 0x5404AD4
	public void .ctor(MatchmakingStartNtf ntf, bool isFirstGuideMatch, bool isFriendSpectate, uint gameMode, uint matchMode) { }

	// RVA: 0x5404A28 Offset: 0x5404A28 VA: 0x5404A28
	private void .ctor(MatchmakingStartNtf ntf, bool hasNtf, bool isFirstGuideMatch, bool hasIsFirstGuideMatch, bool isFriendSpectate, bool hasIsFriendSpectate, uint gameMode, bool hasGameMode, uint matchMode, bool hasMatchMode) { }
}
