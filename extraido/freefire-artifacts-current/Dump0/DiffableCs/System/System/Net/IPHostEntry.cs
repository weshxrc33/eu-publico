// Dll : System.dll
// Namespace: System.Net
public class IPHostEntry // TypeDefIndex: 43332
{

	// Fields
	private string hostName; // 0x10
	private string[] aliases; // 0x18
	private IPAddress[] addressList; // 0x20
	internal bool isTrustedHost; // 0x28

	// Properties
	public string HostName { set; }
	public string[] Aliases { set; }
	public IPAddress[] AddressList { get; set; }

	// Methods

	// RVA: 0x8CC0A20 Offset: 0x8CC0A20 VA: 0x8CC0A20
	public void set_HostName(string value) { }

	// RVA: 0x8CC0A28 Offset: 0x8CC0A28 VA: 0x8CC0A28
	public void set_Aliases(string[] value) { }

	// RVA: 0x8CC0A30 Offset: 0x8CC0A30 VA: 0x8CC0A30
	public IPAddress[] get_AddressList() { }

	// RVA: 0x8CC0A38 Offset: 0x8CC0A38 VA: 0x8CC0A38
	public void set_AddressList(IPAddress[] value) { }

	// RVA: 0x8CC0A40 Offset: 0x8CC0A40 VA: 0x8CC0A40
	public void .ctor() { }
}
