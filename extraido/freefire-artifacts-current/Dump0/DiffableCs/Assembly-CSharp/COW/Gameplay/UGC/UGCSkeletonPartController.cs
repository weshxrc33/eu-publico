// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCSkeletonPartController // TypeDefIndex: 32905
{

	// Fields
	protected EntityIndex m_entityIndex; // 0x10
	public UGCSkeletonBoneOwner SkeletonOwner; // 0x20
	protected UGCSkeletonPartControllerModule m_skeletonModule; // 0x28
	public bool IsDestroyed; // 0x30

	// Properties
	public virtual int SortValue { get; }

	// Methods

	// RVA: 0x579E654 Offset: 0x579E654 VA: 0x579E654 Slot: 4
	public virtual int get_SortValue() { }

	// RVA: 0x579E6B0 Offset: 0x579E6B0 VA: 0x579E6B0 Slot: 5
	public virtual void AttachUGCRuntime(UGCSkeletonPartControllerModule skeletonModule, EntityIndex entityIndex) { }

	// RVA: 0x579E750 Offset: 0x579E750 VA: 0x579E750 Slot: 6
	public virtual void LateUpdateController() { }

	// RVA: 0x579E7AC Offset: 0x579E7AC VA: 0x579E7AC Slot: 7
	public virtual void DestroyController() { }

	// RVA: 0x579E810 Offset: 0x579E810 VA: 0x579E810
	public void .ctor() { }
}
