// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIManagedMapContentIconController : UIBaseController, IObjectPoolCallback // TypeDefIndex: 18030
{

	// Fields
	private bool m_IsInPool; // 0xAA
	protected UIMapUtil.EMapType m_MapType; // 0xAC

	// Methods

	// RVA: 0x26047EC Offset: 0x26047EC VA: 0x26047EC Slot: 56
	public void OnAllocated() { }

	// RVA: 0x260484C Offset: 0x260484C VA: 0x260484C Slot: 57
	public void OnCollected() { }

	// RVA: 0x26048CC Offset: 0x26048CC VA: 0x26048CC Slot: 58
	public bool IsInPool() { }

	// RVA: 0x2604678 Offset: 0x2604678 VA: 0x2604678 Slot: 59
	public virtual bool KeepRotationUp() { }

	// RVA: 0x2604730 Offset: 0x2604730 VA: 0x2604730 Slot: 60
	public virtual bool KeepVisuallyConstantWhenScale() { }

	// RVA: 0x25FDF34 Offset: 0x25FDF34 VA: 0x25FDF34
	public void SetLocalPosition(Vector3 localPosition) { }

	// RVA: 0x25FA378 Offset: 0x25FA378 VA: 0x25FA378 Slot: 61
	public virtual void SetLocalRotation(Quaternion localRotation) { }

	// RVA: 0x25FA2D0 Offset: 0x25FA2D0 VA: 0x25FA2D0 Slot: 62
	public virtual void SetLocalScale(Vector3 localScale) { }

	// RVA: 0x25F95A4 Offset: 0x25F95A4 VA: 0x25F95A4 Slot: 63
	public virtual void SetViewData(object viewData) { }

	// RVA: 0x2602AA0 Offset: 0x2602AA0 VA: 0x2602AA0 Slot: 64
	public virtual void OnTrackedPlayerChanged(HMGPJFPFGNN trackedPlayer) { }

	// RVA: 0x25FA434 Offset: 0x25FA434 VA: 0x25FA434 Slot: 65
	public virtual bool IconBoundsContainsPos(Vector3 position) { }

	// RVA: 0x25FA6F0 Offset: 0x25FA6F0 VA: 0x25FA6F0 Slot: 66
	protected virtual Nullable<Bounds> GetIconBounds() { }

	// RVA: 0x2604924 Offset: 0x2604924 VA: 0x2604924
	public void SetMapType(UIMapUtil.EMapType mapType) { }

	//  Slot: 67
	protected abstract void RestoreBeforeRecycled();

	// RVA: 0x25FA1D8 Offset: 0x25FA1D8 VA: 0x25FA1D8
	protected void .ctor() { }
}
