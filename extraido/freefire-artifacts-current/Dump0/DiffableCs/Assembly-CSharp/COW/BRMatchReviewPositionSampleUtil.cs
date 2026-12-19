// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class BRMatchReviewPositionSampleUtil // TypeDefIndex: 16087
{

	// Fields
	private const int SAMPLE_TO_WORLD_INT_SCALE = 10;

	// Methods

	// RVA: 0x1C220E4 Offset: 0x1C220E4 VA: 0x1C220E4
	public static int ToWorldIntX(NIGGAIFLDLO pos) { }

	// RVA: 0x1C22158 Offset: 0x1C22158 VA: 0x1C22158
	public static int ToWorldIntZ(NIGGAIFLDLO pos) { }

	// RVA: 0x1C221CC Offset: 0x1C221CC VA: 0x1C221CC
	public static bool IsFromFake(NIGGAIFLDLO pos) { }

	// RVA: 0x1C22240 Offset: 0x1C22240 VA: 0x1C22240
	public static byte ToShortPlayerID(uint playerID) { }

	// RVA: 0x1C22298 Offset: 0x1C22298 VA: 0x1C22298
	public static uint ToFullPlayerID(NIGGAIFLDLO pos, Dictionary<byte, uint> shortToFullPlayerId) { }

	[IDTag(1)]
	// RVA: 0x1C2238C Offset: 0x1C2238C VA: 0x1C2238C
	public static Dictionary<byte, uint> BuildShortToFullPlayerIDMap(LIPMBAIFHEG matchData) { }

	[IDTag(0)]
	// RVA: 0x1C22400 Offset: 0x1C22400 VA: 0x1C22400
	public static Dictionary<byte, uint> BuildShortToFullPlayerIDMap(List<LFHPFJJAJGN> teams) { }
}
