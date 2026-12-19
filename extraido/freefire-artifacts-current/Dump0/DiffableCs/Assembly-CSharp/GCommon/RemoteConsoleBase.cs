// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class RemoteConsoleBase : MonoBehaviour // TypeDefIndex: 38968
{

	// Fields
	public static RemoteConsoleBase instance; // 0x0
	private UdpClient m_UDPClient; // 0x20
	private TcpClient m_TCPClient; // 0x28
	private TcpListener m_TCPListener; // 0x30
	private readonly object m_TCPClientLock; // 0x38
	private int m_TCPConnectionVersion; // 0x40
	private Thread m_UDPRecvThread; // 0x48
	private Thread m_TCPRecvThread; // 0x50
	private bool m_TCPMode; // 0x58
	public int m_LocalPort; // 0x5C
	protected EndPoint m_ReceivedEP; // 0x60
	protected EndPoint m_RemoteEP; // 0x68
	private byte[] mReceiveByteData; // 0x70
	private Dictionary<string, RemoteConsoleBase.ConsoleCommand> m_ConsoleCommands; // 0x78
	private Dictionary<string, string> m_ConsoleCommandsDesc; // 0x80
	private Dictionary<string, string> m_ReturnValuesBox; // 0x88
	private NetworkByteStream m_UdpRecvBuffer; // 0x90
	private string ConnectCMD; // 0x98
	private Socket mUDPServer; // 0xA0
	private StringBuilder m_LocalStream; // 0xA8
	private string m_LocalAddr; // 0xB0
	private List<string> _m_PendingCommands; // 0xB8
	protected string m_PrintIndent; // 0xC0
	protected int m_PrintIndentLevel; // 0xC8
	public bool Toggle3pPosDebug; // 0xCC
	public bool ToggleMUDPPing; // 0xCD

	// Properties
	public Dictionary<string, string> ConsoleCommandsDesc { get; }
	public string LocalAddr { get; }
	protected int PrintIndentLevel { get; set; }

	// Methods

	// RVA: 0x719E668 Offset: 0x719E668 VA: 0x719E668
	public Dictionary<string, string> get_ConsoleCommandsDesc() { }

	// RVA: 0x719E670 Offset: 0x719E670 VA: 0x719E670
	private void Awake() { }

	// RVA: 0x719E79C Offset: 0x719E79C VA: 0x719E79C
	public string get_LocalAddr() { }

	// RVA: 0x719EC68 Offset: 0x719EC68 VA: 0x719EC68
	public void InitRemoteConsoleServer() { }

	// RVA: 0x719ECA0 Offset: 0x719ECA0 VA: 0x719ECA0
	public void InitUDPClient() { }

	// RVA: 0x719F070 Offset: 0x719F070 VA: 0x719F070
	public void InitTCPListener() { }

	// RVA: 0x719F2B8 Offset: 0x719F2B8 VA: 0x719F2B8
	private void AcceptCallback(IAsyncResult ar) { }

	// RVA: 0x719FDA4 Offset: 0x719FDA4 VA: 0x719FDA4
	private static void ReceiveExactly(Socket socket, byte[] buffer, int length) { }

	// RVA: 0x719FE5C Offset: 0x719FE5C VA: 0x719FE5C
	private void OnTcpReceiveThread(TcpClient client, EndPoint receivedEP, int connectionVersion) { }

	// RVA: 0x71A0B10 Offset: 0x71A0B10 VA: 0x71A0B10
	private void OnRecvDataThread() { }

	// RVA: 0x71A12A0 Offset: 0x71A12A0 VA: 0x71A12A0
	public void UpdatePendingCommands() { }

	// RVA: 0x71A1440 Offset: 0x71A1440 VA: 0x71A1440
	private void OnApplicationQuit() { }

	// RVA: 0x71A14A8 Offset: 0x71A14A8 VA: 0x71A14A8
	private void OnDestroy() { }

	// RVA: 0x71A1548 Offset: 0x71A1548 VA: 0x71A1548
	public void Send(string msg) { }

	// RVA: 0x71A1124 Offset: 0x71A1124 VA: 0x71A1124
	private void ThreadSafeAddPendingCommand(string s) { }

	// RVA: 0x71A06E0 Offset: 0x71A06E0 VA: 0x71A06E0
	private void ThreadSafeAddPendingTcpCommand(string s, TcpClient client, int connectionVersion) { }

	// RVA: 0x71A12A4 Offset: 0x71A12A4 VA: 0x71A12A4
	private void ThreadSafeExecutePendingCommands() { }

	// RVA: 0x71A18A4 Offset: 0x71A18A4 VA: 0x71A18A4 Slot: 4
	protected virtual void ExecuteCommand(string cmdline) { }

	// RVA: 0x71A1C00 Offset: 0x71A1C00 VA: 0x71A1C00
	public string ExecuteCommandLocalCall(string cmd) { }

	// RVA: 0x71A1EDC Offset: 0x71A1EDC VA: 0x71A1EDC
	private static void ReceiveCallback(IAsyncResult ar) { }

	// RVA: 0x71A22D4 Offset: 0x71A22D4 VA: 0x71A22D4
	public void DefCommand(string cmdStr, RemoteConsoleBase.ConsoleCommand cmd, string description = "") { }

	// RVA: 0x71A238C Offset: 0x71A238C VA: 0x71A238C Slot: 5
	protected virtual void InitializeConsoleCommands() { }

	// RVA: 0x71A2674 Offset: 0x71A2674 VA: 0x71A2674
	private void CmdPing(string param) { }

	// RVA: 0x71A26DC Offset: 0x71A26DC VA: 0x71A26DC
	private void CmdList(string param) { }

	// RVA: 0x71A2874 Offset: 0x71A2874 VA: 0x71A2874
	private void CmdConnect(string param) { }

	// RVA: 0x71A28E0 Offset: 0x71A28E0 VA: 0x71A28E0
	protected void CmdSetStatic(string param) { }

	// RVA: 0x71A3328 Offset: 0x71A3328 VA: 0x71A3328
	private void CmdGetStatic(string param) { }

	// RVA: 0x71A2C30 Offset: 0x71A2C30 VA: 0x71A2C30
	private object ParseValue(Type fType, string valueStr) { }

	// RVA: 0x71A3678 Offset: 0x71A3678 VA: 0x71A3678
	private void CmdCallStatic(string param) { }

	// RVA: 0x71A3C3C Offset: 0x71A3C3C VA: 0x71A3C3C
	protected int get_PrintIndentLevel() { }

	// RVA: 0x71A3C44 Offset: 0x71A3C44 VA: 0x71A3C44
	protected void set_PrintIndentLevel(int value) { }

	// RVA: 0x71A3D0C Offset: 0x71A3D0C VA: 0x71A3D0C
	public void Print(string s) { }

	// RVA: 0x71A3DD4 Offset: 0x71A3DD4 VA: 0x71A3DD4
	public void PrintTransforms(Transform t, bool rec = true) { }

	// RVA: 0x71A4284 Offset: 0x71A4284 VA: 0x71A4284
	protected void PrintTransform(Transform t) { }

	// RVA: 0x71A43BC Offset: 0x71A43BC VA: 0x71A43BC
	public void SetNetworkMode(bool isTCP) { }

	// RVA: 0x71A4578 Offset: 0x71A4578 VA: 0x71A4578
	public bool IsTCP() { }

	// RVA: 0x71A4580 Offset: 0x71A4580 VA: 0x71A4580
	public string GetReturnValue(string cmd) { }

	// RVA: 0x71A4640 Offset: 0x71A4640 VA: 0x71A4640
	public void SetReturnValue(string cmd, string value) { }

	// RVA: 0x71A46AC Offset: 0x71A46AC VA: 0x71A46AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ConsoleCommand : MulticastDelegate // TypeDefIndex: 38966
{

	// Methods

	// RVA: 0x71A4968 Offset: 0x71A4968 VA: 0x71A4968
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x71A4A1C Offset: 0x71A4A1C VA: 0x71A4A1C Slot: 13
	public virtual void Invoke(string param);

	// RVA: 0x71A4A30 Offset: 0x71A4A30 VA: 0x71A4A30 Slot: 14
	public virtual IAsyncResult BeginInvoke(string param, AsyncCallback callback, object object);

	// RVA: 0x71A4A80 Offset: 0x71A4A80 VA: 0x71A4A80 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 38967
{

	// Fields
	public RemoteConsoleBase <>4__this; // 0x10
	public TcpClient acceptedClient; // 0x18
	public EndPoint receivedEP; // 0x20
	public int connectionVersion; // 0x28

	// Methods

	// RVA: 0x71A4A8C Offset: 0x71A4A8C VA: 0x71A4A8C
	public void .ctor() { }

	// RVA: 0x71A4A94 Offset: 0x71A4A94 VA: 0x71A4A94
	internal void <AcceptCallback>b__0() { }
}
