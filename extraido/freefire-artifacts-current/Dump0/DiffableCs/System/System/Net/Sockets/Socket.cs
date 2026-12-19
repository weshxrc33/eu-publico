// Dll : System.dll
// Namespace: System.Net.Sockets
public class Socket : IDisposable // TypeDefIndex: 43406
{

	// Fields
	private static readonly EventHandler<SocketAsyncEventArgs> AcceptCompletedHandler; // 0x0
	private static readonly EventHandler<SocketAsyncEventArgs> ReceiveCompletedHandler; // 0x8
	private static readonly EventHandler<SocketAsyncEventArgs> SendCompletedHandler; // 0x10
	private static readonly Socket.TaskSocketAsyncEventArgs<Socket> s_rentedSocketSentinel; // 0x18
	private static readonly Socket.Int32TaskSocketAsyncEventArgs s_rentedInt32Sentinel; // 0x20
	private static readonly Task<int> s_zeroTask; // 0x28
	private Socket.CachedEventArgs _cachedTaskEventArgs; // 0x10
	private static object s_InternalSyncObject; // 0x30
	internal static bool s_SupportsIPv4; // 0x38
	internal static bool s_SupportsIPv6; // 0x39
	internal static bool s_OSSupportsIPv6; // 0x3A
	internal static bool s_Initialized; // 0x3B
	private static bool s_LoggingEnabled; // 0x3C
	internal static bool s_PerfCountersEnabled; // 0x3D
	internal const int DefaultCloseTimeout = -1;
	private const int SOCKET_CLOSED_CODE = 10004;
	private const string TIMEOUT_EXCEPTION_MSG = "A connection attempt failed because the connected party did not properly respondafter a period of time, or established connection failed because connected host has failed to respond";
	private bool is_closed; // 0x18
	private bool is_listening; // 0x19
	private bool useOverlappedIO; // 0x1A
	private int linger_timeout; // 0x1C
	private AddressFamily addressFamily; // 0x20
	private SocketType socketType; // 0x24
	private ProtocolType protocolType; // 0x28
	internal SafeSocketHandle m_Handle; // 0x30
	internal EndPoint seed_endpoint; // 0x38
	internal SemaphoreSlim ReadSem; // 0x40
	internal SemaphoreSlim WriteSem; // 0x48
	internal bool is_blocking; // 0x50
	internal bool is_bound; // 0x51
	internal bool is_connected; // 0x52
	private int m_IntCleanedUp; // 0x54
	internal bool connect_in_progress; // 0x58
	internal readonly int ID; // 0x5C
	private static AsyncCallback AcceptAsyncCallback; // 0x40
	private static IOAsyncCallback BeginAcceptCallback; // 0x48
	private static IOAsyncCallback BeginAcceptReceiveCallback; // 0x50
	private static AsyncCallback ConnectAsyncCallback; // 0x58
	private static IOAsyncCallback BeginConnectCallback; // 0x60
	private static AsyncCallback DisconnectAsyncCallback; // 0x68
	private static IOAsyncCallback BeginDisconnectCallback; // 0x70
	private static AsyncCallback ReceiveAsyncCallback; // 0x78
	private static IOAsyncCallback BeginReceiveCallback; // 0x80
	private static IOAsyncCallback BeginReceiveGenericCallback; // 0x88
	private static AsyncCallback ReceiveFromAsyncCallback; // 0x90
	private static IOAsyncCallback BeginReceiveFromCallback; // 0x98
	private static AsyncCallback SendAsyncCallback; // 0xA0
	private static IOAsyncCallback BeginSendGenericCallback; // 0xA8
	private static AsyncCallback SendToAsyncCallback; // 0xB0

	// Properties
	public static bool OSSupportsIPv4 { get; }
	public static bool OSSupportsIPv6 { get; }
	public IntPtr Handle { get; }
	public AddressFamily AddressFamily { get; }
	public SocketType SocketType { get; }
	public ProtocolType ProtocolType { get; }
	public bool ExclusiveAddressUse { set; }
	public int ReceiveBufferSize { get; set; }
	public int SendBufferSize { get; set; }
	public bool DontFragment { set; }
	public bool DualMode { get; set; }
	private bool IsDualMode { get; }
	private static object InternalSyncObject { get; }
	internal bool CleanedUp { get; }
	public int Available { get; }
	public bool IsBound { get; }
	public bool Blocking { get; set; }
	public bool Connected { get; }
	public bool NoDelay { set; }
	public EndPoint RemoteEndPoint { get; }
	internal static int FamilyHint { get; }

	// Methods

	// RVA: 0x8CC9018 Offset: 0x8CC9018 VA: 0x8CC9018
	private static void CompleteAccept(Socket s, Socket.TaskSocketAsyncEventArgs<Socket> saea) { }

	// RVA: 0x8CC9374 Offset: 0x8CC9374 VA: 0x8CC9374
	private static void CompleteSendReceive(Socket s, Socket.Int32TaskSocketAsyncEventArgs saea, bool isReceive) { }

