// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Metadata
[Usage]
[ComVisible(value__ = , )]
public sealed class SoapMethodAttribute : SoapAttribute // TypeDefIndex: 40669
{

	// Fields
	private string _responseElement; // 0x28
	private string _responseNamespace; // 0x30
	private string _returnElement; // 0x38
	private string _soapAction; // 0x40
	private bool _useAttribute; // 0x48
	private string _namespace; // 0x50

	// Properties
	public override bool UseAttribute { get; }
	public override string XmlNamespace { get; }

	// Methods

	// RVA: 0x8A1CDEC Offset: 0x8A1CDEC VA: 0x8A1CDEC
	public void .ctor() { }

	// RVA: 0x8A1CDF4 Offset: 0x8A1CDF4 VA: 0x8A1CDF4 Slot: 4
	public override bool get_UseAttribute() { }

	// RVA: 0x8A1CDFC Offset: 0x8A1CDFC VA: 0x8A1CDFC Slot: 5
	public override string get_XmlNamespace() { }

	// RVA: 0x8A1CE04 Offset: 0x8A1CE04 VA: 0x8A1CE04 Slot: 6
	internal override void SetReflectionObject(object reflectionObject) { }
}
