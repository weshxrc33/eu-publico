// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
internal static class UGCInGameWardrobeEvents // TypeDefIndex: 38453
{

	// Methods

	// RVA: 0x6FECFD4 Offset: 0x6FECFD4 VA: 0x6FECFD4
	public static void Tap(UIHUDUGC_WardrobeCollectionType type, List<uint> ids) { }

	// RVA: 0x6FEA610 Offset: 0x6FEA610 VA: 0x6FEA610
	public static void Confirm(UIHUDUGC_WardrobeCollectionType type, List<uint> ids, bool succeeded) { }

	// RVA: 0x6FED380 Offset: 0x6FED380 VA: 0x6FED380
	public static void Download(UIHUDUGC_WardrobeCollectionType type, List<uint> ids, int statusCode) { }

	// RVA: 0x6FED654 Offset: 0x6FED654 VA: 0x6FED654
	public static void DropEmote(uint id, uint slot) { }

	// RVA: 0x6FED1FC Offset: 0x6FED1FC VA: 0x6FED1FC
	private static void Dispatch(int eventID, object[] args) { }
}
