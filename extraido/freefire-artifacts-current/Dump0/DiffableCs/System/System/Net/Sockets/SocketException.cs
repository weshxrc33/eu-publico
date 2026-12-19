// Dll : System.dll
// Namespace: System.Net.Sockets
[Serializable]
public class SocketException : Win32Exception // TypeDefIndex: 43407
{

	// Fields
	private EndPoint m_EndPoint; // 0x90

	// Properties
	public override int ErrorCode { get; }
	public override string Message { get; }
	public SocketError SocketErrorCode { get; }

	// Methods

	// RVA: 0x8CD60F0 Offset: 0x8CD60F0 VA: 0x8CD60F0
	private static int WSAGetLastError_icall() { }

	// RVA: 0x8CD60F4 Offset: 0x8CD60F4 VA: 0x8CD60F4
	public void .ctor() { }

	// RVA: 0x8CD6120 Offset: 0x8CD6120 VA: 0x8CD6120
	internal void .ctor(int error, string message) { }

	// RVA: 0x8CD321C Offset: 0x8CD321C VA: 0x8CD321C
	public void .ctor(int errorCode) { }

	// RVA: 0x8CD59B8 Offset: 0x8CD59B8 VA: 0x8CD59B8
	internal void .ctor(SocketError socketError) { }

	// RVA: 0x8CD6128 Offset: 0x8CD6128 VA: 0x8CD6128
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x8CD6130 Offset: 0x8CD6130 VA: 0x8CD6130 Slot: 15
	public override int get_ErrorCode() { }

	// RVA: 0x8CD6138 Offset: 0x8CD6138 VA: 0x8CD6138 Slot: 5
	public override string get_Message() { }

	// RVA: 0x8CD3C98 Offset: 0x8CD3C98 VA: 0x8CD3C98
	public SocketError get_SocketErrorCode() { }
}
