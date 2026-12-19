// Dll : System.dll
// Namespace: System
public class UriBuilder // TypeDefIndex: 43158
{

	// Fields
	private bool _changed; // 0x10
	private string _fragment; // 0x18
	private string _host; // 0x20
	private string _password; // 0x28
	private string _path; // 0x30
	private int _port; // 0x38
	private string _query; // 0x40
	private string _scheme; // 0x48
	private string _schemeDelimiter; // 0x50
	private Uri _uri; // 0x58
	private string _username; // 0x60

	// Properties
	public string Host { set; }
	public string Path { set; }
	public string Query { set; }
	public string Scheme { set; }
	public Uri Uri { get; }

	// Methods

	// RVA: 0x8C84EDC Offset: 0x8C84EDC VA: 0x8C84EDC
	public void .ctor(Uri uri) { }

	// RVA: 0x8C850B4 Offset: 0x8C850B4 VA: 0x8C850B4
	private void Init(Uri uri) { }

	// RVA: 0x8C85484 Offset: 0x8C85484 VA: 0x8C85484
	public void .ctor(string schemeName, string hostName) { }

	// RVA: 0x8C85784 Offset: 0x8C85784 VA: 0x8C85784
	public void set_Host(string value) { }

	// RVA: 0x8C858A4 Offset: 0x8C858A4 VA: 0x8C858A4
	public void set_Path(string value) { }

	// RVA: 0x8C85970 Offset: 0x8C85970 VA: 0x8C85970
	public void set_Query(string value) { }

	// RVA: 0x8C85628 Offset: 0x8C85628 VA: 0x8C85628
	public void set_Scheme(string value) { }

	// RVA: 0x8C85A3C Offset: 0x8C85A3C VA: 0x8C85A3C
	public Uri get_Uri() { }

	// RVA: 0x8C85B10 Offset: 0x8C85B10 VA: 0x8C85B10 Slot: 0
	public override bool Equals(object rparam) { }

	// RVA: 0x8C85B84 Offset: 0x8C85B84 VA: 0x8C85B84 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8C85294 Offset: 0x8C85294 VA: 0x8C85294
	private void SetFieldsFromUri(Uri uri) { }

	// RVA: 0x8C85BC4 Offset: 0x8C85BC4 VA: 0x8C85BC4 Slot: 3
	public override string ToString() { }
}
