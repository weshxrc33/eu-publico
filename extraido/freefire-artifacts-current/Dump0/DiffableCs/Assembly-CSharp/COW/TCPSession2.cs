// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TCPSession2 // TypeDefIndex: 32112
{

	// Fields
	public const int CONNECT_NONE = 1;
	public const int CONNECT_PENDING = 2;
	public const int CONNECT_OK = 3;
	public const int CONNECT_FAILED = 4;
	private int m_ConnectState; // 0x10
	private TCPSession2.CloseState m_CloseState; // 0x14
	private object m_HasExceptionLock; // 0x18
	private bool m_HasExcepetion; // 0x20
	public Action<bool> OnSocketConnected; // 0x28
	public Action OnException; // 0x30
	private TcpClient m_TCPClient; // 0x38
	private NetworkByteStream m_RecvBuffer; // 0x40
	private MemoryStream m_RecvRemainingBuffer; // 0x48
	private double m_KeepAliveInterval; // 0x50
	private double m_MaxDeactiveTime; // 0x58
	private object m_LastAliveTimeLock; // 0x60
	private double m_LastAliveTime; // 0x68
	private Thread m_KeepAliveThread; // 0x70
	private Thread m_RecvThread; // 0x78
	private Thread m_SendThread; // 0x80
	private AutoResetEvent m_NotifySendEvent; // 0x88
	private int m_ReceiveBufferSize; // 0x90
	private int m_SendBufferSize; // 0x94
	private bool m_UTCTime; // 0x98
	private string m_Token; // 0xA0
	private string m_ServerAddr; // 0xA8
	private int m_ServerPort; // 0xB0
	public bool NeedInitWatermark; // 0xB4
	private bool m_WatermarkEnabled; // 0xB5
	private string m_WatermarkKey; // 0xB8
	private uint m_InitSignTimestamp; // 0xC0
	private Queue<TCPMsgPacket> m_SendPacketQueue; // 0xC8
	private Queue<TCPMsgPacket> m_RecvPacketQueue; // 0xD0
	private AesManaged m_Aes; // 0xD8
	private string m_LogTag; // 0xE0
	private bool m_ApplicationPaused; // 0xE8
	private double m_ApplicationPausedStartTime; // 0xF0
	private string m_LastExceptionMessage; // 0xF8
	public TCPSession2.UnSerializeHandler TCPUnSerializeHandler; // 0x100
	private AccessValidInfo m_AccessValidInfo; // 0x108
	private TCPSession2.RecvBlockingState m_RecvBlockingState; // 0x110

	// Methods

	// RVA: 0x551E068 Offset: 0x551E068 VA: 0x551E068
	public void SetInitWatermark(bool enabled, string key) { }

	// RVA: 0x551DB58 Offset: 0x551DB58 VA: 0x551DB58
	public void .ctor(string token, string tag, AccessValidInfo accessValidInfo) { }

	// RVA: 0x551DF54 Offset: 0x551DF54 VA: 0x551DF54
	public void OpenUTCTime(bool state) { }

	// RVA: 0x5522018 Offset: 0x5522018 VA: 0x5522018
	private AesManaged CreateAes(byte[] key, byte[] iv) { }

	// RVA: 0x551E180 Offset: 0x551E180 VA: 0x551E180
	public string ConsumeLastExceptionMessage() { }

	// RVA: 0x55221A8 Offset: 0x55221A8 VA: 0x55221A8
	private void RecordLastException(string message) { }

	// RVA: 0x551E738 Offset: 0x551E738 VA: 0x551E738
	public bool Connect(string serverAddr, int port) { }

	// RVA: 0x5522344 Offset: 0x5522344 VA: 0x5522344
	private void OnConnected(IAsyncResult ar) { }

	// RVA: 0x55219E4 Offset: 0x55219E4 VA: 0x55219E4
	public bool Connected() { }

	// RVA: 0x5521AD0 Offset: 0x5521AD0 VA: 0x5521AD0
	public bool ConnectPending() { }

	// RVA: 0x5521514 Offset: 0x5521514 VA: 0x5521514
	public bool Closed() { }

	// RVA: 0x5521EF0 Offset: 0x5521EF0 VA: 0x5521EF0
	public TCPSession2.CloseState GetCloseState() { }

	// RVA: 0x551F110 Offset: 0x551F110 VA: 0x551F110
	public void Send(uint cmd, byte[] data, int byteCount, byte region) { }

	// RVA: 0x551FB94 Offset: 0x551FB94 VA: 0x551FB94
	public void GetTCPPackets(Queue<TCPMsgPacket> outPackets) { }

	// RVA: 0x5521058 Offset: 0x5521058 VA: 0x5521058
	public void Close() { }

	// RVA: 0x552319C Offset: 0x552319C VA: 0x552319C
	private void OnSendDataThread() { }

	// RVA: 0x5523C34 Offset: 0x5523C34 VA: 0x5523C34
	private void OnRecvDataThread() { }

	// RVA: 0x5525004 Offset: 0x5525004 VA: 0x5525004
	private void OnKeepAliveThread() { }

	// RVA: 0x5522E10 Offset: 0x5522E10 VA: 0x5522E10
	public byte[] Encrypt(AesManaged aes, byte[] data) { }

	// RVA: 0x5522210 Offset: 0x5522210 VA: 0x5522210
	private void LogFormat(string format, object[] args) { }

	// RVA: 0x5521B98 Offset: 0x5521B98 VA: 0x5521B98
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x5524F90 Offset: 0x5524F90 VA: 0x5524F90
	private double GetNowTimeS() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CloseState // TypeDefIndex: 32109
{

	// Fields
	public int value__; // 0x0
	public const TCPSession2.CloseState None = 0;
	public const TCPSession2.CloseState CloseRequested = 1;
	public const TCPSession2.CloseState Closed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UnSerializeHandler : MulticastDelegate // TypeDefIndex: 32110
{

	// Methods

	// RVA: 0x551DD88 Offset: 0x551DD88 VA: 0x551DD88
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x5525FA8 Offset: 0x5525FA8 VA: 0x5525FA8 Slot: 13
	public virtual void Invoke(TCPMsgPacket packet);

	// RVA: 0x5525FBC Offset: 0x5525FBC VA: 0x5525FBC Slot: 14
	public virtual IAsyncResult BeginInvoke(TCPMsgPacket packet, AsyncCallback callback, object object);

	// RVA: 0x552600C Offset: 0x552600C VA: 0x552600C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RecvBlockingState // TypeDefIndex: 32111
{

	// Fields
	public bool IsBlocking; // 0x10

	// Methods

	// RVA: 0x5522E08 Offset: 0x5522E08 VA: 0x5522E08
	public void .ctor() { }
}
