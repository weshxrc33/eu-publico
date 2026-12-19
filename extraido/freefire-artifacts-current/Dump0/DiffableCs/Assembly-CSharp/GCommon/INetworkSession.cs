// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface INetworkSession // TypeDefIndex: 39060
{

	// Methods

	//  Slot: 0
	public abstract bool IsConnected();

	//  Slot: 1
	public abstract void ForceToRecconnect();

	//  Slot: 2
	public abstract void GetUDPPackets(List<UDPMsgPacket> outPackets);

	//  Slot: 3
	public abstract void SetKeepAliveInterval(double interval);

	//  Slot: 4
	public abstract void SetSessionSecretKey(byte[] key);

	//  Slot: 5
	public abstract void ActivateSessionSecretKey(bool enable, bool cmdCipher);

	//  Slot: 6
	public abstract void Update();

	//  Slot: 7
	public abstract void Send(uint cmd, byte[] data, int byteCount, byte sendOption = 0);

	//  Slot: 8
	public abstract bool Connect(string serverAddr, int port, string proxyAddr = "", int proxyPort = 0, bool connectProxy = false);

	//  Slot: 9
	public abstract void Close(bool isSendNotification = true);

	//  Slot: 10
	public abstract void SaveLastPing();

	//  Slot: 11
	public abstract int GetLastPing();

	//  Slot: 12
	public abstract void OnNetworkChanged(PlatformUtility.NetworkCallbackStatus before, PlatformUtility.NetworkCallbackStatus after);

	//  Slot: 13
	public abstract AutoResetEvent ReceiveNewMsgSignal();

	//  Slot: 14
	public abstract void CloseReceiveNewMsgSignal();
}