	// RVA: 0x8CC9288 Offset: 0x8CC9288 VA: 0x8CC9288
	private static Exception GetException(SocketError error, bool wrapExceptionsInIOExceptions = false) { }

	// RVA: 0x8CC9524 Offset: 0x8CC9524 VA: 0x8CC9524
	private void ReturnSocketAsyncEventArgs(Socket.Int32TaskSocketAsyncEventArgs saea, bool isReceive) { }

	// RVA: 0x8CC9220 Offset: 0x8CC9220 VA: 0x8CC9220
	private void ReturnSocketAsyncEventArgs(Socket.TaskSocketAsyncEventArgs<Socket> saea) { }

	// RVA: 0x8CC9588 Offset: 0x8CC9588 VA: 0x8CC9588
	public void .ctor(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType) { }

	// RVA: 0x8CC20E0 Offset: 0x8CC20E0 VA: 0x8CC20E0
	public static bool get_OSSupportsIPv4() { }

	// RVA: 0x8CC2078 Offset: 0x8CC2078 VA: 0x8CC2078
	public static bool get_OSSupportsIPv6() { }

	// RVA: 0x8CC9D10 Offset: 0x8CC9D10 VA: 0x8CC9D10
	public IntPtr get_Handle() { }

	// RVA: 0x8CC9D2C Offset: 0x8CC9D2C VA: 0x8CC9D2C
	public AddressFamily get_AddressFamily() { }

	// RVA: 0x8CC9D34 Offset: 0x8CC9D34 VA: 0x8CC9D34
	public SocketType get_SocketType() { }

	// RVA: 0x8CC9D3C Offset: 0x8CC9D3C VA: 0x8CC9D3C
	public ProtocolType get_ProtocolType() { }

	// RVA: 0x8CC9D44 Offset: 0x8CC9D44 VA: 0x8CC9D44
	public void set_ExclusiveAddressUse(bool value) { }

	// RVA: 0x8CC9EE4 Offset: 0x8CC9EE4 VA: 0x8CC9EE4
	public int get_ReceiveBufferSize() { }

	// RVA: 0x8CCA14C Offset: 0x8CCA14C VA: 0x8CCA14C
	public void set_ReceiveBufferSize(int value) { }

	// RVA: 0x8CCA1B4 Offset: 0x8CCA1B4 VA: 0x8CCA1B4
	public int get_SendBufferSize() { }

	// RVA: 0x8CCA238 Offset: 0x8CCA238 VA: 0x8CCA238
	public void set_SendBufferSize(int value) { }

	// RVA: 0x8CCA2A0 Offset: 0x8CCA2A0 VA: 0x8CCA2A0
	public void set_DontFragment(bool value) { }

	// RVA: 0x8CCA318 Offset: 0x8CCA318 VA: 0x8CCA318
	public bool get_DualMode() { }

	// RVA: 0x8CCA400 Offset: 0x8CCA400 VA: 0x8CCA400
	public void set_DualMode(bool value) { }

	// RVA: 0x8CCA478 Offset: 0x8CCA478 VA: 0x8CCA478
	private bool get_IsDualMode() { }

	// RVA: 0x8CCA490 Offset: 0x8CCA490 VA: 0x8CCA490
	internal bool CanTryAddressFamily(AddressFamily family) { }

	// RVA: 0x8CCA4C8 Offset: 0x8CCA4C8 VA: 0x8CCA4C8
	public int Send(byte[] buffer, int size, SocketFlags socketFlags) { }

