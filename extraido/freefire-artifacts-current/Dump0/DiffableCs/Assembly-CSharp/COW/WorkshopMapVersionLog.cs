// Dll : Assembly-CSharp.dll
// Namespace: COW
internal static class WorkshopMapVersionLog // TypeDefIndex: 14424
{

	// Methods

	// RVA: 0x162A2C8 Offset: 0x162A2C8 VA: 0x162A2C8
	public static void Info(string action, string detail) { }

	// RVA: 0x162A410 Offset: 0x162A410 VA: 0x162A410
	public static void Warn(string action, string detail) { }

	// RVA: 0x162A54C Offset: 0x162A54C VA: 0x162A54C
	public static void RequestVersion(string context, SceneEditSlotInfo slot, long version, string reason) { }

	// RVA: 0x162A974 Offset: 0x162A974 VA: 0x162A974
	public static void Report(string scope, ulong targetId, string code, long version, bool sendOk) { }

	// RVA: 0x162AD00 Offset: 0x162AD00 VA: 0x162AD00
	public static void ReceiveHeader(EProtocol.Proto channel, uint cmd, uint ret) { }

	// RVA: 0x162AFE4 Offset: 0x162AFE4 VA: 0x162AFE4
	public static void Check(RoomCheckWorkshopMapVersionsNtf ntf) { }

	// RVA: 0x162B2C4 Offset: 0x162B2C4 VA: 0x162B2C4
	public static void HttpFailure(string api, string code, HttpErrorCode error, bool responsePresent) { }
}
