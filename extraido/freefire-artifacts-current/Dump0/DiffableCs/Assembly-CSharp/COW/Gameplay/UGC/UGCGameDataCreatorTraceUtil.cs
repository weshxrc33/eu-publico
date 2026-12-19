// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public static class UGCGameDataCreatorTraceUtil // TypeDefIndex: 32977
{

	// Fields
	private const int MaxRecordCount = 5;
	private const byte EncodeSeed = 90;

	// Methods

	[IDTag(1)]
	// RVA: 0x57C1108 Offset: 0x57C1108 VA: 0x57C1108
	public static void Apply(KLKGABNDALD runtimeData, uint slotID) { }

	[IDTag(0)]
	// RVA: 0x57C12B4 Offset: 0x57C12B4 VA: 0x57C12B4
	public static void Apply(KLKGABNDALD runtimeData, bool hasSourceTrace, UGCGameDataCreatorTrace sourceTrace) { }

	// RVA: 0x57C1DD4 Offset: 0x57C1DD4 VA: 0x57C1DD4
	public static bool TryExtractFromRuntimeBytes(byte[] runtimeBytes, out UGCGameDataCreatorTrace trace) { }

	// RVA: 0x57C11AC Offset: 0x57C11AC VA: 0x57C11AC
	private static bool TryExtractFromLocalRuntime(uint slotID, out UGCGameDataCreatorTrace trace) { }

	// RVA: 0x57C1F78 Offset: 0x57C1F78 VA: 0x57C1F78
	private static bool TryExtract(KLKGABNDALD runtimeData, out UGCGameDataCreatorTrace trace) { }

	// RVA: 0x57C1A58 Offset: 0x57C1A58 VA: 0x57C1A58
	private static DJFIBJDCDDC GetOrCreateOpenAttribute(KLKGABNDALD runtimeData) { }

	// RVA: 0x57C2250 Offset: 0x57C2250 VA: 0x57C2250
	private static DJFIBJDCDDC GetOpenAttribute(KLKGABNDALD runtimeData) { }

	// RVA: 0x57C18E8 Offset: 0x57C18E8 VA: 0x57C18E8
	private static ulong GetCurrentAccountId() { }

	// RVA: 0x57C1988 Offset: 0x57C1988 VA: 0x57C1988
	private static string BuildRecord(ulong accountId, ulong editTs) { }

	// RVA: 0x57C1C28 Offset: 0x57C1C28 VA: 0x57C1C28
	private static string Encode(string value) { }

	// RVA: 0x57C2384 Offset: 0x57C2384 VA: 0x57C2384
	private static string Decode(string value) { }

	// RVA: 0x57C25E4 Offset: 0x57C25E4 VA: 0x57C25E4
	private static byte GetKey(int index) { }
}
