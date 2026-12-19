// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class SkeletonPartLookAtController : UGCSkeletonPartController // TypeDefIndex: 32906
{

	// Fields
	private UGCSkeletonBone m_controlBone; // 0x38
	public Transform LookatTransform; // 0x40
	public bool AlignOwner; // 0x48
	private EntityIndex m_controlBoneIndex; // 0x50
	private EntityIndex m_lookatTargetIndex; // 0x60
	private string m_lookatTargetEntityID; // 0x70
	private UGCEntityRepDataItem m_targetPosItem; // 0x78

	// Properties
	public override int SortValue { get; }
	public UGCSkeletonBone ControlBone { get; set; }

	// Methods

	// RVA: 0x579E818 Offset: 0x579E818 VA: 0x579E818 Slot: 4
	public override int get_SortValue() { }

	// RVA: 0x579E920 Offset: 0x579E920 VA: 0x579E920
	public UGCSkeletonBone get_ControlBone() { }

	// RVA: 0x579E980 Offset: 0x579E980 VA: 0x579E980
	public void set_ControlBone(UGCSkeletonBone value) { }

	// RVA: 0x579EAD8 Offset: 0x579EAD8 VA: 0x579EAD8 Slot: 7
	public override void DestroyController() { }

	// RVA: 0x579EC54 Offset: 0x579EC54 VA: 0x579EC54 Slot: 6
	public override void LateUpdateController() { }

	// RVA: 0x579F3C4 Offset: 0x579F3C4 VA: 0x579F3C4
	public SkeletonPartLookAtController AttachUGCRuntime(UGCSkeletonPartControllerModule skeletonModule, EntityIndex entityIndex) { }

	// RVA: 0x579F548 Offset: 0x579F548 VA: 0x579F548
	public void Destroy() { }

	// RVA: 0x579F634 Offset: 0x579F634 VA: 0x579F634
	private void _OnUGCPropertyChanged(long propID, UGCSimpleValue itemValue) { }

	// RVA: 0x579F848 Offset: 0x579F848 VA: 0x579F848
	public void .ctor() { }

	// RVA: 0x579F850 Offset: 0x579F850 VA: 0x579F850
	public int <>iFixBaseProxy_get_SortValue() { }

	// RVA: 0x579F8AC Offset: 0x579F8AC VA: 0x579F8AC
	public void <>iFixBaseProxy_DestroyController() { }

	// RVA: 0x579F910 Offset: 0x579F910 VA: 0x579F910
	public void <>iFixBaseProxy_LateUpdateController() { }
}
