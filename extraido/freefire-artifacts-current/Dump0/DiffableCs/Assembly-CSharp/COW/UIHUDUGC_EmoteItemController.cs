// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_EmoteItemController : UIEasyListItemController, IUIHUDUGC_AvatarVaultDownloadItem // TypeDefIndex: 19391
{

	// Fields
	private UINewVaultEmoteItemView m_View; // 0xC8
	private UINewVaultItemViewData m_Data; // 0xD0
	private UINewDownloadInfoController m_Download; // 0xD8
	private readonly List<ResourceID> m_Resources; // 0xE0
	private UIHUDUGC_EmoteDragDropItem m_Drag; // 0xE8
	public UIHUDUGC_AvatarVaultController Vault; // 0xF0

	// Methods

	// RVA: 0x2B953B0 Offset: 0x2B953B0 VA: 0x2B953B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B9545C Offset: 0x2B9545C VA: 0x2B9545C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B95810 Offset: 0x2B95810 VA: 0x2B95810 Slot: 56
	public override void SetViewData(object data, int index) { }

	// RVA: 0x2B95E0C Offset: 0x2B95E0C VA: 0x2B95E0C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2B95E8C Offset: 0x2B95E8C VA: 0x2B95E8C
	private void OnItemClick() { }

	// RVA: 0x2B95F20 Offset: 0x2B95F20 VA: 0x2B95F20 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2B95C6C Offset: 0x2B95C6C VA: 0x2B95C6C Slot: 64
	public void RefreshItemDownloadCtrl() { }

	// RVA: 0x2B95FA0 Offset: 0x2B95FA0 VA: 0x2B95FA0
	private void Download() { }

	// RVA: 0x2B96024 Offset: 0x2B96024 VA: 0x2B96024
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2B960B0 Offset: 0x2B960B0 VA: 0x2B960B0
	private UINewDownloadInfoController <RefreshItemDownloadCtrl>b__12_0() { }

	// RVA: 0x2B96154 Offset: 0x2B96154 VA: 0x2B96154
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B9615C Offset: 0x2B9615C VA: 0x2B9615C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2B96164 Offset: 0x2B96164 VA: 0x2B96164
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
