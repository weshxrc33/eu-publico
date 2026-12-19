// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CustomABReleaserMgr // TypeDefIndex: 12148
{

	// Fields
	private static CustomABReleaserMgr m_Instance; // 0x0
	private List<string> m_StringLUT; // 0x10
	private Dictionary<int, int> m_ABInstanceID2ABPath; // 0x18
	private Dictionary<int, int> m_ABPath2RefCount; // 0x20
	private Dictionary<int, int[]> m_ABPath2Dependencies; // 0x28
	private HashSet<int> m_IgnoreHash; // 0x30
	private List<int> m_ClearKeysCache1; // 0x38
	private List<int> m_ClearKeysCache2; // 0x40
	private bool m_Enable; // 0x48
	private bool m_IsValid; // 0x49

	// Properties
	public static CustomABReleaserMgr instance { get; }

	// Methods

	// RVA: 0x53449A0 Offset: 0x53449A0 VA: 0x53449A0
	public static CustomABReleaserMgr get_instance() { }

	// RVA: 0x53451F4 Offset: 0x53451F4 VA: 0x53451F4
	public void Init() { }

	// RVA: 0x5345594 Offset: 0x5345594 VA: 0x5345594
	public void Clear() { }

	// RVA: 0x5344F8C Offset: 0x5344F8C VA: 0x5344F8C
	public bool GetEnable() { }

	// RVA: 0x53456F0 Offset: 0x53456F0 VA: 0x53456F0
	public void SetValid(bool isValid) { }

	// RVA: 0x5344A68 Offset: 0x5344A68 VA: 0x5344A68
	public bool GetValid() { }

	// RVA: 0x5344AC0 Offset: 0x5344AC0 VA: 0x5344AC0
	public bool IsManaged(int abInstanceID) { }

	// RVA: 0x534575C Offset: 0x534575C VA: 0x534575C
	private void IncreaseRefCount(int abPathIndex) { }

	// RVA: 0x534599C Offset: 0x534599C VA: 0x534599C
	private void DecreaseRefCount(int abPathIndex) { }

	// RVA: 0x5345DB4 Offset: 0x5345DB4 VA: 0x5345DB4
	public void Add(int abInstanceID, string abPath, string[] dependencies, bool isIgnore) { }

	// RVA: 0x5344B60 Offset: 0x5344B60 VA: 0x5344B60
	public void AttachComponent(GameObject go, int abInstanceID, bool isFromABInstance = true) { }

	// RVA: 0x5344FE4 Offset: 0x5344FE4 VA: 0x5344FE4
	public void Remove(int abInstanceID) { }

	// RVA: 0x5346544 Offset: 0x5346544 VA: 0x5346544
	private void Release() { }

	// RVA: 0x5346BDC Offset: 0x5346BDC VA: 0x5346BDC
	private bool RemoveStringLUTAt(int index) { }

	// RVA: 0x5346CD4 Offset: 0x5346CD4 VA: 0x5346CD4
	private bool LookUpStringIndex(string str, out int index) { }

	// RVA: 0x53463A4 Offset: 0x53463A4 VA: 0x53463A4
	private int CalculateStringIndex(string str) { }

	// RVA: 0x5345CA4 Offset: 0x5345CA4 VA: 0x5345CA4
	private string GetString(int index) { }

	// RVA: 0x53451EC Offset: 0x53451EC VA: 0x53451EC
	public void .ctor() { }
}
