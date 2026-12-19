// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2SpecialEntranceController : UIBaseController // TypeDefIndex: 22615
{

	// Fields
	private UILobbyV2SpecialEntranceView m_View; // 0xB0
	private UIModelCDNAd m_ModelCDN; // 0xB8
	private AdvertDesc m_SpeicalCDN; // 0xC0
	private UIModelRelayMart m_ModelRelayMart; // 0xC8
	private UITipsNormalController m_TipsCtrl; // 0xD0
	private ResourceID m_VFXResId; // 0xD8
	private GameObject m_VFXObj; // 0xE0

	// Methods

	// RVA: 0x3BC641C Offset: 0x3BC641C VA: 0x3BC641C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3BC64C8 Offset: 0x3BC64C8 VA: 0x3BC64C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3BC678C Offset: 0x3BC678C VA: 0x3BC678C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3BC6924 Offset: 0x3BC6924 VA: 0x3BC6924
	public void RefreshData(AdvertDesc data) { }

	// RVA: 0x3BC7054 Offset: 0x3BC7054 VA: 0x3BC7054
	public void ResetTipsContainer(bool isShow) { }

	// RVA: 0x3BC70D0 Offset: 0x3BC70D0 VA: 0x3BC70D0
	private void OnSpecialEntranceBtnClick() { }

	// RVA: 0x3BC6B08 Offset: 0x3BC6B08 VA: 0x3BC6B08
	private void RefreshCountdownLabel() { }

	// RVA: 0x3BC6D78 Offset: 0x3BC6D78 VA: 0x3BC6D78
	private void InitTipsView() { }

	// RVA: 0x3BC6F10 Offset: 0x3BC6F10 VA: 0x3BC6F10
	private void RefreshVFX() { }

	// RVA: 0x3BC71B0 Offset: 0x3BC71B0 VA: 0x3BC71B0
	private void InstantVFXObj() { }

	// RVA: 0x3BC67F8 Offset: 0x3BC67F8 VA: 0x3BC67F8
	private void DestroyVFXObj() { }

	// RVA: 0x3BC747C Offset: 0x3BC747C VA: 0x3BC747C
	private EV2NavigationPageType GetSpecialEntranceType() { }

	// RVA: 0x3BC6CA8 Offset: 0x3BC6CA8 VA: 0x3BC6CA8
	private bool IsRelayMartSpecialEntrance() { }

	// RVA: 0x3BC74F4 Offset: 0x3BC74F4 VA: 0x3BC74F4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3BC75D0 Offset: 0x3BC75D0 VA: 0x3BC75D0
	private void <RefreshCountdownLabel>b__13_0() { }

	// RVA: 0x3BC75D8 Offset: 0x3BC75D8 VA: 0x3BC75D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3BC75E0 Offset: 0x3BC75E0 VA: 0x3BC75E0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
