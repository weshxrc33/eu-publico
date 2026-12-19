// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIDrawShopPreviewManager // TypeDefIndex: 16540
{

	// Fields
	private const uint PREVIEW_TYPE_LIMIT = 2;
	private uint m_CurrentChestId; // 0x10
	private UIModelDrawShop m_ModelDrawShop; // 0x18
	private UIModelAvatar m_ModelAvatar; // 0x20
	private UINetworkTexture m_CDNTextureComponent; // 0x28
	private FrontEndPreviewComponent_Gacha m_FrontEndPreviewComponent; // 0x30
	private bool m_ShowingAnimationFlag; // 0x38
	private bool m_CurrentChestIsFullScreenAnim; // 0x39
	private UIDrawShopSceneShowType m_CurrentSceneShowType; // 0x3C
	private List<uint> m_ShowTypeList; // 0x40
	public bool IsCGVideoActivePlay; // 0x48

	// Methods

	// RVA: 0x1E0EC20 Offset: 0x1E0EC20 VA: 0x1E0EC20
	public void Init(UINetworkTexture texture, FrontEndPreviewComponent_Gacha frontEndPreviewComponent) { }

	// RVA: 0x1E0ED44 Offset: 0x1E0ED44 VA: 0x1E0ED44
	public void SetFrontendPreviewComponent(FrontEndPreviewComponent_Gacha frontEndPreviewComponent) { }

	// RVA: 0x1E0EDAC Offset: 0x1E0EDAC VA: 0x1E0EDAC
	public Camera GetMixCamera() { }

	// RVA: 0x1E0EE3C Offset: 0x1E0EE3C VA: 0x1E0EE3C
	public void SetPreviewSceneBorder(UIWidget uIWidget) { }

	// RVA: 0x1E0EEB4 Offset: 0x1E0EEB4 VA: 0x1E0EEB4
	public void Dispose() { }

	// RVA: 0x1E0EF7C Offset: 0x1E0EF7C VA: 0x1E0EF7C
	public void RefreshPreviewSceneCtx(uint chestId) { }

	// RVA: 0x1E0F58C Offset: 0x1E0F58C VA: 0x1E0F58C
	public void RefreshPreviewScene(bool needSkipAnimation, bool needSkipKillNotify = false) { }

	// RVA: 0x1E0F638 Offset: 0x1E0F638 VA: 0x1E0F638
	public void RefreshPreviewScenePlayAnimation(bool needSkipAnimation = false, bool needSkipKillNotify = false) { }

	// RVA: 0x1E0FFC4 Offset: 0x1E0FFC4 VA: 0x1E0FFC4
	public void SetCurrentSceneShowType(UIDrawShopSceneShowType showType) { }

	// RVA: 0x1E1005C Offset: 0x1E1005C VA: 0x1E1005C
	public UIDrawShopSceneShowType GetCurrentSceneShowType() { }

	// RVA: 0x1E100B4 Offset: 0x1E100B4 VA: 0x1E100B4
	public List<uint> GetCurrentOtherShowType() { }

	// RVA: 0x1E10334 Offset: 0x1E10334 VA: 0x1E10334
	public void SetAnimationOver() { }

	// RVA: 0x1E1038C Offset: 0x1E1038C VA: 0x1E1038C
	public bool IsPlayingFullScreenAnim() { }

	// RVA: 0x1E0F834 Offset: 0x1E0F834 VA: 0x1E0F834
	public void SkipAllAnim(bool needSkipKillNotify = false) { }

	// RVA: 0x1E103E4 Offset: 0x1E103E4 VA: 0x1E103E4
	public void SkipPreviewFullScreenAnim() { }

	// RVA: 0x1E105A8 Offset: 0x1E105A8 VA: 0x1E105A8
	public bool HasPreviewAnimation() { }

	// RVA: 0x1E10600 Offset: 0x1E10600 VA: 0x1E10600
	public void PlayPreviewAnimation() { }

	// RVA: 0x1E0F798 Offset: 0x1E0F798 VA: 0x1E0F798
	private void SkipModelAnim(bool needSkipKillNotify = false) { }

	// RVA: 0x1E0F8E0 Offset: 0x1E0F8E0 VA: 0x1E0F8E0
	public void ClosePreviewScene() { }

	// RVA: 0x1E10898 Offset: 0x1E10898 VA: 0x1E10898
	public void RecoverPreviewScene() { }

	// RVA: 0x1E10910 Offset: 0x1E10910 VA: 0x1E10910
	public void ClearRecoverPreviewContent() { }

	// RVA: 0x1E1097C Offset: 0x1E1097C VA: 0x1E1097C
	public void ClearAvatarOnly() { }

	[IDTag(1)]
	// RVA: 0x1E109EC Offset: 0x1E109EC VA: 0x1E109EC
	public void ShowPreviewRewardPoolItem(BaseItemInfo itemInfo, bool needSkipAnim = false, bool needSkipKillNotify = false, bool notShowAvatar = false) { }

	[IDTag(0)]
	// RVA: 0x1E10B78 Offset: 0x1E10B78 VA: 0x1E10B78
	public void ShowPreviewRewardPoolItem(uint itemId, bool needSkipAnim = false) { }

	// RVA: 0x1E10C7C Offset: 0x1E10C7C VA: 0x1E10C7C
	public void ShowPreviewRewardPoolItemList(List<uint> itemIds, bool special = true, bool playAnimation = false) { }

	// RVA: 0x1E10D70 Offset: 0x1E10D70 VA: 0x1E10D70
	public uint GetPreviewAvatarId(uint clothesId, bool forceShowLobbyAvatar = false) { }

	// RVA: 0x1E10E04 Offset: 0x1E10E04 VA: 0x1E10E04
	public bool CheckAbReadyWhenClick() { }

	// RVA: 0x1E10E70 Offset: 0x1E10E70 VA: 0x1E10E70
	public void CloseAllCamera() { }

	// RVA: 0x1E10EDC Offset: 0x1E10EDC VA: 0x1E10EDC
	public bool UpdateAvatarTransformLevel(uint transformDataId, int index, bool needShowAnimAvatar = true, bool isAutoPlayAfterSingleAnim = false) { }

	// RVA: 0x1E10F98 Offset: 0x1E10F98 VA: 0x1E10F98
	public void HidePreviewUI() { }

	// RVA: 0x1E11004 Offset: 0x1E11004 VA: 0x1E11004
	public void ShowPreviewUI() { }

	// RVA: 0x1E11070 Offset: 0x1E11070 VA: 0x1E11070
	public void ShowPreview(uint itemID, bool skipAnim = false) { }

	// RVA: 0x1E1117C Offset: 0x1E1117C VA: 0x1E1117C
	public void ShowPreviewAvatarOnly(uint itemID) { }

	// RVA: 0x1E11288 Offset: 0x1E11288 VA: 0x1E11288
	public void TryHidePreviewPanelOnShowAnimation() { }

	// RVA: 0x1E1140C Offset: 0x1E1140C VA: 0x1E1140C
	public void TryShowPreviewOnAnimationOver(bool needSkip = false, bool skipAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x1E10468 Offset: 0x1E10468 VA: 0x1E10468
	public void NotifyContentUIShow() { }

	// RVA: 0x1E10758 Offset: 0x1E10758 VA: 0x1E10758
	public void NotifyContentUIHide() { }

	// RVA: 0x1E0FA10 Offset: 0x1E0FA10 VA: 0x1E0FA10
	private void ShowCDNSceneBg() { }

	// RVA: 0x1E0FB80 Offset: 0x1E0FB80 VA: 0x1E0FB80
	private void ShowAnimationScene(bool needSkipAnimation = false, bool needSkipKillNotify = false) { }

	// RVA: 0x1E11584 Offset: 0x1E11584 VA: 0x1E11584
	private void RefreshPreviewAvatar(bool needSkipAnimation = false, bool needSkipKillNotify = false) { }

	// RVA: 0x1E119C0 Offset: 0x1E119C0 VA: 0x1E119C0
	private void ShowSimplePreviewModel(UIModelDrawShop.DrawShopUniversalData universalData, bool needSkipAnimation = false, bool needSkipKillNotify = false) { }

	// RVA: 0x1E1164C Offset: 0x1E1164C VA: 0x1E1164C
	private void TryPlayFullScreenAnim(FullscreenCgDesc animData) { }

	// RVA: 0x1E11794 Offset: 0x1E11794 VA: 0x1E11794
	private FullScreenAnimParams CreateFullScreenAnimParams() { }

	// RVA: 0x1E11BE8 Offset: 0x1E11BE8 VA: 0x1E11BE8
	private void SetAvatarTransformInfo(AvatarTransformInfo avatarInfoA, AvatarTransformInfo avatarInfoB) { }

	// RVA: 0x1E0F538 Offset: 0x1E0F538 VA: 0x1E0F538
	private void SetPreviewShowAvatar() { }

	// RVA: 0x1E118FC Offset: 0x1E118FC VA: 0x1E118FC
	private void PreviewManagerReset() { }

	// RVA: 0x1E0F32C Offset: 0x1E0F32C VA: 0x1E0F32C
	public FullscreenCgDesc GetCurrentAnimData() { }

	// RVA: 0x1E11D48 Offset: 0x1E11D48 VA: 0x1E11D48
	public void ClearKillNotify() { }

	// RVA: 0x1E11E28 Offset: 0x1E11E28 VA: 0x1E11E28
	public uint GetCurrentChestId() { }

	// RVA: 0x1E11E80 Offset: 0x1E11E80 VA: 0x1E11E80
	public void .ctor() { }
}
