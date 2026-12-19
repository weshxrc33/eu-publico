// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class LobbyUdpPinger // TypeDefIndex: 39054
{

	// Fields
	public const int PROBE_PACKET_SIZE = 16;
	private const int PROXY_HEAD_SIZE = 5;
	public const int PROXY_PROBE_PACKET_SIZE = 21;
	private const byte PROBE_XOR_KEY = 90;
	private const ushort PROBE_XOR_KEY16 = 23130;
	private const uint PROBE_XOR_KEY32 = 274356826;
	private const ushort PROBE_MAGIC = 61922;
	private const byte PROBE_VERSION = 1;
	private const int OFF_CMD = 3;
	private const int OFF_MAGIC = 8;
	private const int OFF_VERSION = 10;
	private const int OFF_SEQ = 12;
	private bool m_Done; // 0x10
	private bool m_Abort; // 0x11
	private Thread m_Thread; // 0x18
	private int m_Generation; // 0x20
	private List<LobbyUdpPinger.Result> m_Results; // 0x28
	private readonly object m_ResultLock; // 0x30
	private const int POLL_SLICE_US = 2000;
	public const int MAX_TARGETS = 256;
	public const int MAX_ROUNDS = 256;

	// Properties
	public bool IsDone { get; }

	// Methods

	// RVA: 0x71BFC88 Offset: 0x71BFC88 VA: 0x71BFC88
	public bool get_IsDone() { }

	// RVA: 0x71BFCAC Offset: 0x71BFCAC VA: 0x71BFCAC
	public void Start(List<LobbyUdpPinger.Target> targets, LobbyUdpPinger.Config config) { }

	// RVA: 0x71C007C Offset: 0x71C007C VA: 0x71C007C
	public List<LobbyUdpPinger.Result> TakeResults() { }

	// RVA: 0x71BFFF4 Offset: 0x71BFFF4 VA: 0x71BFFF4
	public void Abort() { }

	// RVA: 0x71C0164 Offset: 0x71C0164 VA: 0x71C0164
	private bool IsStale(int gen) { }

	// RVA: 0x71C01BC Offset: 0x71C01BC VA: 0x71C01BC
	private void Run(int gen, List<LobbyUdpPinger.Target> targets, LobbyUdpPinger.Config config) { }

	// RVA: 0x71C0618 Offset: 0x71C0618 VA: 0x71C0618
	private void RunInternal(int gen, List<LobbyUdpPinger.Target> targets, LobbyUdpPinger.Config config, List<LobbyUdpPinger.Result> results) { }

	// RVA: 0x71C1DC4 Offset: 0x71C1DC4 VA: 0x71C1DC4
	private void Pump(int gen, LobbyUdpPinger.Config config, ushort nonce, IPEndPoint[] endPoints, Dictionary<AddressFamily, Socket> sockets, List<Socket> pollList, byte[] recvBuf, Stopwatch watch, long[][] sendAt, List<int>[] rtts, List<LobbyUdpPinger.Result> results, long untilMs, int expectedCount) { }

	// RVA: 0x71C1C90 Offset: 0x71C1C90 VA: 0x71C1C90
	private static uint MakeSeq(ushort nonce, int targetIndex, int round) { }

	// RVA: 0x71C2CA4 Offset: 0x71C2CA4 VA: 0x71C2CA4
	private static bool SplitSeq(uint seq, ushort nonce, out int targetIndex, out int round) { }

	// RVA: 0x71C1CA0 Offset: 0x71C1CA0 VA: 0x71C1CA0
	public static int BuildProbePacket(byte[] buf, uint seq, byte msgKey, bool isProxy, ushort proxyCmd) { }

	// RVA: 0x71C2CC0 Offset: 0x71C2CC0 VA: 0x71C2CC0
	private static void BuildInnerProbe(byte[] b, int off, uint seq, byte msgKey) { }

	// RVA: 0x71C29D0 Offset: 0x71C29D0 VA: 0x71C29D0
	private static bool TryParseEcho(byte[] buf, int n, out uint seq) { }

	// RVA: 0x71C2EE0 Offset: 0x71C2EE0 VA: 0x71C2EE0
	private static void WriteU16(byte[] b, int off, ushort v) { }

	// RVA: 0x71C2F28 Offset: 0x71C2F28 VA: 0x71C2F28
	private static void WriteU32(byte[] b, int off, uint v) { }

	// RVA: 0x71C2FA0 Offset: 0x71C2FA0 VA: 0x71C2FA0
	private static ushort ReadU16(byte[] b, int off) { }

	// RVA: 0x71C2FE8 Offset: 0x71C2FE8 VA: 0x71C2FE8
	private static uint ReadU32(byte[] b, int off) { }

	// RVA: 0x71C26E8 Offset: 0x71C26E8 VA: 0x71C26E8
	private static int Average(List<int> values) { }

	// RVA: 0x71C3054 Offset: 0x71C3054 VA: 0x71C3054
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Target // TypeDefIndex: 39050
{

	// Fields
	public string IDCName; // 0x10
	public string Ip; // 0x18
	public int Port; // 0x20
	public bool IsProxy; // 0x24

	// Methods

	// RVA: 0x71C30D8 Offset: 0x71C30D8 VA: 0x71C30D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Config // TypeDefIndex: 39051
{

	// Fields
	public int PingCount; // 0x10
	public int TimeoutMs; // 0x14

	// Methods

	// RVA: 0x71C0068 Offset: 0x71C0068 VA: 0x71C0068
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Result // TypeDefIndex: 39052
{

	// Fields
	public string IDCName; // 0x10
	public string TargetAddr; // 0x18
	public int Rtt; // 0x20
	public int SentCount; // 0x24
	public int RecvCount; // 0x28
	public bool FirstPacketOk; // 0x2C

	// Properties
	public int LossRate { get; }

	// Methods

	// RVA: 0x71C30E0 Offset: 0x71C30E0 VA: 0x71C30E0
	public int get_LossRate() { }

	// RVA: 0x71C1B14 Offset: 0x71C1B14 VA: 0x71C1B14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 39053
{

	// Fields
	public LobbyUdpPinger <>4__this; // 0x10
	public int gen; // 0x18
	public List<LobbyUdpPinger.Target> targets; // 0x20
	public LobbyUdpPinger.Config cfg; // 0x28

	// Methods

	// RVA: 0x71BFFEC Offset: 0x71BFFEC VA: 0x71BFFEC
	public void .ctor() { }

	// RVA: 0x71C3108 Offset: 0x71C3108 VA: 0x71C3108
	internal void <Start>b__0() { }
}
