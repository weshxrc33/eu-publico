// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class SlotOverlayRefsDic : ISlotOverlayRefs // TypeDefIndex: 1187
{

	// Fields
	internal readonly Dictionary<SlotDataAsset, short> m_SlotRefCount; // 0x10
	internal readonly Dictionary<OverlayDataAsset, short> m_OverlayRefCount; // 0x18
	protected Dictionary<UMAMeshAsset, short> m_MeshRefCount; // 0x20
	protected Dictionary<Texture, short> m_TextureRefCount; // 0x28

	// Methods

	// RVA: 0x1BCA654 Offset: 0x1BCA654 VA: 0x1BCA654
	public void InitMeshTexRefCounts(bool mesh, bool tex) { }

	// RVA: -1 Offset: -1
	private void InitRefsDic<T>(ref Dictionary<T, short> dic, bool create) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79ACB3C Offset: 0x79ACB3C VA: 0x79ACB3C
	|-SlotOverlayRefsDic.InitRefsDic<object>
	|
	|-RVA: 0x79ACC2C Offset: 0x79ACC2C VA: 0x79ACC2C
	|-SlotOverlayRefsDic.InitRefsDic<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1BCE8D8 Offset: 0x1BCE8D8 VA: 0x1BCE8D8 Slot: 4
	public bool HasRefs() { }

	// RVA: 0x1BCE974 Offset: 0x1BCE974 VA: 0x1BCE974 Slot: 5
	public void ClearRefs() { }

	// RVA: 0x1BCEA40 Offset: 0x1BCEA40 VA: 0x1BCEA40 Slot: 7
	public void GetRefedAssets(ICollection<SlotDataAsset> slots, ICollection<OverlayDataAsset> overlays) { }

	// RVA: 0x1BCEA80 Offset: 0x1BCEA80 VA: 0x1BCEA80 Slot: 6
	public short AddRefCount(bool isSlot, Object asset, short deltaCount) { }

	// RVA: 0x1BCED74 Offset: 0x1BCED74 VA: 0x1BCED74
	private short AddSlotRefCount(SlotDataAsset slot, short deltaCount) { }

	// RVA: 0x1BCEF78 Offset: 0x1BCEF78 VA: 0x1BCEF78
	private short AddOverlayRefCount(OverlayDataAsset overlay, short deltaCount) { }

	// RVA: 0x1BCEC9C Offset: 0x1BCEC9C VA: 0x1BCEC9C
	private void AddMeshRefCount(SlotDataAsset slot, short deltaCount) { }

	// RVA: 0x1BCEDE8 Offset: 0x1BCEDE8 VA: 0x1BCEDE8
	private void AddTextureRefCount(OverlayDataAsset overlay, short deltaCount) { }

	// RVA: -1 Offset: -1
	private short AddRefCount<T>(Dictionary<T, short> refs, T asset, short deltaCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79ACA78 Offset: 0x79ACA78 VA: 0x79ACA78
	|-SlotOverlayRefsDic.AddRefCount<object>
	*/

	// RVA: 0x1BC9350 Offset: 0x1BC9350 VA: 0x1BC9350
	public bool RemoveRefCount(bool isSlot, Object asset) { }

	// RVA: 0x1BCCC98 Offset: 0x1BCCC98 VA: 0x1BCCC98
	public bool RemoveIfNotRefed(UMAMeshAsset asset) { }

	// RVA: 0x1BCCF3C Offset: 0x1BCCF3C VA: 0x1BCCF3C
	public bool RemoveIfNotRefed(Texture asset) { }

	// RVA: 0x1BCCFA0 Offset: 0x1BCCFA0 VA: 0x1BCCFA0
	public bool ContainsTextureRef(Texture asset) { }

	// RVA: -1 Offset: -1
	private bool RemoveIfNotRefed<T>(Dictionary<T, short> refs, T asset) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79ACD40 Offset: 0x79ACD40 VA: 0x79ACD40
	|-SlotOverlayRefsDic.RemoveIfNotRefed<object>
	|
	|-RVA: 0x79ACDFC Offset: 0x79ACDFC VA: 0x79ACDFC
	|-SlotOverlayRefsDic.RemoveIfNotRefed<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x1BC8BA0 Offset: 0x1BC8BA0 VA: 0x1BC8BA0
	public void .ctor() { }
}
