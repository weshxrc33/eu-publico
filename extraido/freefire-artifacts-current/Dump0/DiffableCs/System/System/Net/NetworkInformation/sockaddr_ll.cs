// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal struct sockaddr_ll // TypeDefIndex: 43364
{

	// Fields
	public ushort sll_family; // 0x0
	public ushort sll_protocol; // 0x2
	public int sll_ifindex; // 0x4
	public ushort sll_hatype; // 0x8
	public byte sll_pkttype; // 0xA
	public byte sll_halen; // 0xB
	public byte[] sll_addr; // 0x10
}
