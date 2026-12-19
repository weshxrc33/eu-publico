// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaUnlimitedChestInfoCDNController : UIBaseController // TypeDefIndex: 20832
{

	// Fields
	private const float INFO_CDN_INTERVAL = 5;
	private UIGachaUnlimitedChestInfoCDNView m_View; // 0xB0
	private List<UINetworkTexture> m_InfoCDNList; // 0xB8
	private int m_ShowingInfoCDNIndex; // 0xC0
	private uint m_InfoCDNCycleDelayCall; // 0xC4

	// Methods

	// RVA: 0x329CBF0 Offset: 0x329CBF0 VA: 0x329CBF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x329CCA4 Offset: 0x329CCA4 VA: 0x329CCA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x329CEE8 Offset: 0x329CEE8 VA: 0x329CEE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x329CFB4 Offset: 0x329CFB4 VA: 0x329CFB4
	public void StopDownload() { }

	// RVA: 0x329D178 Offset: 0x329D178 VA: 0x329D178
	public bool TryShowInfoCDN(List<AdvertDesc> adList) { }

	// RVA: 0x329D7D8 Offset: 0x329D7D8 VA: 0x329D7D8
	private void InfoCDNCycle() { }

	// RVA: 0x329D8B8 Offset: 0x329D8B8 VA: 0x329D8B8
	public void .ctor() { }

	// RVA: 0x329D970 Offset: 0x329D970 VA: 0x329D970
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x329D978 Offset: 0x329D978 VA: 0x329D978
	public void <>iFixBaseProxy_OnUIDestory() { }
}