	// RVA: 0x8CCA540 Offset: 0x8CCA540 VA: 0x8CCA540
	public int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags) { }

	// RVA: 0x8CC8F54 Offset: 0x8CC8F54 VA: 0x8CC8F54
	public int Send(byte[] buffer, int offset, int size, SocketFlags socketFlags) { }

	// RVA: 0x8CCAD24 Offset: 0x8CCAD24 VA: 0x8CCAD24
	public int SendTo(byte[] buffer, int size, SocketFlags socketFlags, EndPoint remoteEP) { }

	// RVA: 0x8CCAF44 Offset: 0x8CCAF44 VA: 0x8CCAF44
	public int SendTo(byte[] buffer, EndPoint remoteEP) { }

	// RVA: 0x8CCAF74 Offset: 0x8CCAF74 VA: 0x8CCAF74
	public int Receive(byte[] buffer) { }

	// RVA: 0x8CC8B64 Offset: 0x8CC8B64 VA: 0x8CC8B64
	public int Receive(byte[] buffer, int offset, int size, SocketFlags socketFlags) { }

	// RVA: 0x8CCB158 Offset: 0x8CCB158 VA: 0x8CCB158
	public int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags) { }

	// RVA: 0x8CCB75C Offset: 0x8CCB75C VA: 0x8CCB75C
	public int ReceiveFrom(byte[] buffer, ref EndPoint remoteEP) { }

	// RVA: 0x8CC9B28 Offset: 0x8CC9B28 VA: 0x8CC9B28
	public void SetIPProtectionLevel(IPProtectionLevel level) { }

	// RVA: 0x8CCB8E8 Offset: 0x8CCB8E8 VA: 0x8CCB8E8
	public IAsyncResult BeginConnect(IPAddress address, int port, AsyncCallback requestCallback, object state) { }

	// RVA: 0x8CCBD00 Offset: 0x8CCBD00 VA: 0x8CCBD00
	public int EndSend(IAsyncResult asyncResult) { }

	// RVA: 0x8CCBE84 Offset: 0x8CCBE84 VA: 0x8CCBE84
	public int EndReceive(IAsyncResult asyncResult) { }

	// RVA: 0x8CCC008 Offset: 0x8CCC008 VA: 0x8CCC008
	private static object get_InternalSyncObject() { }

	// RVA: 0x8CCBB90 Offset: 0x8CCBB90 VA: 0x8CCBB90
	internal bool get_CleanedUp() { }

	// RVA: 0x8CC9824 Offset: 0x8CC9824 VA: 0x8CC9824
	internal static void InitializeSockets() { }

	// RVA: 0x8CCC18C Offset: 0x8CCC18C VA: 0x8CCC18C Slot: 4
	public void Dispose() { }

	// RVA: 0x8CCC224 Offset: 0x8CCC224 VA: 0x8CCC224 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8CCC2D0 Offset: 0x8CCC2D0 VA: 0x8CCC2D0
	internal void InternalShutdown(SocketShutdown how) { }

	// RVA: 0x8CCC4BC Offset: 0x8CCC4BC VA: 0x8CCC4BC
	internal void .ctor(AddressFamily family, SocketType type, ProtocolType proto, SafeSocketHandle safe_handle) { }

	// RVA: 0x8CC9C30 Offset: 0x8CC9C30 VA: 0x8CC9C30
	private void SocketDefaults() { }

	// RVA: 0x8CC9B24 Offset: 0x8CC9B24 VA: 0x8CC9B24
	private static IntPtr Socket_icall(AddressFamily family, SocketType type, ProtocolType proto, out int error) { }

	// RVA: 0x8CCC654 Offset: 0x8CCC654 VA: 0x8CCC654
	public int get_Available() { }

	// RVA: 0x8CCC794 Offset: 0x8CCC794 VA: 0x8CCC794
	private static int Available_internal(SafeSocketHandle safeHandle, out int error) { }

	// RVA: 0x8CCC8F0 Offset: 0x8CCC8F0 VA: 0x8CCC8F0
	private static int Available_icall(IntPtr socket, out int error) { }

	// RVA: 0x8CCC8F4 Offset: 0x8CCC8F4 VA: 0x8CCC8F4
	public bool get_IsBound() { }

	// RVA: 0x8CCC8FC Offset: 0x8CCC8FC VA: 0x8CCC8FC
	public bool get_Blocking() { }

	// RVA: 0x8CCC904 Offset: 0x8CCC904 VA: 0x8CCC904
	public void set_Blocking(bool value) { }

	// RVA: 0x8CCC9D4 Offset: 0x8CCC9D4 VA: 0x8CCC9D4
	private static void Blocking_internal(SafeSocketHandle safeHandle, bool block, out int error) { }

	// RVA: 0x8CCCB28 Offset: 0x8CCCB28 VA: 0x8CCCB28
	internal static void Blocking_icall(IntPtr socket, bool block, out int error) { }

	// RVA: 0x8CCCB2C Offset: 0x8CCCB2C VA: 0x8CCCB2C
	public bool get_Connected() { }

	// RVA: 0x8CCC5DC Offset: 0x8CCC5DC VA: 0x8CCC5DC
	public void set_NoDelay(bool value) { }

	// RVA: 0x8CCCB88 Offset: 0x8CCCB88 VA: 0x8CCCB88
	public EndPoint get_RemoteEndPoint() { }

	// RVA: 0x8CCCCA8 Offset: 0x8CCCCA8 VA: 0x8CCCCA8
	private static SocketAddress RemoteEndPoint_internal(SafeSocketHandle safeHandle, int family, out int error) { }

	// RVA: 0x8CCCE0C Offset: 0x8CCCE0C VA: 0x8CCCE0C
	private static SocketAddress RemoteEndPoint_icall(IntPtr socket, int family, out int error) { }

	// RVA: 0x8CCCE10 Offset: 0x8CCCE10 VA: 0x8CCCE10
	public static void Select(IList checkRead, IList checkWrite, IList checkError, int microSeconds) { }

	// RVA: 0x8CCD528 Offset: 0x8CCD528 VA: 0x8CCD528
	private static void AddSockets(List<Socket> sockets, IList list, string name) { }

	// RVA: 0x8CCD9C4 Offset: 0x8CCD9C4 VA: 0x8CCD9C4
	private static void Select_icall(ref Socket[] sockets, int microSeconds, out int error) { }

	// RVA: 0x8CCD9C8 Offset: 0x8CCD9C8 VA: 0x8CCD9C8
	public bool Poll(int microSeconds, SelectMode mode) { }

	// RVA: 0x8CCDB78 Offset: 0x8CCDB78 VA: 0x8CCDB78
	private static bool Poll_internal(SafeSocketHandle safeHandle, SelectMode mode, int timeout, out int error) { }

	// RVA: 0x8CCDCEC Offset: 0x8CCDCEC VA: 0x8CCDCEC
	private static bool Poll_icall(IntPtr socket, SelectMode mode, int timeout, out int error) { }

	// RVA: 0x8CCDCF0 Offset: 0x8CCDCF0 VA: 0x8CCDCF0
	public Socket Accept() { }

	// RVA: 0x8CCDFA4 Offset: 0x8CCDFA4 VA: 0x8CCDFA4
	internal void Accept(Socket acceptSocket) { }

	// RVA: 0x8CCE0E0 Offset: 0x8CCE0E0 VA: 0x8CCE0E0
	public IAsyncResult BeginAccept(AsyncCallback callback, object state) { }

	// RVA: 0x8CCE3A8 Offset: 0x8CCE3A8 VA: 0x8CCE3A8
	public Socket EndAccept(IAsyncResult asyncResult) { }

	// RVA: 0x8CCE3D4 Offset: 0x8CCE3D4 VA: 0x8CCE3D4
	public Socket EndAccept(out byte[] buffer, out int bytesTransferred, IAsyncResult asyncResult) { }

	// RVA: 0x8CCDE34 Offset: 0x8CCDE34 VA: 0x8CCDE34
	private static SafeSocketHandle Accept_internal(SafeSocketHandle safeHandle, out int error, bool blocking) { }

	// RVA: 0x8CCE658 Offset: 0x8CCE658 VA: 0x8CCE658
	private static IntPtr Accept_icall(IntPtr sock, out int error, bool blocking) { }

	// RVA: 0x8CCE6A0 Offset: 0x8CCE6A0 VA: 0x8CCE6A0
	public void Bind(EndPoint localEP) { }

	// RVA: 0x8CCE90C Offset: 0x8CCE90C VA: 0x8CCE90C
	private static void Bind_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error) { }

	// RVA: 0x8CCEA60 Offset: 0x8CCEA60 VA: 0x8CCEA60
	private static void Bind_icall(IntPtr sock, SocketAddress sa, out int error) { }

	// RVA: 0x8CCEA64 Offset: 0x8CCEA64 VA: 0x8CCEA64
	public void Listen(int backlog) { }

	// RVA: 0x8CCEB58 Offset: 0x8CCEB58 VA: 0x8CCEB58
	private static void Listen_internal(SafeSocketHandle safeHandle, int backlog, out int error) { }

	// RVA: 0x8CCECAC Offset: 0x8CCECAC VA: 0x8CCECAC
	private static void Listen_icall(IntPtr sock, int backlog, out int error) { }

	// RVA: 0x8CCECB0 Offset: 0x8CCECB0 VA: 0x8CCECB0
	public void Connect(EndPoint remoteEP) { }

	// RVA: 0x8CCBBA0 Offset: 0x8CCBBA0 VA: 0x8CCBBA0
	public IAsyncResult BeginConnect(EndPoint remoteEP, AsyncCallback callback, object state) { }

	// RVA: 0x8CCF698 Offset: 0x8CCF698 VA: 0x8CCF698
	private static bool BeginMConnect(SocketAsyncResult sockares) { }

	// RVA: 0x8CCF1B0 Offset: 0x8CCF1B0 VA: 0x8CCF1B0
	private static bool BeginSConnect(SocketAsyncResult sockares) { }

	// RVA: 0x8CCF8C4 Offset: 0x8CCF8C4 VA: 0x8CCF8C4
	public void EndConnect(IAsyncResult asyncResult) { }

	// RVA: 0x8CCF074 Offset: 0x8CCF074 VA: 0x8CCF074
	private static void Connect_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error, bool blocking) { }

	// RVA: 0x8CCF994 Offset: 0x8CCF994 VA: 0x8CCF994
	private static void Connect_icall(IntPtr sock, SocketAddress sa, out int error, bool blocking) { }

	// RVA: 0x8CCF998 Offset: 0x8CCF998 VA: 0x8CCF998
	public void Disconnect(bool reuseSocket) { }

	// RVA: 0x8CCFBF4 Offset: 0x8CCFBF4 VA: 0x8CCFBF4
	public void EndDisconnect(IAsyncResult asyncResult) { }

	// RVA: 0x8CCFAA0 Offset: 0x8CCFAA0 VA: 0x8CCFAA0
	private static void Disconnect_internal(SafeSocketHandle safeHandle, bool reuse, out int error) { }

	// RVA: 0x8CCFCC4 Offset: 0x8CCFCC4 VA: 0x8CCFCC4
	private static void Disconnect_icall(IntPtr sock, bool reuse, out int error) { }

	// RVA: 0x8CCB000 Offset: 0x8CCB000 VA: 0x8CCB000
	public int Receive(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode) { }

	// RVA: 0x8CCFFB0 Offset: 0x8CCFFB0 VA: 0x8CCFFB0
	private int Receive(Memory<byte> buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode) { }

	[CLSCompliant(false)]
	// RVA: 0x8CCB1C4 Offset: 0x8CCB1C4 VA: 0x8CCB1C4
	public int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode) { }

	// RVA: 0x8CCBEF0 Offset: 0x8CCBEF0 VA: 0x8CCBEF0
	public int EndReceive(IAsyncResult asyncResult, out SocketError errorCode) { }

	// RVA: 0x8CD0204 Offset: 0x8CD0204 VA: 0x8CD0204
	private static int Receive_internal(SafeSocketHandle safeHandle, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x8CD0438 Offset: 0x8CD0438 VA: 0x8CD0438
	private static int Receive_array_icall(IntPtr sock, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x8CCFE4C Offset: 0x8CCFE4C VA: 0x8CCFE4C
	private static int Receive_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x8CD043C Offset: 0x8CD043C VA: 0x8CD043C
	private static int Receive_icall(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x8CCB78C Offset: 0x8CCB78C VA: 0x8CCB78C
	public int ReceiveFrom(byte[] buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP) { }

	// RVA: 0x8CD0440 Offset: 0x8CD0440 VA: 0x8CD0440
	internal int ReceiveFrom(byte[] buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP, out SocketError errorCode) { }

	// RVA: 0x8CD0774 Offset: 0x8CD0774 VA: 0x8CD0774
	private int ReceiveFrom(Memory<byte> buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP, out SocketError errorCode) { }

	// RVA: 0x8CD0A38 Offset: 0x8CD0A38 VA: 0x8CD0A38
	public IAsyncResult BeginReceiveFrom(byte[] buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP, AsyncCallback callback, object state) { }

	// RVA: 0x8CD0C78 Offset: 0x8CD0C78 VA: 0x8CD0C78
	public int EndReceiveFrom(IAsyncResult asyncResult, ref EndPoint endPoint) { }

	// RVA: 0x8CD0DAC Offset: 0x8CD0DAC VA: 0x8CD0DAC
	private int EndReceiveFrom_internal(SocketAsyncResult sockares, SocketAsyncEventArgs ares) { }

	// RVA: 0x8CD0608 Offset: 0x8CD0608 VA: 0x8CD0608
	private static int ReceiveFrom_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking) { }

	// RVA: 0x8CD0EA0 Offset: 0x8CD0EA0 VA: 0x8CD0EA0
	private static int ReceiveFrom_icall(IntPtr sock, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking) { }

	// RVA: 0x8CCABA0 Offset: 0x8CCABA0 VA: 0x8CCABA0
	public int Send(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode) { }

	[CLSCompliant(false)]
	// RVA: 0x8CCA5AC Offset: 0x8CCA5AC VA: 0x8CCA5AC
	public int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode) { }

	// RVA: 0x8CCBD6C Offset: 0x8CCBD6C VA: 0x8CCBD6C
	public int EndSend(IAsyncResult asyncResult, out SocketError errorCode) { }

	// RVA: 0x8CD1008 Offset: 0x8CD1008 VA: 0x8CD1008
	private static int Send_internal(SafeSocketHandle safeHandle, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x8CD116C Offset: 0x8CD116C VA: 0x8CD116C
	private static int Send_array_icall(IntPtr sock, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x8CD0EA4 Offset: 0x8CD0EA4 VA: 0x8CD0EA4
	private static int Send_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x8CD1170 Offset: 0x8CD1170 VA: 0x8CD1170
	private static int Send_icall(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x8CCAD38 Offset: 0x8CCAD38 VA: 0x8CCAD38
	public int SendTo(byte[] buffer, int offset, int size, SocketFlags socketFlags, EndPoint remoteEP) { }

	// RVA: 0x8CD12E0 Offset: 0x8CD12E0 VA: 0x8CD12E0
	public int EndSendTo(IAsyncResult asyncResult) { }

	// RVA: 0x8CD1174 Offset: 0x8CD1174 VA: 0x8CD1174
	private static int SendTo_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, SocketAddress sa, out int error, bool blocking) { }

	// RVA: 0x8CD13B8 Offset: 0x8CD13B8 VA: 0x8CD13B8
	private static int SendTo_icall(IntPtr sock, byte* buffer, int count, SocketFlags flags, SocketAddress sa, out int error, bool blocking) { }

	// RVA: 0x8CC9F68 Offset: 0x8CC9F68 VA: 0x8CC9F68
	public object GetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName) { }

	// RVA: 0x8CD13BC Offset: 0x8CD13BC VA: 0x8CD13BC
	private static void GetSocketOption_obj_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, out object obj_val, out int error) { }

	// RVA: 0x8CD1528 Offset: 0x8CD1528 VA: 0x8CD1528
	private static void GetSocketOption_obj_icall(IntPtr socket, SocketOptionLevel level, SocketOptionName name, out object obj_val, out int error) { }

	// RVA: 0x8CC9DBC Offset: 0x8CC9DBC VA: 0x8CC9DBC
	public void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, int optionValue) { }

	// RVA: 0x8CD152C Offset: 0x8CD152C VA: 0x8CD152C
	private static void SetSocketOption_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, object obj_val, byte[] byte_val, int int_val, out int error) { }

	// RVA: 0x8CD16B0 Offset: 0x8CD16B0 VA: 0x8CD16B0
	private static void SetSocketOption_icall(IntPtr socket, SocketOptionLevel level, SocketOptionName name, object obj_val, byte[] byte_val, int int_val, out int error) { }

	// RVA: 0x8CD16B4 Offset: 0x8CD16B4 VA: 0x8CD16B4
	public void Close() { }

	// RVA: 0x8CD1750 Offset: 0x8CD1750 VA: 0x8CD1750
	internal static void Close_icall(IntPtr socket, out int error) { }

	// RVA: 0x8CCC368 Offset: 0x8CCC368 VA: 0x8CCC368
	private static void Shutdown_internal(SafeSocketHandle safeHandle, SocketShutdown how, out int error) { }

	// RVA: 0x8CD1754 Offset: 0x8CD1754 VA: 0x8CD1754
	internal static void Shutdown_icall(IntPtr socket, SocketShutdown how, out int error) { }

	// RVA: 0x8CD1758 Offset: 0x8CD1758 VA: 0x8CD1758 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x8CD17C8 Offset: 0x8CD17C8 VA: 0x8CD17C8
	private void Linger(IntPtr handle) { }

	// RVA: 0x8CCC714 Offset: 0x8CCC714 VA: 0x8CCC714
	private void ThrowIfDisposedAndClosed() { }

	// RVA: 0x8CCFCC8 Offset: 0x8CCFCC8 VA: 0x8CCFCC8
	private void ThrowIfBufferNull(byte[] buffer) { }

	// RVA: 0x8CCFD24 Offset: 0x8CCFD24 VA: 0x8CCFD24
	private void ThrowIfBufferOutOfRange(byte[] buffer, int offset, int size) { }

	// RVA: 0x8CCCB34 Offset: 0x8CCCB34 VA: 0x8CCCB34
	private void ThrowIfUdp() { }

	// RVA: 0x8CCE4F4 Offset: 0x8CCE4F4 VA: 0x8CCE4F4
	private SocketAsyncResult ValidateEndIAsyncResult(IAsyncResult ares, string methodName, string argName) { }

	// RVA: 0x8CCE248 Offset: 0x8CCE248 VA: 0x8CCE248
	private void QueueIOSelectorJob(SemaphoreSlim sem, IntPtr handle, IOSelectorJob job) { }

	// RVA: 0x8CCE848 Offset: 0x8CCE848 VA: 0x8CCE848
	private IPEndPoint RemapIPEndPoint(IPEndPoint input) { }

	// RVA: 0x8CD196C Offset: 0x8CD196C VA: 0x8CD196C
	internal static void cancel_blocking_socket_operation(Thread thread) { }

	// RVA: 0x8CC22C0 Offset: 0x8CC22C0 VA: 0x8CC22C0
	internal static int get_FamilyHint() { }

	// RVA: 0x8CD1970 Offset: 0x8CD1970 VA: 0x8CD1970
	private static bool IsProtocolSupported_internal(NetworkInterfaceComponent networkInterface) { }

	// RVA: 0x8CCC10C Offset: 0x8CCC10C VA: 0x8CCC10C
	private static bool IsProtocolSupported(NetworkInterfaceComponent networkInterface) { }

	// RVA: 0x8CD1974 Offset: 0x8CD1974 VA: 0x8CD1974
	private static void .cctor() { }
}

