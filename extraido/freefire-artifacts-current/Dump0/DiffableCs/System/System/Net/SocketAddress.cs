// Dll : System.dll
// Namespace: System.Net
[DefaultMember("Item")]
public class SocketAddress // TypeDefIndex: 43335
{

	// Fields
	internal int m_Size; // 0x10
	internal byte[] m_Buffer; // 0x18
	private bool m_changed; // 0x20
	private int m_hash; // 0x24

	// Properties
	public AddressFamily Family { get; }
	public int Size { get; }
	public byte Item { get; }

	// Methods

	// RVA: 0x8CC05B0 Offset: 0x8CC05B0 VA: 0x8CC05B0
	public AddressFamily get_Family() { }

	// RVA: 0x8CC0B78 Offset: 0x8CC0B78 VA: 0x8CC0B78
	public int get_Size() { }

	// RVA: 0x8CC0B80 Offset: 0x8CC0B80 VA: 0x8CC0B80
	public byte get_Item(int offset) { }

	// RVA: 0x8CC0C00 Offset: 0x8CC0C00 VA: 0x8CC0C00
	public void .ctor(AddressFamily family, int size) { }

	// RVA: 0x8CC0D38 Offset: 0x8CC0D38 VA: 0x8CC0D38
	internal void .ctor(IPAddress ipAddress) { }

	// RVA: 0x8CC034C Offset: 0x8CC034C VA: 0x8CC034C
	internal void .ctor(IPAddress ipaddress, int port) { }

	// RVA: 0x8CC1058 Offset: 0x8CC1058 VA: 0x8CC1058
	internal IPAddress GetIPAddress() { }

	// RVA: 0x8CC05E4 Offset: 0x8CC05E4 VA: 0x8CC05E4
	internal IPEndPoint GetIPEndPoint() { }

	// RVA: 0x8CC1234 Offset: 0x8CC1234 VA: 0x8CC1234 Slot: 0
	public override bool Equals(object comparand) { }

	// RVA: 0x8CC1340 Offset: 0x8CC1340 VA: 0x8CC1340 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8CC1870 Offset: 0x8CC1870 VA: 0x8CC1870 Slot: 3
	public override string ToString() { }
}
