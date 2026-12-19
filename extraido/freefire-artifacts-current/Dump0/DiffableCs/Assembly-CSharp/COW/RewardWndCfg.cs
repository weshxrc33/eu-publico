// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RewardWndCfg : IEventContext // TypeDefIndex: 18451
{

	// Fields
	public ERewardFeatureType RewardFeatureType; // 0x10
	private bool m_ForceShowRewardFeaure; // 0x14
	private bool m_IsShowAll; // 0x15
	private bool m_IsBigPrice; // 0x16
	private bool m_EnableShowFeature; // 0x17
	public Action m_CloseAction; // 0x18
	public Action m_OpenAction; // 0x20
	public bool m_UseSkipReward; // 0x28
	public bool m_EnableMerge; // 0x29
	public bool m_KeepRewardListOrder; // 0x2A
	public bool m_BlockAllBtnExceptOKBtn; // 0x2B
	public bool m_EnableFastEquip; // 0x2C
	public bool m_EnableSparkPetRewardEquip; // 0x2D
	public bool m_UseOKBtnFastEquip; // 0x2E
	public bool m_EnableShowAnim; // 0x2F
	public string m_Title; // 0x30
	public string m_OptionalTextKey; // 0x38
	public string m_TransferHint; // 0x40
	public bool m_EnableOptionalSelect; // 0x48
	public bool m_IsHyperBookUnLockHiddenPageFail; // 0x49
	public bool m_EnableOptionalKeyShow; // 0x4A
	public bool m_EnablOkBtn; // 0x4B
	public UICommonRewardWndController.WndStyleEnum m_Style; // 0x4C
	public bool m_ChildWndKeepStyle; // 0x50
	public bool DoLastWndAction; // 0x51
	public List<CommonRewardItemInfo> m_RewardInfoList; // 0x58
	public int m_RewardInfoIndex; // 0x60
	public bool HasMergedOptionalBundle; // 0x64
	public bool m_HasVoucherGroup; // 0x65
	public uint m_DrawShopId; // 0x68
	public int targetPlanIndex; // 0x6C
	public uint targetSlot; // 0x70
	public bool m_ReplaceEquippedActiveSkill; // 0x74
	public AutoOpenBoxBundleData m_AutoOpenBoxBundleData; // 0x78
	public List<uint> OpenOptionalBundleRequestList; // 0x80
	public uint OpenOptionalBundleCount; // 0x88
	public bool invokeCloseActionAfterAllWndClose; // 0x8C
	public bool m_ShowPermanent; // 0x8D
	public List<CommonRewardItemInfo> m_BeforeOpenBundleList; // 0x90
	public bool m_NeedCreateBeforeOpenBundleList; // 0x98
	public Dictionary<uint, ItemTagInfo> m_BeforeOpenSourceTags; // 0xA0
	public HashSet<uint> m_UnrestoredBundleSourceIds; // 0xA8
	public int m_BundleOpenedNum; // 0xB0
	public int m_BoxOpenedNum; // 0xB4
	public bool m_SkipBundleOpenAnim; // 0xB8
	public List<string> m_CustomTipTexts; // 0xC0
	public bool m_AutoOpenWhenReady; // 0xC8
	public float m_AutoOpenDelay; // 0xCC
	public bool m_UseGachaStyleAutoOpen; // 0xD0

	// Methods

	// RVA: 0x278C578 Offset: 0x278C578 VA: 0x278C578
	public void SetRewardFeatureParam(bool forceShowRewardFeaure = false, bool isShowAll = false, bool isBigPrice = false, bool isEnableShowFeature = false) { }

	[IDTag(1)]
	// RVA: 0x278C614 Offset: 0x278C614 VA: 0x278C614
	public void SetAutoOpenData(List<CommonRewardItemInfo> rewardInfoList, AutoOpenBoxBundleData autoOpenBoxBundleData, string transferHint) { }

	[IDTag(0)]
	// RVA: 0x278C71C Offset: 0x278C71C VA: 0x278C71C
	public void SetAutoOpenData(AutoOpenIntegrationData autoOpenIntegrationData) { }

	// RVA: 0x278C820 Offset: 0x278C820 VA: 0x278C820
	public bool GetForceShowRewardFeaure() { }

	// RVA: 0x278C878 Offset: 0x278C878 VA: 0x278C878
	public bool GetIsShowAll() { }

	// RVA: 0x278C8D0 Offset: 0x278C8D0 VA: 0x278C8D0
	public bool GetIsBigPrice() { }

	// RVA: 0x278C928 Offset: 0x278C928 VA: 0x278C928
	public bool GetEnableShowFeature() { }

	// RVA: 0x278C980 Offset: 0x278C980 VA: 0x278C980
	public void .ctor() { }
}
