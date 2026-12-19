// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/PlayerConnection/PlayerConnectionInternal.bindings.h")]
internal class PlayerConnectionInternal : IPlayerEditorConnectionNative // TypeDefIndex: 42385
{

	// Methods

	// RVA: 0x8D95994 Offset: 0x8D95994 VA: 0x8D95994 Slot: 6
	private void UnityEngine.IPlayerEditorConnectionNative.SendMessage(Guid messageId, byte[] data, int playerId) { }

	// RVA: 0x8D95B30 Offset: 0x8D95B30 VA: 0x8D95B30 Slot: 7
	private bool UnityEngine.IPlayerEditorConnectionNative.TrySendMessage(Guid messageId, byte[] data, int playerId) { }

	// RVA: 0x8D95CCC Offset: 0x8D95CCC VA: 0x8D95CCC Slot: 8
	private void UnityEngine.IPlayerEditorConnectionNative.Poll() { }

	// RVA: 0x8D95D4C Offset: 0x8D95D4C VA: 0x8D95D4C Slot: 9
	private void UnityEngine.IPlayerEditorConnectionNative.RegisterInternal(Guid messageId) { }

	// RVA: 0x8D95E3C Offset: 0x8D95E3C VA: 0x8D95E3C Slot: 10
	private void UnityEngine.IPlayerEditorConnectionNative.UnregisterInternal(Guid messageId) { }

	// RVA: 0x8D95F2C Offset: 0x8D95F2C VA: 0x8D95F2C Slot: 4
	private void UnityEngine.IPlayerEditorConnectionNative.Initialize() { }

	// RVA: 0x8D95FAC Offset: 0x8D95FAC VA: 0x8D95FAC Slot: 11
	private bool UnityEngine.IPlayerEditorConnectionNative.IsConnected() { }

	// RVA: 0x8D9602C Offset: 0x8D9602C VA: 0x8D9602C Slot: 5
	private void UnityEngine.IPlayerEditorConnectionNative.DisconnectAll() { }

	[FreeFunction("PlayerConnection_Bindings::IsConnected")]
	// RVA: 0x8D95FEC Offset: 0x8D95FEC VA: 0x8D95FEC
	private static bool IsConnected() { }

	[FreeFunction("PlayerConnection_Bindings::Initialize")]
	// RVA: 0x8D95F6C Offset: 0x8D95F6C VA: 0x8D95F6C
	private static void Initialize() { }

	[FreeFunction("PlayerConnection_Bindings::RegisterInternal")]
	// RVA: 0x8D95DEC Offset: 0x8D95DEC VA: 0x8D95DEC
	private static void RegisterInternal(string messageId) { }

	[FreeFunction("PlayerConnection_Bindings::UnregisterInternal")]
	// RVA: 0x8D95EDC Offset: 0x8D95EDC VA: 0x8D95EDC
	private static void UnregisterInternal(string messageId) { }

	[FreeFunction("PlayerConnection_Bindings::SendMessage")]
	// RVA: 0x8D95AC4 Offset: 0x8D95AC4 VA: 0x8D95AC4
	private static void SendMessage(string messageId, byte[] data, int playerId) { }

	[FreeFunction("PlayerConnection_Bindings::TrySendMessage")]
	// RVA: 0x8D95C60 Offset: 0x8D95C60 VA: 0x8D95C60
	private static bool TrySendMessage(string messageId, byte[] data, int playerId) { }

	[FreeFunction("PlayerConnection_Bindings::PollInternal")]
	// RVA: 0x8D95D0C Offset: 0x8D95D0C VA: 0x8D95D0C
	private static void PollInternal() { }

	[FreeFunction("PlayerConnection_Bindings::DisconnectAll")]
	// RVA: 0x8D9606C Offset: 0x8D9606C VA: 0x8D9606C
	private static void DisconnectAll() { }

	// RVA: 0x8D960AC Offset: 0x8D960AC VA: 0x8D960AC
	public void .ctor() { }
}
