// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2WeaponItemController : UIMallV2WeaponWidgetItemController // TypeDefIndex: 17747
{

	// Fields
	private StoreDesc m_StoreItem; // 0x280
	private bool m_NeedPlay; // 0x288
	private List<StoreDesc> m_MixStoreItem; // 0x290
	private uint m_WeaponType; // 0x298
	private uint m_WeaponId; // 0x29C

	// Methods

	// RVA: 0x242E6F4 Offset: 0x242E6F4 VA: 0x242E6F4 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x242E750 Offset: 0x242E750 VA: 0x242E750
	public static ResourceID GetResourceID() { }

	// RVA: 0x242E7FC Offset: 0x242E7FC VA: 0x242E7FC Slot: 69
	protected override void RefreshItemView() { }

	// RVA: 0x242EB00 Offset: 0x242EB00 VA: 0x242EB00
	public void SetShowItem(uint weaponType, uint weaponId) { }

	// RVA: 0x242EA5C Offset: 0x242EA5C VA: 0x242EA5C
	public void RefreshBoxTag() { }

	// RVA: 0x242EB98 Offset: 0x242EB98 VA: 0x242EB98 Slot: 76
	protected virtual void SetPriceLabel() { }

	// RVA: 0x242F3AC Offset: 0x242F3AC VA: 0x242F3AC
	private StoreDesc GetMixDiscountItem(List<StoreDesc> itemList) { }

	// RVA: 0x242F53C Offset: 0x242F53C VA: 0x242F53C Slot: 68
	protected override bool CanShowDiscountTag() { }

	// RVA: 0x242F5DC Offset: 0x242F5DC VA: 0x242F5DC Slot: 64
	protected override void SendItemClickEvent() { }

	// RVA: 0x242F73C Offset: 0x242F73C VA: 0x242F73C Slot: 65
	protected override void SendClothClickEvent() { }

	// RVA: 0x242F844 Offset: 0x242F844 VA: 0x242F844 Slot: 70
	protected override void ResetState() { }

	// RVA: 0x242F98C Offset: 0x242F98C VA: 0x242F98C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x242FBF0 Offset: 0x242FBF0 VA: 0x242FBF0 Slot: 74
	protected override void OnStartToggleMove() { }

	// RVA: 0x242FD08 Offset: 0x242FD08 VA: 0x242FD08 Slot: 75
	protected override void OnFinishToggleMove() { }

	// RVA: 0x242FE7C Offset: 0x242FE7C VA: 0x242FE7C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x242FEA4 Offset: 0x242FEA4 VA: 0x242FEA4
	private void <SetViewData>b__16_0() { }

	// RVA: 0x2430064 Offset: 0x2430064 VA: 0x2430064
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x243011C Offset: 0x243011C VA: 0x243011C
	public void <>iFixBaseProxy_RefreshItemView() { }

	// RVA: 0x2430124 Offset: 0x2430124 VA: 0x2430124
	public bool <>iFixBaseProxy_CanShowDiscountTag() { }

	// RVA: 0x243012C Offset: 0x243012C VA: 0x243012C
	public void <>iFixBaseProxy_SendItemClickEvent() { }

	// RVA: 0x2430134 Offset: 0x2430134 VA: 0x2430134
	public void <>iFixBaseProxy_SendClothClickEvent() { }

	// RVA: 0x243013C Offset: 0x243013C VA: 0x243013C
	public void <>iFixBaseProxy_ResetState() { }

	// RVA: 0x2430144 Offset: 0x2430144 VA: 0x2430144
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x243014C Offset: 0x243014C VA: 0x243014C
	public void <>iFixBaseProxy_OnStartToggleMove() { }

	// RVA: 0x2430154 Offset: 0x2430154 VA: 0x2430154
	public void <>iFixBaseProxy_OnFinishToggleMove() { }
}
