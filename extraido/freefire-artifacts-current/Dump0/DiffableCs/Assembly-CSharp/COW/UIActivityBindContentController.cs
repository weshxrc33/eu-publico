// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityBindContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15302
{

	// Fields
	private ClientActivityDesc m_Desc; // 0xB0
	private UIActivityBindContentView m_View; // 0xB8
	private UIModelActivity m_Model; // 0xC0

	// Methods

	// RVA: 0x192B960 Offset: 0x192B960 VA: 0x192B960
	public static ResourceID GetResourceID() { }

	// RVA: 0x192BA04 Offset: 0x192BA04 VA: 0x192BA04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x192BCFC Offset: 0x192BCFC VA: 0x192BCFC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x192BD6C Offset: 0x192BD6C VA: 0x192BD6C Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x192BFCC Offset: 0x192BFCC VA: 0x192BFCC
	private void OnCliamClick() { }

	// RVA: 0x192C0A8 Offset: 0x192C0A8 VA: 0x192C0A8
	private void OnTopUpClick() { }

	// RVA: 0x192BE78 Offset: 0x192BE78 VA: 0x192BE78
	private void RefreshActivityInfo() { }

	// RVA: 0x192C1A4 Offset: 0x192C1A4 VA: 0x192C1A4 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x192C228 Offset: 0x192C228 VA: 0x192C228 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x192C2D8 Offset: 0x192C2D8 VA: 0x192C2D8
	public void .ctor() { }

	// RVA: 0x192C2E0 Offset: 0x192C2E0 VA: 0x192C2E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x192C2E8 Offset: 0x192C2E8 VA: 0x192C2E8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x192C2F0 Offset: 0x192C2F0 VA: 0x192C2F0
	public void <>iFixBaseProxy_SetData(object P0) { }
}
