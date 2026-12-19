// Dll : ECAPackage.dll
// Namespace: ECAPackage
public class ECAVarTypeDefine : ECADefineBase // TypeDefIndex: 44040
{

	// Fields
	public bool IsGeneric; // 0xB8
	public bool IsEnum; // 0xB9
	public bool IsAlias; // 0xBA
	public bool IsFormalLogic; // 0xBB
	public string GenericType; // 0xC0
	public string[] ElementTypes; // 0xC8
	public HashSet<string> Bases; // 0xD0

	// Properties
	public string ElementType { get; }

	// Methods

	// RVA: 0x7812E6C Offset: 0x7812E6C VA: 0x7812E6C
	public string get_ElementType() { }

	// RVA: 0x7803DF4 Offset: 0x7803DF4 VA: 0x7803DF4
	public void .ctor(string main, string name, string ext) { }

	// RVA: 0x7812EDC Offset: 0x7812EDC VA: 0x7812EDC
	public ECAVarTypeDefine WithCategory(string category) { }

	// RVA: 0x7808878 Offset: 0x7808878 VA: 0x7808878
	public ECAVarTypeDefine WithLabel(string label) { }

	// RVA: 0x7812F04 Offset: 0x7812F04 VA: 0x7812F04
	public ECAVarTypeDefine WithValue(string v) { }
}
