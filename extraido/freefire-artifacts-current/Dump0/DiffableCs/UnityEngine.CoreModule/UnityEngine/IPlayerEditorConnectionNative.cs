// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
internal interface IPlayerEditorConnectionNative // TypeDefIndex: 42384
{

	// Methods

	//  Slot: 0
	public abstract void Initialize();

	//  Slot: 1
	public abstract void DisconnectAll();

	//  Slot: 2
	public abstract void SendMessage(Guid messageId, byte[] data, int playerId);

	//  Slot: 3
	public abstract bool TrySendMessage(Guid messageId, byte[] data, int playerId);

	//  Slot: 4
	public abstract void Poll();

	//  Slot: 5
	public abstract void RegisterInternal(Guid messageId);

	//  Slot: 6
	public abstract void UnregisterInternal(Guid messageId);

	//  Slot: 7
	public abstract bool IsConnected();
}
