// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface ISessionHanlder // TypeDefIndex: 39099
{

	// Methods

	//  Slot: 0
	public abstract void OnConnected(bool result);

	//  Slot: 1
	public abstract void OnDisconnected(DisconnectedReason reason = 0);

	//  Slot: 2
	public abstract void OnPingSent(int lastSentTime);

	//  Slot: 3
	public abstract void OnPingReceiveTimeout();

	//  Slot: 4
	public abstract void OnReconnect();
}
