// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINIP26_GachaInfoCDNController : UIBaseController // TypeDefIndex: 22885
{

	// Fields
	private const float INFO_CDN_INTERVAL = 5;
	private UINIP26_GachaInfoCDNView m_View; // 0xB0
	private List<UINetworkTexture> m_InfoCDNList; // 0xB8
	private int m_ShowingInfoCDNIndex; // 0xC0
	private uint m_InfoCDNCycleDelayCall; // 0xC4

	// Methods

	// RVA: 0x3D0E854 Offset: 0x3D0E854 VA: 0x3D0E854
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D0E908 Offset: 0x3D0E908 VA: 0x3D0E908 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D0EB4C Offset: 0x3D0EB4C VA: 0x3D0EB4C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D0EC18 Offset: 0x3D0EC18 VA: 0x3D0EC18
	public void StopDownload() { }

	// RVA: 0x3D0ED9C Offset: 0x3D0ED9C VA: 0x3D0ED9C
	public bool TryShowInfoCDN(List<AdvertDesc> adList) { }

	// RVA: 0x3D0F3FC Offset: 0x3D0F3FC VA: 0x3D0F3FC
	private void InfoCDNCycle() { }

	// RVA: 0x3D0F4DC Offset: 0x3D0F4DC VA: 0x3D0F4DC
	public void .ctor() { }

	// RVA: 0x3D0F594 Offset: 0x3D0F594 VA: 0x3D0F594
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D0F59C Offset: 0x3D0F59C VA: 0x3D0F59C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
