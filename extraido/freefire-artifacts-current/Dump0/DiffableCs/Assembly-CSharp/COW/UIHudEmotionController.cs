// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudEmotionController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21340
{

	// Fields
	protected UIHudEmotionView m_View; // 0xB0
	private List<Transform> m_NormalEmoteItemTransform; // 0xB8
	private List<Transform> m_BPEmoteItemTransform; // 0xC0
	protected readonly List<UIHudEmotionBaseItemController> m_ListBaseItemController; // 0xC8
	private UIHudAvatarTransformerEntryController m_TransformerEntryCtrl; // 0xD0
	private VisualInstanceHolder m_FollowMoveBtnEffectHolder; // 0xD8
	private uint m_FollowMoveBtnEffectDelayCall; // 0xE0
	private UGCInGameEmoteSlots m_UGCEmoteSlots; // 0xE8
	private UGCInGameTransformer m_UGCTransformer; // 0xF0
	private uint m_TransformerEntryID; // 0xF8
	public const uint VISIBILITY_STATE_LOBBY_SOCIAL_HUD = 67108864;
	private static readonly ResourceID FOLLOW_MOVE_BTN_EFFECT_RES_ID; // 0x0
	private bool m_ShowBpItem; // 0xFC
	private const string FOLLOW_MOVE_BECOME_LEADER_FAIL_STATE_TIPS = "T_54_R_TRAIN_BECOME_LEADER_FAIL_STATE";

	// Methods

	// RVA: 0x34E4C5C Offset: 0x34E4C5C VA: 0x34E4C5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x34E4D08 Offset: 0x34E4D08 VA: 0x34E4D08 Slot: 39
	public override void Show() { }

	// RVA: 0x34E4FC8 Offset: 0x34E4FC8 VA: 0x34E4FC8 Slot: 40
	public override void Hide() { }

	// RVA: 0x34E556C Offset: 0x34E556C VA: 0x34E556C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x34E55F0 Offset: 0x34E55F0 VA: 0x34E55F0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x34E4D74 Offset: 0x34E4D74 VA: 0x34E4D74
	private void OnEmotionPanelShown() { }

	// RVA: 0x34E51E0 Offset: 0x34E51E0 VA: 0x34E51E0
	private void BindUGCEmoteSlots(UGCInGameEmoteSlots slots) { }

	// RVA: 0x34E5334 Offset: 0x34E5334 VA: 0x34E5334
	private void BindUGCTransformer(UGCInGameTransformer transformer) { }

	// RVA: 0x34E565C Offset: 0x34E565C VA: 0x34E565C
	private void RefreshUGCTransformer() { }

	// RVA: 0x34E659C Offset: 0x34E659C VA: 0x34E659C
	private void OnUGCEmoteSlotsChanged() { }

	// RVA: 0x34E58E4 Offset: 0x34E58E4 VA: 0x34E58E4
	private void RefreshUGCEmoteSlots() { }

	// RVA: 0x34E6B7C Offset: 0x34E6B7C VA: 0x34E6B7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34E7420 Offset: 0x34E7420 VA: 0x34E7420
	private void InitEmoteTransForm() { }

	// RVA: 0x34E8014 Offset: 0x34E8014 VA: 0x34E8014
	private void RefreshBpInfoForSocialLobby() { }

	// RVA: 0x34E664C Offset: 0x34E664C VA: 0x34E664C
	private void InitCtrl() { }

	// RVA: 0x34E85B0 Offset: 0x34E85B0 VA: 0x34E85B0 Slot: 58
	protected virtual void InitItemInfo() { }

	// RVA: 0x34E8818 Offset: 0x34E8818 VA: 0x34E8818
	public void RefreshItemInfoForSocialLobby() { }

	// RVA: 0x34E892C Offset: 0x34E892C VA: 0x34E892C
	private void RefreshTransformerForSocialLobby() { }

	// RVA: 0x34E8D9C Offset: 0x34E8D9C VA: 0x34E8D9C
	private void OnUIChangeFromWaitingToBattle() { }

	// RVA: 0x34E619C Offset: 0x34E619C VA: 0x34E619C
	protected void InitTransformer() { }

	// RVA: 0x34E69BC Offset: 0x34E69BC VA: 0x34E69BC
	private void InitDownloadInfo() { }

	// RVA: 0x34E8DFC Offset: 0x34E8DFC VA: 0x34E8DFC
	private bool OnEscapeClick() { }

	// RVA: 0x34E8E98 Offset: 0x34E8E98 VA: 0x34E8E98
	private void OnLobbySocialHudStateChanged(bool visible) { }

	// RVA: 0x34E8F0C Offset: 0x34E8F0C VA: 0x34E8F0C
	private void OnBtnPaintSprayerClick() { }

	// RVA: 0x34E90FC Offset: 0x34E90FC VA: 0x34E90FC
	private void OnBtnCameraModeClick() { }

	// RVA: 0x34E7DA8 Offset: 0x34E7DA8 VA: 0x34E7DA8
	private void RefreshTitleBtn() { }

	// RVA: 0x34E92CC Offset: 0x34E92CC VA: 0x34E92CC
	private void OnBtnShowTitleClick() { }

	// RVA: 0x34E5CF4 Offset: 0x34E5CF4 VA: 0x34E5CF4
	private void RefreshFollowMoveBtnVisibility() { }

	// RVA: 0x34E97E0 Offset: 0x34E97E0 VA: 0x34E97E0
	private void OnFollowMoveBtnClick() { }

	// RVA: 0x34E5E80 Offset: 0x34E5E80 VA: 0x34E5E80
	private void RefreshFollowMoveBtnEffect() { }

	// RVA: 0x34E9C4C Offset: 0x34E9C4C VA: 0x34E9C4C
	private void OnFollowMoveBtnEffectTimeout() { }

	// RVA: 0x34E5488 Offset: 0x34E5488 VA: 0x34E5488
	private void ReleaseFollowMoveBtnEffect() { }

	// RVA: 0x34E9A5C Offset: 0x34E9A5C VA: 0x34E9A5C
	private bool ShouldShowFollowMoveBtnEffect() { }

	// RVA: 0x34E94D4 Offset: 0x34E94D4 VA: 0x34E94D4
	private bool TryShowLobbySocialAreaCommonTitle() { }

	[IDTag(1)]
	// RVA: 0x34E9CB0 Offset: 0x34E9CB0 VA: 0x34E9CB0
	protected void InitPaintSprayer(UiInvItemCountChangeContext ctx) { }

	[IDTag(0)]
	// RVA: 0x34E5968 Offset: 0x34E5968 VA: 0x34E5968
	private void InitPaintSprayer() { }

	// RVA: 0x34E5B68 Offset: 0x34E5B68 VA: 0x34E5B68
	private void RefreshBtnCustomoAnimVisibility() { }

	// RVA: 0x34E9D18 Offset: 0x34E9D18 VA: 0x34E9D18
	protected void OnBtnCustomAnimClick() { }

	// RVA: 0x34E9FD4 Offset: 0x34E9FD4 VA: 0x34E9FD4
	protected void OnBtnMaskClick() { }

	// RVA: 0x34EA094 Offset: 0x34EA094 VA: 0x34EA094
	private void RefreshSocialLobbyDownloadState() { }

	// RVA: 0x34EA22C Offset: 0x34EA22C VA: 0x34EA22C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x34EA318 Offset: 0x34EA318 VA: 0x34EA318 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x34EA3A4 Offset: 0x34EA3A4 VA: 0x34EA3A4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x34EA400 Offset: 0x34EA400 VA: 0x34EA400 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34EA570 Offset: 0x34EA570 VA: 0x34EA570
	public void .ctor() { }

	// RVA: 0x34EA6A8 Offset: 0x34EA6A8 VA: 0x34EA6A8
	private static void .cctor() { }

	// RVA: 0x34EA728 Offset: 0x34EA728 VA: 0x34EA728
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34EA730 Offset: 0x34EA730 VA: 0x34EA730
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x34EA738 Offset: 0x34EA738 VA: 0x34EA738
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x34EA740 Offset: 0x34EA740 VA: 0x34EA740
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x34EA748 Offset: 0x34EA748 VA: 0x34EA748
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x34EA750 Offset: 0x34EA750 VA: 0x34EA750
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x34EA758 Offset: 0x34EA758 VA: 0x34EA758
	public void <>iFixBaseProxy_OnUIDestory() { }
}