// Dll : System.dll
// Namespace: 
private sealed class CachedEventArgs // TypeDefIndex: 43398
{

	// Fields
	public Socket.TaskSocketAsyncEventArgs<Socket> TaskAccept; // 0x10
	public Socket.Int32TaskSocketAsyncEventArgs TaskReceive; // 0x18
	public Socket.Int32TaskSocketAsyncEventArgs TaskSend; // 0x20
	public Socket.AwaitableSocketAsyncEventArgs ValueTaskReceive; // 0x28
	public Socket.AwaitableSocketAsyncEventArgs ValueTaskSend; // 0x30
}

// Dll : System.dll
// Namespace: 
private class TaskSocketAsyncEventArgs<TResult> : SocketAsyncEventArgs // TypeDefIndex: 43399
{

	// Fields
	internal AsyncTaskMethodBuilder<TResult> _builder; // 0x0
	internal bool _accessed; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860E45C Offset: 0x860E45C VA: 0x860E45C
	|-Socket.TaskSocketAsyncEventArgs<int>..ctor
	|
	|-RVA: 0x860E5CC Offset: 0x860E5CC VA: 0x860E5CC
	|-Socket.TaskSocketAsyncEventArgs<object>..ctor
	|
	|-RVA: 0x860E73C Offset: 0x860E73C VA: 0x860E73C
	|-Socket.TaskSocketAsyncEventArgs<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal AsyncTaskMethodBuilder<TResult> GetCompletionResponsibility(out bool responsibleForReturningToPool) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860E468 Offset: 0x860E468 VA: 0x860E468
	|-Socket.TaskSocketAsyncEventArgs<int>.GetCompletionResponsibility
	|
	|-RVA: 0x860E5D8 Offset: 0x860E5D8 VA: 0x860E5D8
	|-Socket.TaskSocketAsyncEventArgs<object>.GetCompletionResponsibility
	|
	|-RVA: 0x860E748 Offset: 0x860E748 VA: 0x860E748
	|-Socket.TaskSocketAsyncEventArgs<__Il2CppFullySharedGenericType>.GetCompletionResponsibility
	*/
}

