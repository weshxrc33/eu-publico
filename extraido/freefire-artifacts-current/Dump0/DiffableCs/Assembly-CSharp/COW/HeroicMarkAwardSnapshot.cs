// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class HeroicMarkAwardSnapshot // TypeDefIndex: 17259
{

	// Fields
	public readonly EHeroicMarkType Mode; // 0x10
	public readonly EHeroicMarkRankType Rank; // 0x14
	public readonly uint Before; // 0x18
	public readonly uint After; // 0x1C
	public readonly Nullable<uint> HeroicBefore; // 0x20
	public readonly Nullable<uint> MasterBefore; // 0x28
	public readonly Nullable<uint> GrandmasterBefore; // 0x30

	// Properties
	public bool IsValid { get; }

	// Methods

	// RVA: 0x218BEFC Offset: 0x218BEFC VA: 0x218BEFC
	public void .ctor(EHeroicMarkType mode, EHeroicMarkRankType rank, uint before, uint after, Nullable<uint> heroicBefore, Nullable<uint> masterBefore, Nullable<uint> grandmasterBefore) { }

	// RVA: 0x218BF64 Offset: 0x218BF64 VA: 0x218BF64
	public bool get_IsValid() { }

	// RVA: 0x218BFF4 Offset: 0x218BFF4 VA: 0x218BFF4
	public static HeroicMarkAwardSnapshot FromMatch(MatchIncome income) { }

	// RVA: 0x218C238 Offset: 0x218C238 VA: 0x218C238
	public static HeroicMarkAwardSnapshot FromGrandmaster(EHeroicMarkType mode, CSGetHeroicInfoRes response) { }
}
