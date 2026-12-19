// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting.Metadata
[ComVisible(true)]
public class SoapAttribute : Attribute // TypeDefIndex: 40667
{

	// Fields
	private bool _useAttribute; // 0x10
	protected string ProtXmlNamespace; // 0x18
	protected object ReflectInfo; // 0x20

	// Properties
	public virtual bool UseAttribute { get; }
	public virtual string XmlNamespace { get; }

	// Methods

	// RVA: 0x8A1CCE4 Offset: 0x8A1CCE4 VA: 0x8A1CCE4
	public void .ctor() { }

	// RVA: 0x8A1CCEC Offset: 0x8A1CCEC VA: 0x8A1CCEC Slot: 4
	public virtual bool get_UseAttribute() { }

	// RVA: 0x8A1CCF4 Offset: 0x8A1CCF4 VA: 0x8A1CCF4 Slot: 5
	public virtual string get_XmlNamespace() { }

	// RVA: 0x8A1CCFC Offset: 0x8A1CCFC VA: 0x8A1CCFC Slot: 6
	internal virtual void SetReflectionObject(object reflectionObject) { }
}