// Dll : System.dll
// Namespace: 
private sealed class Int32TaskSocketAsyncEventArgs : Socket.TaskSocketAsyncEventArgs<int> // TypeDefIndex: 43400
{

	// Fields
	internal bool _wrapExceptionsInIOExceptions; // 0xD1

	// Methods

	// RVA: 0x8CD226C Offset: 0x8CD226C VA: 0x8CD226C
	public void .ctor() { }
}

// Dll : System.dll
// Namespace: 
internal sealed class AwaitableSocketAsyncEventArgs : SocketAsyncEventArgs, IValueTaskSource, IValueTaskSource<int> // TypeDefIndex: 43402
{

	// Fields
	internal static readonly Socket.AwaitableSocketAsyncEventArgs Reserved; // 0x0
	private static readonly Action<object> s_completedSentinel; // 0x8
	private static readonly Action<object> s_availableSentinel; // 0x10
	private Action<object> _continuation; // 0xB8
	private ExecutionContext _executionContext; // 0xC0
	private object _scheduler; // 0xC8
	private short _token; // 0xD0
	[CompilerGenerated]
	private bool <WrapExceptionsInIOExceptions>k__BackingField; // 0xD2

	// Properties
	public bool WrapExceptionsInIOExceptions { get; }

	// Methods

