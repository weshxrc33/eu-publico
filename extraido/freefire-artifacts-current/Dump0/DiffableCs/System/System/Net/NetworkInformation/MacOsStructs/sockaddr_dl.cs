// Dll : System.dll
// Namespace: System.Net.NetworkInformation.MacOsStructs
internal struct sockaddr_dl // TypeDefIndex: 43383
{

	// Fields
	public byte sdl_len; // 0x0
	public byte sdl_family; // 0x1
	public ushort sdl_index; // 0x2
	public byte sdl_type; // 0x4
	public byte sdl_nlen; // 0x5
	public byte sdl_alen; // 0x6
	public byte sdl_slen; // 0x7
	public byte[] sdl_data; // 0x8

	// Methods

	// RVA: 0x8CC7394 Offset: 0x8CC7394 VA: 0x8CC7394
	internal void Read(IntPtr ptr) { }
}
