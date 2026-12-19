// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopLuckyShareController : UIPopupWindowController // TypeDefIndex: 18078
{

	// Fields
	private UIMysteryShopLuckyShareView m_View; // 0xF0
	private UIModelMysteryShop m_Model; // 0xF8
	private UIMysteryShopNumberController m_NumberCtrl; // 0x100
	private uint m_ScreenShotDelayCall; // 0x108
	private Action m_OnSharePreviewClosed; // 0x110
	private ImageSharePreviewSourceType m_SourceType; // 0x118
	private bool m_HasShareData; // 0x11C
	private uint m_ShareDiscount; // 0x120
	private uint m_ShareResultType; // 0x124

	// Methods

	// RVA: 0x261A65C Offset: 0x261A65C VA: 0x261A65C
	public static ResourceID GetResourceID() { }

	// RVA: 0x261A710 Offset: 0x261A710 VA: 0x261A710 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x261A908 Offset: 0x261A908 VA: 0x261A908 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x261AA08 Offset: 0x261AA08 VA: 0x261AA08 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2618D10 Offset: 0x2618D10 VA: 0x2618D10
	public void ShareLuckyDiscount(uint discount, uint resultType, Action onSharePreviewClosed, ImageSharePreviewSourceType sourceType = 1) { }

	// RVA: 0x261ABE4 Offset: 0x261ABE4 VA: 0x261ABE4 Slot: 49
	public override void AfterSharePreview() { }

	// RVA: 0x261AC78 Offset: 0x261AC78 VA: 0x261AC78
	private void RefreshDiscount(uint discount, uint resultType) { }

	// RVA: 0x261A974 Offset: 0x261A974 VA: 0x261A974
	private void RefreshShareContent() { }

	// RVA: 0x261AD9C Offset: 0x261AD9C VA: 0x261AD9C
	private bool EnsureNumberController() { }

	// RVA: 0x261AFF0 Offset: 0x261AFF0 VA: 0x261AFF0
	private void LoadShareBg() { }

	// RVA: 0x261B334 Offset: 0x261B334 VA: 0x261B334
	private void OnShareBgDownloadFinished(ResultTextureInfo info) { }

	// RVA: 0x261B1FC Offset: 0x261B1FC VA: 0x261B1FC
	private void TryScreenShot() { }

	// RVA: 0x261B39C Offset: 0x261B39C VA: 0x261B39C
	private ShareSettingDesc GetShareSetting() { }

	// RVA: 0x261B48C Offset: 0x261B48C VA: 0x261B48C
	private ShareSettingDesc CloneShareSetting(ShareSettingDesc source) { }

	// RVA: 0x261AB28 Offset: 0x261AB28 VA: 0x261AB28
	private void ClearScreenShotDelayCall() { }

	// RVA: 0x261B630 Offset: 0x261B630 VA: 0x261B630
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x261B640 Offset: 0x261B640 VA: 0x261B640
	private void <TryScreenShot>b__20_0() { }

	// RVA: 0x261B840 Offset: 0x261B840 VA: 0x261B840
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x261B848 Offset: 0x261B848 VA: 0x261B848
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x261B850 Offset: 0x261B850 VA: 0x261B850
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x261B858 Offset: 0x261B858 VA: 0x261B858
	public void <>iFixBaseProxy_AfterSharePreview() { }
}