	// RVA: 0x8CD22C4 Offset: 0x8CD22C4 VA: 0x8CD22C4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x8CD23F4 Offset: 0x8CD23F4 VA: 0x8CD23F4
	public bool get_WrapExceptionsInIOExceptions() { }

	// RVA: 0x8CD23FC Offset: 0x8CD23FC VA: 0x8CD23FC
	private void Release() { }

	// RVA: 0x8CD2480 Offset: 0x8CD2480 VA: 0x8CD2480 Slot: 5
	protected override void OnCompleted(SocketAsyncEventArgs _) { }

	// RVA: 0x8CD2A04 Offset: 0x8CD2A04 VA: 0x8CD2A04 Slot: 9
	public ValueTaskSourceStatus GetStatus(short token) { }

	// RVA: 0x8CD2B58 Offset: 0x8CD2B58 VA: 0x8CD2B58 Slot: 10
	public void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

	// RVA: 0x8CD26C0 Offset: 0x8CD26C0 VA: 0x8CD26C0
	private void InvokeContinuation(Action<object> continuation, object state, bool forceAsync) { }

	// RVA: 0x8CD2ED4 Offset: 0x8CD2ED4 VA: 0x8CD2ED4 Slot: 11
	public int GetResult(short token) { }

	// RVA: 0x8CD301C Offset: 0x8CD301C VA: 0x8CD301C Slot: 8
	private void System.Threading.Tasks.Sources.IValueTaskSource.GetResult(short token) { }

