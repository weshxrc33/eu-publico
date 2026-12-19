// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICustomParamUtil : MonoBehaviour // TypeDefIndex: 20329
{

	// Fields
	public List<UICustomParamUtil.ParamKeyValue> paramList; // 0x20
	private Dictionary<string, string> m_ParamListDic; // 0x28

	// Properties
	private Dictionary<string, string> ParamListDic { get; }

	// Methods

	// RVA: 0x303745C Offset: 0x303745C VA: 0x303745C
	private Dictionary<string, string> get_ParamListDic() { }

	[IDTag(2)]
	// RVA: 0x30376C4 Offset: 0x30376C4 VA: 0x30376C4
	public bool TryGetValue(string name, ref int result) { }

	[IDTag(1)]
	// RVA: 0x303790C Offset: 0x303790C VA: 0x303790C
	public bool TryGetValue(string name, ref float result) { }

	[IDTag(3)]
	// RVA: 0x3037B54 Offset: 0x3037B54 VA: 0x3037B54
	public bool TryGetValue(string name, ref Color result) { }

	[IDTag(0)]
	// RVA: 0x3037D9C Offset: 0x3037D9C VA: 0x3037D9C
	public bool TryGetValue(string name, ref string result) { }

	// RVA: 0x3037F40 Offset: 0x3037F40 VA: 0x3037F40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ParamKeyValue // TypeDefIndex: 20328
{

	// Fields
	public string name; // 0x10
	public string value; // 0x18

	// Methods

	// RVA: 0x3037F48 Offset: 0x3037F48 VA: 0x3037F48
	public void .ctor() { }
}
