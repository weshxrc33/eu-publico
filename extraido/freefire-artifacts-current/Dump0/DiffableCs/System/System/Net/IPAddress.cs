// Dll : System.dll
// Namespace: System.Net
[Serializable]
public class IPAddress // TypeDefIndex: 43327
{

	// Fields
	public static readonly IPAddress Any; // 0x0
	public static readonly IPAddress Loopback; // 0x8
	public static readonly IPAddress Broadcast; // 0x10
	public static readonly IPAddress None; // 0x18
	internal const long LoopbackMask = 255;
	public static readonly IPAddress IPv6Any; // 0x20
	public static readonly IPAddress IPv6Loopback; // 0x28
	public static readonly IPAddress IPv6None; // 0x30
	private uint _addressOrScopeId; // 0x10
	private readonly ushort[] _numbers; // 0x18
	private string _toString; // 0x20
	private int _hashCode; // 0x28
	internal const int NumberOfLabels = 8;

	// Properties
	private bool IsIPv4 { get; }
	private bool IsIPv6 { get; }
	private uint PrivateAddress { get; set; }
	private uint PrivateScopeId { get; set; }
	public AddressFamily AddressFamily { get; }
	public long ScopeId { get; }
	public bool IsIPv6Multicast { get; }

	// Methods

	// RVA: 0x8CBD524 Offset: 0x8CBD524 VA: 0x8CBD524
	private bool get_IsIPv4() { }

	// RVA: 0x8CBD534 Offset: 0x8CBD534 VA: 0x8CBD534
	private bool get_IsIPv6() { }

	// RVA: 0x8CBD544 Offset: 0x8CBD544 VA: 0x8CBD544
	private uint get_PrivateAddress() { }

	// RVA: 0x8CBD54C Offset: 0x8CBD54C VA: 0x8CBD54C
	private void set_PrivateAddress(uint value) { }

	// RVA: 0x8CBD584 Offset: 0x8CBD584 VA: 0x8CBD584
	private uint get_PrivateScopeId() { }

	// RVA: 0x8CBD58C Offset: 0x8CBD58C VA: 0x8CBD58C
	private void set_PrivateScopeId(uint value) { }

	// RVA: 0x8CBD5C4 Offset: 0x8CBD5C4 VA: 0x8CBD5C4
	public void .ctor(long newAddress) { }

	// RVA: 0x8CBD654 Offset: 0x8CBD654 VA: 0x8CBD654
	public void .ctor(byte[] address, long scopeid) { }

	// RVA: 0x8CBD778 Offset: 0x8CBD778 VA: 0x8CBD778
	public void .ctor(ReadOnlySpan<byte> address, long scopeid) { }

	// RVA: 0x8CBD9AC Offset: 0x8CBD9AC VA: 0x8CBD9AC
	internal void .ctor(ushort* numbers, int numbersLength, uint scopeid) { }

	// RVA: 0x8CBDA74 Offset: 0x8CBDA74 VA: 0x8CBDA74
	private void .ctor(ushort[] numbers, uint scopeid) { }

	// RVA: 0x8CBDAD0 Offset: 0x8CBDAD0 VA: 0x8CBDAD0
	public void .ctor(byte[] address) { }

	// RVA: 0x8CBDB98 Offset: 0x8CBDB98 VA: 0x8CBDB98
	public void .ctor(ReadOnlySpan<byte> address) { }

	// RVA: 0x8CBDD88 Offset: 0x8CBDD88 VA: 0x8CBDD88
	public static bool TryParse(string ipString, out IPAddress address) { }

	// RVA: 0x8CBE064 Offset: 0x8CBE064 VA: 0x8CBE064
	public static IPAddress Parse(string ipString) { }

	// RVA: 0x8CBE100 Offset: 0x8CBE100 VA: 0x8CBE100
	public bool TryWriteBytes(Span<byte> destination, out int bytesWritten) { }

	// RVA: 0x8CBE430 Offset: 0x8CBE430 VA: 0x8CBE430
	private void WriteIPv6Bytes(Span<byte> destination) { }

	// RVA: 0x8CBE688 Offset: 0x8CBE688 VA: 0x8CBE688
	private void WriteIPv4Bytes(Span<byte> destination) { }

	// RVA: 0x8CBE6D8 Offset: 0x8CBE6D8 VA: 0x8CBE6D8
	public byte[] GetAddressBytes() { }

	// RVA: 0x8CBE7E0 Offset: 0x8CBE7E0 VA: 0x8CBE7E0
	public AddressFamily get_AddressFamily() { }

	// RVA: 0x8CBE7F8 Offset: 0x8CBE7F8 VA: 0x8CBE7F8
	public long get_ScopeId() { }

	// RVA: 0x8CBE84C Offset: 0x8CBE84C VA: 0x8CBE84C Slot: 3
	public override string ToString() { }

	// RVA: 0x8CBE994 Offset: 0x8CBE994 VA: 0x8CBE994
	public static long HostToNetworkOrder(long host) { }

	// RVA: 0x8CBE99C Offset: 0x8CBE99C VA: 0x8CBE99C
	public static int HostToNetworkOrder(int host) { }

	// RVA: 0x8CBE9A4 Offset: 0x8CBE9A4 VA: 0x8CBE9A4
	public static int NetworkToHostOrder(int network) { }

	// RVA: 0x8CBEA24 Offset: 0x8CBEA24 VA: 0x8CBEA24
	public bool get_IsIPv6Multicast() { }

	// RVA: 0x8CBEA58 Offset: 0x8CBEA58 VA: 0x8CBEA58
	internal bool Equals(object comparandObj, bool compareScopeId) { }

	// RVA: 0x8CBEC54 Offset: 0x8CBEC54 VA: 0x8CBEC54 Slot: 0
	public override bool Equals(object comparand) { }

	// RVA: 0x8CBEC5C Offset: 0x8CBEC5C VA: 0x8CBEC5C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8CBF04C Offset: 0x8CBF04C VA: 0x8CBF04C
	public IPAddress MapToIPv6() { }

	// RVA: 0x8CBD724 Offset: 0x8CBD724 VA: 0x8CBD724
	private static byte[] ThrowAddressNullException() { }

	// RVA: 0x8CBF15C Offset: 0x8CBF15C VA: 0x8CBF15C
	private static void .cctor() { }
}

// Dll : System.dll
// Namespace: 
private sealed class ReadOnlyIPAddress : IPAddress // TypeDefIndex: 43326
{

	// Methods

	// RVA: 0x8CBF410 Offset: 0x8CBF410 VA: 0x8CBF410
	public void .ctor(long newAddress) { }
}