	// RVA: 0x8CD2B04 Offset: 0x8CD2B04 VA: 0x8CD2B04
	private void ThrowIncorrectTokenException() { }

	// RVA: 0x8CD2E80 Offset: 0x8CD2E80 VA: 0x8CD2E80
	private void ThrowMultipleContinuationsException() { }

	// RVA: 0x8CD2FF0 Offset: 0x8CD2FF0 VA: 0x8CD2FF0
	private void ThrowException(SocketError error) { }

	// RVA: 0x8CD3128 Offset: 0x8CD3128 VA: 0x8CD3128
	private Exception CreateException(SocketError error) { }

	// RVA: 0x8CD3224 Offset: 0x8CD3224 VA: 0x8CD3224
	private static void .cctor() { }
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 43401
{

	// Fields
	public static readonly Socket.AwaitableSocketAsyncEventArgs.<>c <>9; // 0x0
	public static ContextCallback <>9__14_0; // 0x8
	public static SendOrPostCallback <>9__20_0; // 0x10

	// Methods

	// RVA: 0x8CD3408 Offset: 0x8CD3408 VA: 0x8CD3408
	private static void .cctor() { }

	// RVA: 0x8CD346C Offset: 0x8CD346C VA: 0x8CD346C
	public void .ctor() { }

	// RVA: 0x8CD3474 Offset: 0x8CD3474 VA: 0x8CD3474
	internal void <OnCompleted>b__14_0(object runState) { }

	// RVA: 0x8CD3528 Offset: 0x8CD3528 VA: 0x8CD3528
	internal void <InvokeContinuation>b__20_0(object s) { }

	// RVA: 0x8CD35D8 Offset: 0x8CD35D8 VA: 0x8CD35D8
	internal void <.cctor>b__27_0(object state) { }

	// RVA: 0x8CD362C Offset: 0x8CD362C VA: 0x8CD362C
	internal void <.cctor>b__27_1(object state) { }
}

// Dll : System.dll
// Namespace: 
private struct WSABUF // TypeDefIndex: 43403
{

