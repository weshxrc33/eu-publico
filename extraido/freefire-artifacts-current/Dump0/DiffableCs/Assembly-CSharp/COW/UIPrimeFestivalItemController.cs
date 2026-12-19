// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimeFestivalItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18279
{

	// Fields
	private UIPrimeFestivalItemView m_View; // 0xB0
	private PrimeFestivalStatus m_PrimeFestivalStatus; // 0xB8
	private UIModelPrime m_ModelPrime; // 0xC0
	private PrimeFestivalDesc m_Desc; // 0xC8

	// Methods

	// RVA: 0x26E1060 Offset: 0x26E1060 VA: 0x26E1060
	public static ResourceID GetResourceID() { }

	// RVA: 0x26E110C Offset: 0x26E110C VA: 0x26E110C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26E13A4 Offset: 0x26E13A4 VA: 0x26E13A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26E0CE8 Offset: 0x26E0CE8 VA: 0x26E0CE8
	public void SetViewData(PrimeFestivalDesc desc) { }

	// RVA: 0x26E1808 Offset: 0x26E1808 VA: 0x26E1808
	private void OnButtonClick() { }

	// RVA: 0x26E1408 Offset: 0x26E1408 VA: 0x26E1408
	private void RefreshFestival() { }

	// RVA: 0x26E2918 Offset: 0x26E2918 VA: 0x26E2918
	private void UpdateBirthdayDesc() { }

	// RVA: 0x26E2B0C Offset: 0x26E2B0C VA: 0x26E2B0C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26E2C50 Offset: 0x26E2C50 VA: 0x26E2C50 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26E2CDC Offset: 0x26E2CDC VA: 0x26E2CDC
	public void .ctor() { }

	// RVA: 0x26E2D64 Offset: 0x26E2D64 VA: 0x26E2D64
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26E2D6C Offset: 0x26E2D6C VA: 0x26E2D6C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
