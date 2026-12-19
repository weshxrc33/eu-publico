// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCStandardTabBaseItemController : UIBaseController // TypeDefIndex: 23778
{

	// Fields
	protected Action<string> SelectCallBack; // 0xB0
	protected UGCStandardTabItemViewData m_Data; // 0xB8

	// Methods

	// RVA: 0x410292C Offset: 0x410292C VA: 0x410292C Slot: 56
	public virtual void OnSelected() { }

	// RVA: 0x4102A8C Offset: 0x4102A8C VA: 0x4102A8C Slot: 57
	public virtual void OnUnSelected() { }

	// RVA: 0x4100738 Offset: 0x4100738 VA: 0x4100738
	public void SetItemSelectCallBack(Action<string> action) { }

	// RVA: 0x4102F9C Offset: 0x4102F9C VA: 0x4102F9C Slot: 58
	public virtual void Disappear() { }

	// RVA: 0x4103054 Offset: 0x4103054 VA: 0x4103054 Slot: 59
	public virtual void Appear() { }

	// RVA: 0x4102ED4 Offset: 0x4102ED4 VA: 0x4102ED4 Slot: 60
	public virtual int WidgetHeight() { }

	// RVA: 0x4103168 Offset: 0x4103168 VA: 0x4103168 Slot: 61
	public virtual void RefreshSize() { }

	// RVA: 0x4102B70 Offset: 0x4102B70 VA: 0x4102B70
	public void .ctor() { }
}
