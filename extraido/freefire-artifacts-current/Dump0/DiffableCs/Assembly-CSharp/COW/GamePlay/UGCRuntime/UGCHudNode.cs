// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCHudNode // TypeDefIndex: 38381
{

	// Fields
	public string entityID; // 0x10
	public string parent; // 0x18
	private List<string> _childList; // 0x20
	public Rect rect; // 0x28
	public string hudEntityID; // 0x30
	public int fileID; // 0x38

	// Properties
	public List<string> childList { get; set; }

	// Methods

	// RVA: 0x6F978A4 Offset: 0x6F978A4 VA: 0x6F978A4
	public List<string> get_childList() { }

	// RVA: 0x6F978FC Offset: 0x6F978FC VA: 0x6F978FC
	public void set_childList(List<string> value) { }

	// RVA: 0x6F979C4 Offset: 0x6F979C4 VA: 0x6F979C4
	public void .ctor(string entityID, string parentID, List<string> childList, Rect r, string hudID, int fileID) { }

	// RVA: 0x6F97A68 Offset: 0x6F97A68 VA: 0x6F97A68
	public void .ctor() { }

	// RVA: 0x6F97A70 Offset: 0x6F97A70 VA: 0x6F97A70
	public int removeChild(string entityID) { }
}
