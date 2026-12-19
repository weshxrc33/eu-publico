// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIChatBaseContainerController : UIBaseController // TypeDefIndex: 19966
{

	// Methods

	//  Slot: 56
	public abstract GameObject GetContentNode();

	//  Slot: 57
	public abstract GameObject GetEmptyNode();

	//  Slot: 58
	public abstract UIScrollView GetMessageList();

	//  Slot: 59
	public abstract UITable2 GetMessageListTable2();

	// RVA: 0x2E7C2D0 Offset: 0x2E7C2D0 VA: 0x2E7C2D0 Slot: 60
	public virtual void InitWidget(Transform parent) { }

	//  Slot: 61
	public abstract void RefreshContentNode();

	// RVA: 0x2E7C440 Offset: 0x2E7C440 VA: 0x2E7C440
	protected void .ctor() { }
}
