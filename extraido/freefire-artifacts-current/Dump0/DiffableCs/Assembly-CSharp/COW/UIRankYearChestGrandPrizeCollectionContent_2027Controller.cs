// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRankYearChestGrandPrizeCollectionContent_2027Controller : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17352
{

	// Fields
	private const string DefaultDate = "01/01/2027-31/12/2027";
	public const int GrandRewardDisplayCount = 12;
	private const string RevealIntroClip = "UIFX_UIRankYearChestGrandPrizeCollection_2027_01";
	private readonly List<Transform> m_ItemSlots; // 0xB0
	private readonly List<Transform> m_ItemParents; // 0xB8
	private readonly List<UIRankYearChestGrandPrizeItem_2027Controller> m_ItemCtrls; // 0xC0
	private readonly List<uint> m_RevealQueue; // 0xC8
	private readonly HashSet<uint> m_PendingRevealIDs; // 0xD0
	private readonly HashSet<uint> m_RevealedIDs; // 0xD8
	private readonly List<int> m_RevealFlashCandidates; // 0xE0
	private readonly Dictionary<uint, int> m_RevealFlashCounts; // 0xE8
	private readonly GameObject[] m_RevealVFXs; // 0xF0
	private readonly GameObject[] m_RevealTargetVFXs; // 0xF8
	private UIRankYearChestGrandPrizeCollectionContent_2027View m_View; // 0x100
	private UIModelRankYearReward m_ModelRankYearReward; // 0x108
	private List<BaseItemInfo> m_GrandRewards; // 0x110
	private UIRankYearChestGrandPrizeCollectionContent_2027Controller.EDisplayStyle m_DisplayStyle; // 0x118
	private readonly List<uint> m_AppliedRewardIDs; // 0x120
	private UIRankYearChestGrandPrizeCollectionContent_2027Controller.EDisplayStyle m_AppliedDisplayStyle; // 0x128
	private int m_RevealRoundIndex; // 0x12C
	private int m_RevealFlashCounter; // 0x130
	private int m_RevealFlashSlot; // 0x134
	private bool m_IsCurrentTargetEffectPlayed; // 0x138
	private bool m_IsCurrentTargetRevealed; // 0x139
	private uint m_RevealDelayCall; // 0x13C
	private Action m_RevealFinishAction; // 0x140

	// Methods

	// RVA: 0x2212738 Offset: 0x2212738 VA: 0x2212738 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2212B38 Offset: 0x2212B38 VA: 0x2212B38 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2212BC4 Offset: 0x2212BC4 VA: 0x2212BC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2212C78 Offset: 0x2212C78 VA: 0x2212C78
	public void SetDisplayStyle(UIRankYearChestGrandPrizeCollectionContent_2027Controller.EDisplayStyle displayStyle) { }

	// RVA: 0x2212DC0 Offset: 0x2212DC0 VA: 0x2212DC0
	public void InitializeGrandRewardReveal(List<uint> rewardIDs) { }

	// RVA: 0x2212F08 Offset: 0x2212F08 VA: 0x2212F08
	public void ResetRevealPlayback() { }

	// RVA: 0x22133F4 Offset: 0x22133F4 VA: 0x22133F4
	public void PlayGrandRewardReveal(List<uint> rewardIDs, Action onFinished, Action onIntroFinished) { }

	// RVA: 0x221413C Offset: 0x221413C VA: 0x221413C
	public void SkipCurrentGrandRewardReveal() { }

	// RVA: 0x2214B0C Offset: 0x2214B0C VA: 0x2214B0C
	public void ShowHelpTips() { }

	// RVA: 0x2214E88 Offset: 0x2214E88 VA: 0x2214E88 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x2214EE4 Offset: 0x2214EE4 VA: 0x2214EE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2216038 Offset: 0x2216038 VA: 0x2216038 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x22151B4 Offset: 0x22151B4 VA: 0x22151B4
	private void InitItemSlots() { }

	// RVA: 0x2215E6C Offset: 0x2215E6C VA: 0x2215E6C
	private void RefreshSeasonYearCdn() { }

	// RVA: 0x22128D0 Offset: 0x22128D0 VA: 0x22128D0
	private void RefreshView() { }

	// RVA: 0x221630C Offset: 0x221630C VA: 0x221630C
	private int GetDisplayGrandRewardCount() { }

	// RVA: 0x22161A4 Offset: 0x22161A4 VA: 0x22161A4
	private int GetObtainedGrandRewardCount() { }

	// RVA: 0x22139F0 Offset: 0x22139F0 VA: 0x22139F0
	private void RebuildRewardItems() { }

	// RVA: 0x2216490 Offset: 0x2216490 VA: 0x2216490
	private bool IsRewardItemRebuildNeeded(int displayCount) { }

	// RVA: 0x221307C Offset: 0x221307C VA: 0x221307C
	private void RefreshObtainedMarks() { }

	// RVA: 0x2216874 Offset: 0x2216874 VA: 0x2216874
	private void RefreshObtainedMark(int index, bool obtained) { }

	// RVA: 0x2216670 Offset: 0x2216670 VA: 0x2216670
	private void RefreshRewardItem(UIRankYearChestGrandPrizeItem_2027Controller itemCtrl, BaseItemInfo itemInfo) { }

	// RVA: 0x2214480 Offset: 0x2214480 VA: 0x2214480
	private void StartRevealRound(int roundIndex) { }

	// RVA: 0x2216B84 Offset: 0x2216B84 VA: 0x2216B84
	private void PlayRevealStep() { }

	// RVA: 0x221734C Offset: 0x221734C VA: 0x221734C
	private void PlayRevealTargetEffect() { }

	// RVA: 0x221473C Offset: 0x221473C VA: 0x221473C
	private void PlayCurrentTargetEffect() { }

	// RVA: 0x22148E8 Offset: 0x22148E8 VA: 0x22148E8
	private void RevealCurrentTarget() { }

	// RVA: 0x2216A90 Offset: 0x2216A90 VA: 0x2216A90
	private void FinishReveal() { }

	// RVA: 0x2213248 Offset: 0x2213248 VA: 0x2213248
	private void StopGrandRewardReveal() { }

	// RVA: 0x22143CC Offset: 0x22143CC VA: 0x22143CC
	private void CancelRevealDelayCall() { }

	// RVA: 0x2216D44 Offset: 0x2216D44 VA: 0x2216D44
	private int PickRevealFlashSlot() { }

	// RVA: 0x2217080 Offset: 0x2217080 VA: 0x2217080
	private void PlayRevealEffect(int slotIndex, UIRankYearChestGrandPrizeCollectionContent_2027Controller.ERevealEffect effect) { }

	// RVA: 0x22175D8 Offset: 0x22175D8 VA: 0x22175D8
	private void PlayRevealItemTween(int slotIndex, UIRankYearChestGrandPrizeCollectionContent_2027Controller.ERevealEffect effect) { }

	// RVA: 0x2213F5C Offset: 0x2213F5C VA: 0x2213F5C
	private void PlayRevealIntroAnim() { }

	// RVA: 0x221333C Offset: 0x221333C VA: 0x221333C
	private void HideRevealVFXs() { }

	// RVA: 0x2217CC4 Offset: 0x2217CC4 VA: 0x2217CC4
	private void HideRevealVFX(GameObject vfxObj) { }

	// RVA: 0x2217848 Offset: 0x2217848 VA: 0x2217848
	private GameObject GetOrCreateRevealVFX(int slotIndex, UIRankYearChestGrandPrizeCollectionContent_2027Controller.ERevealEffect effect) { }

	// RVA: 0x2217DAC Offset: 0x2217DAC VA: 0x2217DAC
	private static ResourceID GetRevealVFXResID(int slotIndex) { }

	// RVA: 0x2218208 Offset: 0x2218208 VA: 0x2218208
	private static ResourceID GetRevealTargetVFXResID(int slotIndex) { }

	// RVA: 0x2217484 Offset: 0x2217484 VA: 0x2217484
	private int FindRewardSlotIndex(uint rewardID) { }

	// RVA: 0x2216398 Offset: 0x2216398 VA: 0x2216398
	private bool IsRewardObtained(uint rewardID) { }

	// RVA: 0x2218664 Offset: 0x2218664 VA: 0x2218664
	private void OnOtherPrizeEntryClick() { }

	// RVA: 0x22187C8 Offset: 0x22187C8 VA: 0x22187C8
	private void PreviewRewardItem(BaseItemInfo itemInfo, Vector3 worldPosition) { }

	// RVA: 0x22189D8 Offset: 0x22189D8 VA: 0x22189D8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2218D30 Offset: 0x2218D30 VA: 0x2218D30
	private void <RevealCurrentTarget>b__54_0() { }

	// RVA: 0x2218D3C Offset: 0x2218D3C VA: 0x2218D3C
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x2218DB8 Offset: 0x2218DB8 VA: 0x2218DB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2218DC0 Offset: 0x2218DC0 VA: 0x2218DC0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDisplayStyle // TypeDefIndex: 17348
{

	// Fields
	public int value__; // 0x0
	public const UIRankYearChestGrandPrizeCollectionContent_2027Controller.EDisplayStyle Full = 0;
	public const UIRankYearChestGrandPrizeCollectionContent_2027Controller.EDisplayStyle RewardGridOnly = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ERevealEffect // TypeDefIndex: 17349
{

	// Fields
	public int value__; // 0x0
	public const UIRankYearChestGrandPrizeCollectionContent_2027Controller.ERevealEffect Flash = 0;
	public const UIRankYearChestGrandPrizeCollectionContent_2027Controller.ERevealEffect Target = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 17350
{

	// Fields
	public Action onIntroFinished; // 0x10
	public UIRankYearChestGrandPrizeCollectionContent_2027Controller <>4__this; // 0x18

	// Methods

	// RVA: 0x22139E8 Offset: 0x22139E8 VA: 0x22139E8
	public void .ctor() { }

	// RVA: 0x2218DC8 Offset: 0x2218DC8 VA: 0x2218DC8
	internal void <PlayGrandRewardReveal>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 17351
{

	// Fields
	public UIRankYearChestGrandPrizeCollectionContent_2027Controller <>4__this; // 0x10
	public BaseItemInfo itemInfo; // 0x18
	public UIRankYearChestGrandPrizeItem_2027Controller itemCtrl; // 0x20

	// Methods

	// RVA: 0x2216A88 Offset: 0x2216A88 VA: 0x2216A88
	public void .ctor() { }

	// RVA: 0x2218E0C Offset: 0x2218E0C VA: 0x2218E0C
	internal void <RefreshRewardItem>b__0() { }
}
