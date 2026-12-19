// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarV2RoundChangeController : UIBaseController // TypeDefIndex: 20142
{

	// Fields
	private UIModelClanWarV2 m_ModelWar; // 0xB0
	private ClanWarV2Stage m_Stage; // 0xB8
	private UIClanWarV2RoundChangeView m_View; // 0xC0
	private Action m_OnCloseBtn; // 0xC8

	// Methods

	// RVA: 0x2F5E60C Offset: 0x2F5E60C VA: 0x2F5E60C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F5E6B8 Offset: 0x2F5E6B8 VA: 0x2F5E6B8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F5EC00 Offset: 0x2F5EC00 VA: 0x2F5EC00 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2F5EC7C Offset: 0x2F5EC7C VA: 0x2F5EC7C
	public void SetCloseBtnAction(Action func) { }

	// RVA: 0x2F5ED78 Offset: 0x2F5ED78 VA: 0x2F5ED78
	private void OnCloseBtn() { }

	// RVA: 0x2F5E940 Offset: 0x2F5E940 VA: 0x2F5E940
	private void RefreshView() { }

	// RVA: 0x2F5EDDC Offset: 0x2F5EDDC VA: 0x2F5EDDC
	private void RefreshRoundTrans() { }

	// RVA: 0x2F5F0A0 Offset: 0x2F5F0A0 VA: 0x2F5F0A0
	private void RefreshSeasonTrans() { }

	// RVA: 0x2F5F570 Offset: 0x2F5F570 VA: 0x2F5F570
	public void .ctor() { }

	// RVA: 0x2F5F5F8 Offset: 0x2F5F5F8 VA: 0x2F5F5F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F5F600 Offset: 0x2F5F600 VA: 0x2F5F600
	public void <>iFixBaseProxy_OnUIClose() { }
}
