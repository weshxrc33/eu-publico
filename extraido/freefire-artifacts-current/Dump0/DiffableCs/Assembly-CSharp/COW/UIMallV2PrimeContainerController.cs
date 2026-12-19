// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2PrimeContainerController : UIBaseController, IEasyList // TypeDefIndex: 18263
{

	// Fields
	private UIMallV2PrimeContainerView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private UICountDownController m_PrimeCountDownCtrl; // 0xC0
	private List<PrimeStoreItemDesc> m_DataList; // 0xC8
	private UIEasyListItemController m_CurrentItem; // 0xD0

	// Methods

	// RVA: 0x26D338C Offset: 0x26D338C VA: 0x26D338C
	public static ResourceID GetResourceID() { }

	// RVA: 0x26D3438 Offset: 0x26D3438 VA: 0x26D3438 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26D3724 Offset: 0x26D3724 VA: 0x26D3724
	public void RefreshPrimeCountDownShowState() { }

	// RVA: 0x26D3ABC Offset: 0x26D3ABC VA: 0x26D3ABC
	public void SetViewData(List<PrimeStoreItemDesc> primeItemDescList) { }

	// RVA: 0x26D3BD8 Offset: 0x26D3BD8 VA: 0x26D3BD8
	public UIEasyList GetEasyList() { }

	// RVA: 0x26D3C40 Offset: 0x26D3C40 VA: 0x26D3C40 Slot: 57
	private void GCommon.IEasyList.CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x26D3CB0 Offset: 0x26D3CB0 VA: 0x26D3CB0 Slot: 56
	private UIEasyListItemController GCommon.IEasyList.OpenItemController(Transform parent) { }

	// RVA: 0x26D3D90 Offset: 0x26D3D90 VA: 0x26D3D90
	internal void SelectItem(int index, bool force = false) { }

	// RVA: 0x26D4094 Offset: 0x26D4094 VA: 0x26D4094
	public void .ctor() { }

	// RVA: 0x26D411C Offset: 0x26D411C VA: 0x26D411C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18262
{

	// Fields
	public static readonly UIMallV2PrimeContainerController.<>c <>9; // 0x0
	public static OnFinished <>9__7_0; // 0x8

	// Methods

	// RVA: 0x26D4124 Offset: 0x26D4124 VA: 0x26D4124
	private static void .cctor() { }

	// RVA: 0x26D4188 Offset: 0x26D4188 VA: 0x26D4188
	public void .ctor() { }

	// RVA: 0x26D4190 Offset: 0x26D4190 VA: 0x26D4190
	internal void <RefreshPrimeCountDownShowState>b__7_0() { }
}
