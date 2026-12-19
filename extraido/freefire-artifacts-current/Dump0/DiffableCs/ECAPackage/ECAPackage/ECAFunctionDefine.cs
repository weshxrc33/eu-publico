// Dll : ECAPackage.dll
// Namespace: ECAPackage
public class ECAFunctionDefine : ECADefineBase // TypeDefIndex: 44041
{

	// Fields
	private List<IECANameLabel> _properties; // 0xB8

	// Properties
	public IEnumerable<IECANameLabel> Parameters { get; }
	public virtual string ReturnType { get; }

	// Methods

	// RVA: 0x7812FA8 Offset: 0x7812FA8 VA: 0x7812FA8
	public void .ctor(string main, string name, string retType) { }

	// RVA: 0x781300C Offset: 0x781300C VA: 0x781300C
	public IEnumerable<IECANameLabel> get_Parameters() { }

	// RVA: 0x7813230 Offset: 0x7813230 VA: 0x7813230 Slot: 10
	public virtual string get_ReturnType() { }
}
