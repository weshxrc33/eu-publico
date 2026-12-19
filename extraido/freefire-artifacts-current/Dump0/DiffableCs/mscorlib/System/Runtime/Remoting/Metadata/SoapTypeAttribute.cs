// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Metadata
[Usage]
[ComVisible(value__ = , )]
public sealed class SoapTypeAttribute : SoapAttribute // TypeDefIndex: 40671
{

	// Fields
	private bool _useAttribute; // 0x28
	private string _xmlElementName; // 0x30
	private string _xmlNamespace; // 0x38
	private string _xmlTypeName; // 0x40
	private string _xmlTypeNamespace; // 0x48
	private bool _isType; // 0x50
	private bool _isElement; // 0x51

	// Properties
	public override bool UseAttribute { get; }
	public string XmlElementName { get; }
	public override string XmlNamespace { get; }
	public string XmlTypeName { get; }
	public string XmlTypeNamespace { get; }
	internal bool IsInteropXmlElement { get; }
	internal bool IsInteropXmlType { get; }

	// Methods

	// RVA: 0x8A1D064 Offset: 0x8A1D064 VA: 0x8A1D064
	public void .ctor() { }

	// RVA: 0x8A1D06C Offset: 0x8A1D06C VA: 0x8A1D06C Slot: 4
	public override bool get_UseAttribute() { }

	// RVA: 0x8A1D074 Offset: 0x8A1D074 VA: 0x8A1D074
	public string get_XmlElementName() { }

	// RVA: 0x8A1D07C Offset: 0x8A1D07C VA: 0x8A1D07C Slot: 5
	public override string get_XmlNamespace() { }

	// RVA: 0x8A1D084 Offset: 0x8A1D084 VA: 0x8A1D084
	public string get_XmlTypeName() { }

	// RVA: 0x8A1D08C Offset: 0x8A1D08C VA: 0x8A1D08C
	public string get_XmlTypeNamespace() { }

	// RVA: 0x8A1D094 Offset: 0x8A1D094 VA: 0x8A1D094
	internal bool get_IsInteropXmlElement() { }

	// RVA: 0x8A1D09C Offset: 0x8A1D09C VA: 0x8A1D09C
	internal bool get_IsInteropXmlType() { }

	// RVA: 0x8A1D0A4 Offset: 0x8A1D0A4 VA: 0x8A1D0A4 Slot: 6
	internal override void SetReflectionObject(object reflectionObject) { }
}
