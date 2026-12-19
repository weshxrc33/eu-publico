// Dll : System.dll
// Namespace: System.Security.Cryptography.X509Certificates
public class X509Extension : AsnEncodedData // TypeDefIndex: 43251
{

	// Fields
	private bool _critical; // 0x20

	// Properties
	public bool Critical { get; set; }

	// Methods

	// RVA: 0x8CB3300 Offset: 0x8CB3300 VA: 0x8CB3300
	protected void .ctor() { }

	// RVA: 0x8CB5CF4 Offset: 0x8CB5CF4 VA: 0x8CB5CF4
	public bool get_Critical() { }

	// RVA: 0x8CB5CFC Offset: 0x8CB5CFC VA: 0x8CB5CFC
	public void set_Critical(bool value) { }

	// RVA: 0x8CB5D04 Offset: 0x8CB5D04 VA: 0x8CB5D04 Slot: 4
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x8CB3DD4 Offset: 0x8CB3DD4 VA: 0x8CB3DD4
	internal string FormatUnkownData(byte[] data) { }
}
