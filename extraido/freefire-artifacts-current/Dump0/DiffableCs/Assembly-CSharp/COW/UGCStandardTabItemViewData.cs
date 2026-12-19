// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCStandardTabItemViewData // TypeDefIndex: 23775
{

	// Fields
	public string key; // 0x10
	public string tabName; // 0x18
	public Action onClick; // 0x20
	public object extraPara; // 0x28
	public bool visiable; // 0x30
	public bool isSelected; // 0x31
	public List<UGCStandardTabItemViewData> subTabs; // 0x38
	public UIUGCStandardTabBaseItemController tabCtrl; // 0x40
	public bool inAnim; // 0x48

	// Methods

	// RVA: 0x40FFF8C Offset: 0x40FFF8C VA: 0x40FFF8C
	public void .ctor(string key, string tabName, List<UGCStandardTabItemViewData> subTabs, Action onClick, object extraPara, bool visiable = true) { }
}
