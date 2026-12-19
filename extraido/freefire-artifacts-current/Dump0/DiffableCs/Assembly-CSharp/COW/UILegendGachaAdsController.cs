// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILegendGachaAdsController : UIBaseController // TypeDefIndex: 20860
{

	// Fields
	private uint m_GachaID; // 0xAC
	private UILegendGachaAdsView m_View; // 0xB0
	private UICenterOnChild m_wrapCenter; // 0xB8
	private List<UILobbyAdItemController> m_AdItems; // 0xC0
	private int m_LastSelectedIndex; // 0xC8
	private List<UIModelLobbyAds.AdInfo> m_AdInfoList; // 0xD0
	private Vector3 m_ScrollViewOriginalLocalPosition; // 0xD8
	private uint m_AutoScrollDelayCallID; // 0xE4

	// Methods

	// RVA: 0x32B522C Offset: 0x32B522C VA: 0x32B522C
	public static ResourceID GetResourceID() { }

	// RVA: 0x32B52D8 Offset: 0x32B52D8 VA: 0x32B52D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32B55E4 Offset: 0x32B55E4 VA: 0x32B55E4
	private void OnLegendGachaAdClick() { }

	// RVA: 0x32B56A8 Offset: 0x32B56A8 VA: 0x32B56A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32B5774 Offset: 0x32B5774 VA: 0x32B5774
	public void RefreshUIData(uint gachaID, List<AdvertDesc> advertList) { }

	// RVA: 0x32B5FD8 Offset: 0x32B5FD8 VA: 0x32B5FD8
	private void OnAutoScrollAdItem() { }

	// RVA: 0x32B611C Offset: 0x32B611C VA: 0x32B611C
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x32B6260 Offset: 0x32B6260 VA: 0x32B6260
	public void .ctor() { }

	// RVA: 0x32B6380 Offset: 0x32B6380 VA: 0x32B6380
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32B6388 Offset: 0x32B6388 VA: 0x32B6388
	public void <>iFixBaseProxy_OnUIDestory() { }
}
