// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEmoteShowPanelController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20434
{

	// Fields
	private UIEmoteShowPanelView m_View; // 0xB0
	private UILobbyAvatarTransformerEntryController m_TransformerEntryCtrl; // 0xB8
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0xC0
	private UIModelEvoPass m_ModelEvoPass; // 0xC8
	private UIModelProfile m_ModelProfile; // 0xD0
	private List<UILobbyEmoteSlotItemController> m_EmoteSlotItemCtrl; // 0xD8
	private List<Transform> m_NormalEmoteSlotTransform; // 0xE0
	private List<Transform> m_BPEmoteSlotTransform; // 0xE8
	private int m_ClickSlotId; // 0xF0
	private bool m_IsBpEmoteCreatNew; // 0xF4
	private uint m_DelayCallIdLockAnim; // 0xF8
	private UILaunchTagFrameController m_LaunchTagCtrl; // 0x100
	private ItemTagInfo m_LaunchTagInfo; // 0x108
	private UIEmoteShowPanelTeamListController m_DuetTeamListCtrl; // 0x110
	private int m_SelectedDuetSlotId; // 0x118

	// Methods

	// RVA: 0x30900B0 Offset: 0x30900B0 VA: 0x30900B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x309015C Offset: 0x309015C VA: 0x309015C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30928DC Offset: 0x30928DC VA: 0x30928DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x30929A4 Offset: 0x30929A4 VA: 0x30929A4
	public void SetCurAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x30921D0 Offset: 0x30921D0 VA: 0x30921D0
	public void RefreshPhotoBtn() { }

	// RVA: 0x3092398 Offset: 0x3092398 VA: 0x3092398
	private void RefreshPrimeSetShareTakeOffButtom() { }

	// RVA: 0x3092C0C Offset: 0x3092C0C VA: 0x3092C0C
	private void PrimeSetShareTakeOffOnClick() { }

	// RVA: 0x30907DC Offset: 0x30907DC VA: 0x30907DC
	private void SetTransformList() { }

	// RVA: 0x3090F50 Offset: 0x3090F50 VA: 0x3090F50
	private void ProcessNormalEmoteSlotCtrl() { }

	// RVA: 0x3092CD0 Offset: 0x3092CD0 VA: 0x3092CD0
	private void ProcessBPEmoteSlotCtrl() { }

	// RVA: 0x3093128 Offset: 0x3093128 VA: 0x3093128
	public void SetPanelDepth(int depth) { }

	// RVA: 0x3093248 Offset: 0x3093248 VA: 0x3093248
	private void UpdateEmoteItemDownloadStatus(uint eID, UILobbyEmoteSlotItemController item) { }

	// RVA: 0x30912A4 Offset: 0x30912A4 VA: 0x30912A4
	private void UpdateEmotions() { }

	// RVA: 0x309251C Offset: 0x309251C VA: 0x309251C
	private void RefreshAvatarTransformer() { }

	// RVA: 0x3093618 Offset: 0x3093618 VA: 0x3093618
	private void OnBpLockBtnClick() { }

	// RVA: 0x30937D0 Offset: 0x30937D0 VA: 0x30937D0
	private void SetDuetSlotSelected(int slotId) { }

	// RVA: 0x30938B4 Offset: 0x30938B4 VA: 0x30938B4
	private void ClearDuetSlotSelected() { }

	// RVA: 0x3093980 Offset: 0x3093980 VA: 0x3093980
	private void OnClickMask() { }

	// RVA: 0x3093AD4 Offset: 0x3093AD4 VA: 0x3093AD4
	private void OnPhotoBtnCick() { }

	// RVA: 0x3093C8C Offset: 0x3093C8C VA: 0x3093C8C
	protected void OnBtnGroupShowTitleShow() { }

	// RVA: 0x3094040 Offset: 0x3094040 VA: 0x3094040
	private void OnBtnGroupShowLaunchTag() { }

	// RVA: 0x3091ABC Offset: 0x3091ABC VA: 0x3091ABC
	private void RefreshTitleBtnShow() { }

	// RVA: 0x3091E9C Offset: 0x3091E9C VA: 0x3091E9C
	private void RefreshLaunchTagBtnShow() { }

	// RVA: 0x309426C Offset: 0x309426C VA: 0x309426C
	private void OnEmoteItemClick(uint emoteId, int slotId) { }

	// RVA: 0x3094D88 Offset: 0x3094D88 VA: 0x3094D88 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3094EB8 Offset: 0x3094EB8 VA: 0x3094EB8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3092A98 Offset: 0x3092A98 VA: 0x3092A98
	private void ShowGuide() { }

	// RVA: 0x3094F5C Offset: 0x3094F5C VA: 0x3094F5C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3095020 Offset: 0x3095020 VA: 0x3095020
	private void <UpdateEmotions>b__27_0() { }

	// RVA: 0x30950C0 Offset: 0x30950C0 VA: 0x30950C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30950C8 Offset: 0x30950C8 VA: 0x30950C8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
