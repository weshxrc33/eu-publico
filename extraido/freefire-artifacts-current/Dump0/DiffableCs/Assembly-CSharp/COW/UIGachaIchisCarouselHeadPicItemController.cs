// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisCarouselHeadPicItemController : UIBaseController // TypeDefIndex: 17101
{

	// Fields
	private UIGachaIchisCarouselHeadPicItemView m_View; // 0xB0
	private UIModelFriends m_ModelFriends; // 0xB8
	private ulong m_AccountId; // 0xC0
	private List<UIWidget> m_DepthWidgets; // 0xC8
	private List<int> m_OriginalDepths; // 0xD0
	private int m_AppliedDepthOffset; // 0xD8
	private bool m_HasAppliedDepthOffset; // 0xDC

	// Properties
	public ulong AccountId { get; }
	public UIWidget MainWidget { get; }

	// Methods

	// RVA: 0x20A1E54 Offset: 0x20A1E54 VA: 0x20A1E54
	public ulong get_AccountId() { }

	// RVA: 0x20A1EB4 Offset: 0x20A1EB4 VA: 0x20A1EB4
	public UIWidget get_MainWidget() { }

	// RVA: 0x20A1F2C Offset: 0x20A1F2C VA: 0x20A1F2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x20A1FE0 Offset: 0x20A1FE0 VA: 0x20A1FE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20A2388 Offset: 0x20A2388 VA: 0x20A2388 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20A2458 Offset: 0x20A2458 VA: 0x20A2458
	public void SetData(ulong accountId) { }

	// RVA: 0x20A2B08 Offset: 0x20A2B08 VA: 0x20A2B08
	public void SetDefaultData() { }

	// RVA: 0x20A298C Offset: 0x20A298C VA: 0x20A298C
	private void FetchAccountInfoFromServer(ulong accountId) { }

	// RVA: 0x20A28B4 Offset: 0x20A28B4 VA: 0x20A28B4
	private void ApplyAccountInfo(ulong accountId, AccountInfoBasic info) { }

	// RVA: 0x20A2698 Offset: 0x20A2698 VA: 0x20A2698
	private void ApplyHeadPic(ulong accountId, uint headPicId, string externalIcon, EAccount.ExternalIconStatus iconStatus, EAccount.ExternalIconShowType iconShowType) { }

	// RVA: 0x20A32E8 Offset: 0x20A32E8 VA: 0x20A32E8
	private void OnAvatarAsyncReady(bool success) { }

	// RVA: 0x20A2DFC Offset: 0x20A2DFC VA: 0x20A2DFC
	private void PrepareSpriteAvatarAnchor() { }

	// RVA: 0x20A3360 Offset: 0x20A3360 VA: 0x20A3360
	public void SetAlpha(float alpha) { }

	// RVA: 0x20A3474 Offset: 0x20A3474 VA: 0x20A3474
	public void ApplyDepthOffset(int offset) { }

	// RVA: 0x20A3624 Offset: 0x20A3624 VA: 0x20A3624
	private void CacheDepths() { }

	// RVA: 0x20A3024 Offset: 0x20A3024 VA: 0x20A3024
	private void MirrorAvatarToCircle() { }

	// RVA: 0x20A3954 Offset: 0x20A3954 VA: 0x20A3954
	public void .ctor() { }

	// RVA: 0x20A39DC Offset: 0x20A39DC VA: 0x20A39DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20A39E4 Offset: 0x20A39E4 VA: 0x20A39E4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 17100
{

	// Fields
	public UIGachaIchisCarouselHeadPicItemController <>4__this; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x20A32E0 Offset: 0x20A32E0 VA: 0x20A32E0
	public void .ctor() { }

	// RVA: 0x20A39EC Offset: 0x20A39EC VA: 0x20A39EC
	internal void <FetchAccountInfoFromServer>b__0(List<AccountInfoBasic> accountInfos) { }
}