	// Fields
	public int len; // 0x0
	public IntPtr buf; // 0x8
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 43404
{

	// Fields
	public static readonly Socket.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8CD3680 Offset: 0x8CD3680 VA: 0x8CD3680
	private static void .cctor() { }

	// RVA: 0x8CD36E4 Offset: 0x8CD36E4 VA: 0x8CD36E4
	public void .ctor() { }

	// RVA: 0x8CD36EC Offset: 0x8CD36EC VA: 0x8CD36EC
	internal void <.cctor>b__367_0(object s, SocketAsyncEventArgs e) { }

	// RVA: 0x8CD37F4 Offset: 0x8CD37F4 VA: 0x8CD37F4
	internal void <.cctor>b__367_1(object s, SocketAsyncEventArgs e) { }

	// RVA: 0x8CD38E4 Offset: 0x8CD38E4 VA: 0x8CD38E4
	internal void <.cctor>b__367_2(object s, SocketAsyncEventArgs e) { }

	// RVA: 0x8CD39D4 Offset: 0x8CD39D4 VA: 0x8CD39D4
	internal void <.cctor>b__367_3(IAsyncResult ares) { }

	// RVA: 0x8CD3D74 Offset: 0x8CD3D74 VA: 0x8CD3D74
	internal void <.cctor>b__367_4(IOAsyncResult ares) { }

	// RVA: 0x8CD3F14 Offset: 0x8CD3F14 VA: 0x8CD3F14
	internal void <.cctor>b__367_5(IOAsyncResult ares) { }

	// RVA: 0x8CD41FC Offset: 0x8CD41FC VA: 0x8CD41FC
	internal void <.cctor>b__367_6(IAsyncResult ares) { }

	// RVA: 0x8CD451C Offset: 0x8CD451C VA: 0x8CD451C
	internal void <.cctor>b__367_7(IOAsyncResult ares) { }

	// RVA: 0x8CD4A30 Offset: 0x8CD4A30 VA: 0x8CD4A30
	internal void <.cctor>b__367_8(IAsyncResult ares) { }

	// RVA: 0x8CD4CF0 Offset: 0x8CD4CF0 VA: 0x8CD4CF0
	internal void <.cctor>b__367_9(IOAsyncResult ares) { }

	// RVA: 0x8CD4E18 Offset: 0x8CD4E18 VA: 0x8CD4E18
	internal void <.cctor>b__367_10(IAsyncResult ares) { }

	// RVA: 0x8CD50F0 Offset: 0x8CD50F0 VA: 0x8CD50F0
	internal void <.cctor>b__367_11(IOAsyncResult ares) { }

	// RVA: 0x8CD53DC Offset: 0x8CD53DC VA: 0x8CD53DC
	internal void <.cctor>b__367_12(IOAsyncResult ares) { }

	// RVA: 0x8CD5510 Offset: 0x8CD5510 VA: 0x8CD5510
	internal void <.cctor>b__367_13(IAsyncResult ares) { }

	// RVA: 0x8CD5808 Offset: 0x8CD5808 VA: 0x8CD5808
	internal void <.cctor>b__367_14(IOAsyncResult ares) { }

	// RVA: 0x8CD59C0 Offset: 0x8CD59C0 VA: 0x8CD59C0
	internal void <.cctor>b__367_15(IAsyncResult ares) { }

	// RVA: 0x8CD5C90 Offset: 0x8CD5C90 VA: 0x8CD5C90
	internal void <.cctor>b__367_16(IOAsyncResult ares) { }

	// RVA: 0x8CD5DC4 Offset: 0x8CD5DC4 VA: 0x8CD5DC4
	internal void <.cctor>b__367_17(IAsyncResult ares) { }
}

// Dll : System.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass355_0 // TypeDefIndex: 43405
{

	// Fields
	public Socket <>4__this; // 0x10
	public IOSelectorJob job; // 0x18
	public IntPtr handle; // 0x20

	// Methods

	// RVA: 0x8CD6094 Offset: 0x8CD6094 VA: 0x8CD6094
	public void .ctor() { }

	// RVA: 0x8CD609C Offset: 0x8CD609C VA: 0x8CD609C
	internal void <QueueIOSelectorJob>b__0(Task t) { }
}
