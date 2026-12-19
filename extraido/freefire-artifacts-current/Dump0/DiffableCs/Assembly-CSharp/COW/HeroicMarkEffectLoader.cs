// Dll : Assembly-CSharp.dll
// Namespace: COW
internal static class HeroicMarkEffectLoader // TypeDefIndex: 17260
{

	// Fields
	private const float LoopReferenceIconOffsetY = 20;
	private const int LoopReferenceIconDepth = 4;

	// Methods

	// RVA: 0x218C3B4 Offset: 0x218C3B4 VA: 0x218C3B4
	public static GameObject LoadIn(EHeroicMarkRankType rank, Transform parent) { }

	// RVA: 0x218C954 Offset: 0x218C954 VA: 0x218C954
	public static GameObject LoadLoop(EHeroicMarkRankType rank, EHeroicMarkType mode, Transform parent) { }

	// RVA: 0x218C560 Offset: 0x218C560 VA: 0x218C560
	private static ResourceID GetInResource(EHeroicMarkRankType rank) { }

	// RVA: 0x218CABC Offset: 0x218CABC VA: 0x218CABC
	private static ResourceID GetLoopResource(EHeroicMarkRankType rank, EHeroicMarkType mode) { }

	// RVA: 0x218CCC4 Offset: 0x218CCC4 VA: 0x218CCC4
	public static void FitLoopToIcon(GameObject instance, UIWidget icon, float scale, bool useLoopRootTransform = false) { }

	// RVA: 0x218C43C Offset: 0x218C43C VA: 0x218C43C
	private static bool IsValidRank(EHeroicMarkRankType rank) { }

	// RVA: 0x218C670 Offset: 0x218C670 VA: 0x218C670
	private static GameObject Load(ResourceID resourceId, Transform parent) { }

	// RVA: 0x218D008 Offset: 0x218D008 VA: 0x218D008
	public static void Release(GameObject instance) { }
}
