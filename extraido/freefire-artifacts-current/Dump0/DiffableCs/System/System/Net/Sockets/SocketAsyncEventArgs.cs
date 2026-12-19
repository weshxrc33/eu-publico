// Dll : System.dll
// Namespace: System.Net.Sockets
public class SocketAsyncEventArgs : EventArgs, IDisposable // TypeDefIndex: 43428
{

	// Fields
	private bool disposed; // 0x10
	internal int in_progress; // 0x14
	private EndPoint remote_ep; // 0x18
	private Socket current_socket; // 0x20
	internal SocketAsyncResult socket_async_result; // 0x28
	[CompilerGenerated]
	private Exception <ConnectByNameError>k__BackingField; // 0x30
	[CompilerGenerated]
	private Socket <AcceptSocket>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <BytesTransferred>k__BackingField; // 0x40
	[CompilerGenerated]
	private bool <DisconnectReuseSocket>k__BackingField; // 0x44
	[CompilerGenerated]
	private SocketAsyncOperation <LastOperation>k__BackingField; // 0x48
	[CompilerGenerated]
	private IPPacketInformation <ReceiveMessageFromPacketInfo>k__BackingField; // 0x50
	[CompilerGenerated]
	private SendPacketsElement[] <SendPacketsElements>k__BackingField; // 0x60
	[CompilerGenerated]
	private TransmitFileOptions <SendPacketsFlags>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <SendPacketsSendSize>k__BackingField; // 0x6C
	[CompilerGenerated]
	private SocketError <SocketError>k__BackingField; // 0x70
	[CompilerGenerated]
	private SocketFlags <SocketFlags>k__BackingField; // 0x74
	[CompilerGenerated]
	private object <UserToken>k__BackingField; // 0x78
	[CompilerGenerated]
	private EventHandler<SocketAsyncEventArgs> Completed; // 0x80
	private Memory<byte> _buffer; // 0x88
	private int _offset; // 0x98
	private int _count; // 0x9C
	private bool _bufferIsExplicitArray; // 0xA0
	private IList<ArraySegment<byte>> _bufferList; // 0xA8
	private List<ArraySegment<byte>> _bufferListInternal; // 0xB0

	// Properties
	public Socket AcceptSocket { get; set; }
	public int BytesTransferred { get; set; }
	public EndPoint RemoteEndPoint { set; }
	public SocketError SocketError { get; set; }
	public object UserToken { get; set; }
	internal Socket CurrentSocket { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8CD8F8C Offset: 0x8CD8F8C VA: 0x8CD8F8C
	public Socket get_AcceptSocket() { }

	[CompilerGenerated]
	// RVA: 0x8CD8F94 Offset: 0x8CD8F94 VA: 0x8CD8F94
	public void set_AcceptSocket(Socket value) { }

	[CompilerGenerated]
	// RVA: 0x8CD8F9C Offset: 0x8CD8F9C VA: 0x8CD8F9C
	public int get_BytesTransferred() { }

	[CompilerGenerated]
	// RVA: 0x8CD8FA4 Offset: 0x8CD8FA4 VA: 0x8CD8FA4
	private void set_BytesTransferred(int value) { }

	// RVA: 0x8CD8FAC Offset: 0x8CD8FAC VA: 0x8CD8FAC
	public void set_RemoteEndPoint(EndPoint value) { }

	[CompilerGenerated]
	// RVA: 0x8CD8FB4 Offset: 0x8CD8FB4 VA: 0x8CD8FB4
	public SocketError get_SocketError() { }

	[CompilerGenerated]
	// RVA: 0x8CD8FBC Offset: 0x8CD8FBC VA: 0x8CD8FBC
	public void set_SocketError(SocketError value) { }

	[CompilerGenerated]
	// RVA: 0x8CD8FC4 Offset: 0x8CD8FC4 VA: 0x8CD8FC4
	public object get_UserToken() { }

	[CompilerGenerated]
	// RVA: 0x8CD8FCC Offset: 0x8CD8FCC VA: 0x8CD8FCC
	public void set_UserToken(object value) { }

	// RVA: 0x8CD2340 Offset: 0x8CD2340 VA: 0x8CD2340
	internal void .ctor(bool flowExecutionContext) { }

	// RVA: 0x8CD8FDC Offset: 0x8CD8FDC VA: 0x8CD8FDC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8CD8FEC Offset: 0x8CD8FEC VA: 0x8CD8FEC
	private void Dispose(bool disposing) { }

	// RVA: 0x8CD9000 Offset: 0x8CD9000 VA: 0x8CD9000 Slot: 4
	public void Dispose() { }

	// RVA: 0x8CD50E8 Offset: 0x8CD50E8 VA: 0x8CD50E8
	internal void SetBytesTransferred(int value) { }

	// RVA: 0x8CD90A0 Offset: 0x8CD90A0 VA: 0x8CD90A0
	internal Socket get_CurrentSocket() { }

	// RVA: 0x8CD90A8 Offset: 0x8CD90A8 VA: 0x8CD90A8
	internal void Complete_internal() { }

	// RVA: 0x8CD90E4 Offset: 0x8CD90E4 VA: 0x8CD90E4 Slot: 5
	protected virtual void OnCompleted(SocketAsyncEventArgs e) { }
}
