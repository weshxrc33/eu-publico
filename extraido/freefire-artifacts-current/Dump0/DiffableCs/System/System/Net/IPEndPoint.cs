// Dll : System.dll
// Namespace: System.Net
[Serializable]
public class IPEndPoint : EndPoint // TypeDefIndex: 43329
{

	// Fields
	public const int MinPort = 0;
	public const int MaxPort = 65535;
	private IPAddress _address; // 0x10
	private int _port; // 0x18
	internal const int AnyPort = 0;
	internal static IPEndPoint Any; // 0x0
	internal static IPEndPoint IPv6Any; // 0x8

	// Properties
	public override AddressFamily AddressFamily { get; }
	public IPAddress Address { get; }
	public int Port { get; }

	// Methods

	// RVA: 0x8CC00AC Offset: 0x8CC00AC VA: 0x8CC00AC Slot: 4
	public override AddressFamily get_AddressFamily() { }

	// RVA: 0x8CC00D8 Offset: 0x8CC00D8 VA: 0x8CC00D8
	public void .ctor(IPAddress address, int port) { }

	// RVA: 0x8CC01C0 Offset: 0x8CC01C0 VA: 0x8CC01C0
	public IPAddress get_Address() { }

	// RVA: 0x8CC01C8 Offset: 0x8CC01C8 VA: 0x8CC01C8
	public int get_Port() { }

	// RVA: 0x8CC01D0 Offset: 0x8CC01D0 VA: 0x8CC01D0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8CC02A4 Offset: 0x8CC02A4 VA: 0x8CC02A4 Slot: 5
	public override SocketAddress Serialize() { }

	// RVA: 0x8CC03AC Offset: 0x8CC03AC VA: 0x8CC03AC Slot: 6
	public override EndPoint Create(SocketAddress socketAddress) { }

	// RVA: 0x8CC0684 Offset: 0x8CC0684 VA: 0x8CC0684 Slot: 0
	public override bool Equals(object comparand) { }

	// RVA: 0x8CC076C Offset: 0x8CC076C VA: 0x8CC076C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8CC07B4 Offset: 0x8CC07B4 VA: 0x8CC07B4
	private static void .cctor() { }
}
