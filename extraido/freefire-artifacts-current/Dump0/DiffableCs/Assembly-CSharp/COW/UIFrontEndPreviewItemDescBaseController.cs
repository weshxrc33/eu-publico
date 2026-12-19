// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIFrontEndPreviewItemDescBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewItemDescBaseView> // TypeDefIndex: 24255
{

	// Fields
	private AvatarSkillData m_AvatarSkillData; // 0xD8
	protected UIVirtualBrandTipsController m_UIVirtualBrandTipsController; // 0xE0
	protected UIFrontEndPreviewPrivilegeContainerController m_PrivilegeController; // 0xE8
	protected UIFrontEndPreviewPrivilegeShowContainerController m_PrivilegeShowContainerController; // 0xF0
	private Vector3 m_OriginalDescWidgetPosition; // 0xF8
	private Vector3 m_OriginalDescScrollviewPosition; // 0x104
	private static Dictionary<int, string> m_GenderSpr; // 0x0
	protected UIModelBigEvent.TokenTipsData m_TokenTipsData; // 0x110
	private Vector3 m_NoBackPackHyperBookPosition; // 0x118
	private Vector3 m_WithBackPackHyperBookPosition; // 0x124
	private Vector3 m_NoWeaponChangeIPCollabPosition; // 0x130
	private Vector3 m_WithWeaponChangeIPCollabPosition; // 0x13C
	private string m_LabelText; // 0x148
	private UIPanel m_FinishMovePanel; // 0x150
	private const int m_FinishMovePanelDepth = 100;
	private const string RankCallsignDescNumColor = "FFBA00";
	private const string RankCallsignDefaultMedalSprite = "Icon_Rank_Medal_6";
	private bool m_ShouldAddTreasureBoxProbabilityPrefix; // 0x158

	// Properties
	public virtual string LabelText { get; set; }

	// Methods

	// RVA: 0x432554C Offset: 0x432554C VA: 0x432554C Slot: 62
	public virtual string get_LabelText() { }

	// RVA: 0x43255A4 Offset: 0x43255A4 VA: 0x43255A4 Slot: 63
	public virtual void set_LabelText(string value) { }

	// RVA: 0x432574C Offset: 0x432574C VA: 0x432574C Slot: 57
	protected override void InitView() { }

	// RVA: 0x4325FCC Offset: 0x4325FCC VA: 0x4325FCC
	private void DescLabelCallBack(int lines) { }

	// RVA: 0x432604C Offset: 0x432604C VA: 0x432604C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x43260C8 Offset: 0x43260C8 VA: 0x43260C8 Slot: 64
	public virtual void SetItemDescLocalPosition(Vector3 pos) { }

	// RVA: 0x4326154 Offset: 0x4326154 VA: 0x4326154 Slot: 65
	public virtual void SetSpecialData(string name, string desc, bool flag) { }

	// RVA: 0x43263F0 Offset: 0x43263F0 VA: 0x43263F0 Slot: 66
	public virtual void OnSetOriginal() { }

	// RVA: 0x43269D8 Offset: 0x43269D8 VA: 0x43269D8 Slot: 67
	public virtual void OnCloseUIExceptMagn() { }

	// RVA: 0x4326AD4 Offset: 0x4326AD4 VA: 0x4326AD4 Slot: 68
	public virtual void OnCloseAllUI() { }

	// RVA: 0x431CD98 Offset: 0x431CD98 VA: 0x431CD98 Slot: 69
	public virtual void SetNewQuaityIcon(uint id) { }

	// RVA: 0x431D238 Offset: 0x431D238 VA: 0x431D238
	protected bool IsNoIconItem(uint id) { }

	// RVA: 0x4326BC8 Offset: 0x4326BC8 VA: 0x4326BC8
	public void UpdateDescLabelYPos(int offset) { }

	// RVA: 0x4320470 Offset: 0x4320470 VA: 0x4320470 Slot: 70
	protected virtual void SetItemDescBg() { }

	// RVA: 0x43201C8 Offset: 0x43201C8 VA: 0x43201C8 Slot: 71
	protected virtual void OnItemDescBgChanged() { }

	[IDTag(1)]
	// RVA: 0x4320308 Offset: 0x4320308 VA: 0x4320308 Slot: 72
	public virtual void SetNewQuaitySpIcon(EInventory.AwardType type) { }

	[IDTag(0)]
	// RVA: 0x4326CA4 Offset: 0x4326CA4 VA: 0x4326CA4 Slot: 73
	public virtual void SetNewQuaitySpIcon(ESpecialItemWithoutDataType type) { }

	// RVA: 0x4326E8C Offset: 0x4326E8C VA: 0x4326E8C Slot: 74
	public virtual Vector2 GetItemNameWorldPos() { }

	// RVA: 0x4326F90 Offset: 0x4326F90 VA: 0x4326F90 Slot: 75
	public virtual Vector2 GetItemDescWorldPos() { }

	// RVA: 0x4324588 Offset: 0x4324588 VA: 0x4324588 Slot: 76
	public virtual void RefreshItemDesc(uint itemid, UIGrid iconGrid) { }

	// RVA: 0x4327E28 Offset: 0x4327E28 VA: 0x4327E28
	private void ClearDescLabelInlineSprites() { }

	// RVA: 0x432709C Offset: 0x432709C VA: 0x432709C
	private bool TryRefreshRankCallsignDesc(CSSharedItemData item) { }

	// RVA: 0x4327EAC Offset: 0x4327EAC VA: 0x4327EAC
	private static ResourceID GetRankCallsignDescMedalRes(RankCallsignAwardDesc awardDesc) { }

	// RVA: 0x4327578 Offset: 0x4327578 VA: 0x4327578
	private void SetNumLimitItemDesc(uint id) { }

	// RVA: 0x43280FC Offset: 0x43280FC VA: 0x43280FC Slot: 77
	public virtual void SetItemDesc(string name, string description) { }

	// RVA: 0x4328318 Offset: 0x4328318 VA: 0x4328318 Slot: 78
	public virtual void SetAlignmentVisble(bool show) { }

	// RVA: 0x4328374 Offset: 0x4328374 VA: 0x4328374 Slot: 79
	public virtual void SetSkillVisble(bool isVisble) { }

	// RVA: 0x4325EC4 Offset: 0x4325EC4 VA: 0x4325EC4
	private void SetSexIconVisible(bool isVisible) { }

	// RVA: 0x43284F0 Offset: 0x43284F0 VA: 0x43284F0 Slot: 80
	public virtual void OnShowAvatarSkill(AvatarSkillData skilldata) { }

	// RVA: 0x4328740 Offset: 0x4328740 VA: 0x4328740 Slot: 81
	public virtual void ShowAvatarAlignment(uint avatarID) { }

	// RVA: 0x43287A4 Offset: 0x43287A4 VA: 0x43287A4 Slot: 82
	public virtual void OnShowPetSkill(CSSharedItemData skilldata) { }

	// RVA: 0x432897C Offset: 0x432897C VA: 0x432897C
	private void OnTailorClothClick() { }

	// RVA: 0x4328AEC Offset: 0x4328AEC VA: 0x4328AEC
	private void OnTokenExchangeClick() { }

	// RVA: 0x4328E78 Offset: 0x4328E78 VA: 0x4328E78
	private void OnHyperBookClick() { }

	// RVA: 0x4328F44 Offset: 0x4328F44 VA: 0x4328F44
	private void OnBooyahPassBtnClick() { }

	// RVA: 0x4328FFC Offset: 0x4328FFC VA: 0x4328FFC
	private void OnIPCollabBtnClick() { }

	// RVA: 0x432910C Offset: 0x432910C VA: 0x432910C
	private void OnRankYearChestBtnClick() { }

	// RVA: 0x43264E4 Offset: 0x43264E4 VA: 0x43264E4
	public void SetTailorClothTagVisible(bool isVisible) { }

	// RVA: 0x4329270 Offset: 0x4329270 VA: 0x4329270
	public void SetTokenExchangeVisible(bool isVisible) { }

	// RVA: 0x4329340 Offset: 0x4329340 VA: 0x4329340
	public void SetHyperBookVisible(bool isVisible) { }

	// RVA: 0x43294F4 Offset: 0x43294F4 VA: 0x43294F4
	public void RefreshHyperBookPosition() { }

	// RVA: 0x43296F8 Offset: 0x43296F8 VA: 0x43296F8
	public void RefreshIPCollabPosition() { }

	// RVA: 0x432991C Offset: 0x432991C VA: 0x432991C
	public void SetBooyahPassVisible(bool isVisible) { }

	// RVA: 0x4329A54 Offset: 0x4329A54 VA: 0x4329A54
	public void SetIPCollabVisible(bool isVisible) { }

	// RVA: 0x4329CBC Offset: 0x4329CBC VA: 0x4329CBC
	public void SetRankYearChestVisible(bool isVisible) { }

	// RVA: 0x4329C50 Offset: 0x4329C50 VA: 0x4329C50
	private void HideQuickMessageLinkForIPCollab() { }

	// RVA: 0x4329DF4 Offset: 0x4329DF4 VA: 0x4329DF4
	public void ShowBooyahPassWithOutItemDesc() { }

	// RVA: 0x4329E88 Offset: 0x4329E88 VA: 0x4329E88
	public void SetTokenExchangeData(UIModelBigEvent.TokenTipsData tokenTipsData) { }

	// RVA: 0x432A310 Offset: 0x432A310 VA: 0x432A310
	public void SetScrollViewPanelDepth(int depth) { }

	// RVA: 0x432A38C Offset: 0x432A38C VA: 0x432A38C
	public void SetHyperBookPanelDepth(int depth) { }

	// RVA: 0x432A4D0 Offset: 0x432A4D0 VA: 0x432A4D0
	public void SetBooyahPassPanelDepth(int depth) { }

	// RVA: 0x432A5CC Offset: 0x432A5CC VA: 0x432A5CC
	public void SetIPCollabPanelDepth(int depth) { }

	// RVA: 0x432A6D0 Offset: 0x432A6D0 VA: 0x432A6D0
	public void SetRankYearChestPanelDepth(int depth) { }

	// RVA: 0x4327ADC Offset: 0x4327ADC VA: 0x4327ADC
	public void SetPrivilegeGridShow(bool isVisable) { }

	// RVA: 0x432A93C Offset: 0x432A93C VA: 0x432A93C
	private bool NeedSetPrivilegeShowContainer(uint itemId) { }

	// RVA: 0x432669C Offset: 0x432669C VA: 0x432669C
	public void SetPrivilegeShowContainerVisible(bool isVisible) { }

	// RVA: 0x43278F0 Offset: 0x43278F0 VA: 0x43278F0
	public void SetPrivilegeShowContainerData(uint itemId) { }

	// RVA: 0x432A7CC Offset: 0x432A7CC VA: 0x432A7CC
	protected bool IsFinishMoveShowUIHud(uint itemId) { }

	// RVA: 0x43276A8 Offset: 0x43276A8 VA: 0x43276A8
	private void RefreshFinishMovePanel(uint itemid) { }

	// RVA: 0x4325680 Offset: 0x4325680 VA: 0x4325680
	protected string GetInlineIconText(string text) { }

	// RVA: 0x432AB28 Offset: 0x432AB28 VA: 0x432AB28
	private void OnClick() { }

	// RVA: 0x432AC5C Offset: 0x432AC5C VA: 0x432AC5C
	public void SetTreasureBoxProbabilityTextPrefix(bool shouldAddPrefix) { }

	// RVA: 0x431D3F8 Offset: 0x431D3F8 VA: 0x431D3F8
	protected void .ctor() { }

	// RVA: 0x432AE68 Offset: 0x432AE68 VA: 0x432AE68
	private static void .cctor() { }

	// RVA: 0x432AF98 Offset: 0x432AF98 VA: 0x432AF98
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x432AFA0 Offset: 0x432AFA0 VA: 0x432AFA0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 24254
{

	// Fields
	public uint petId; // 0x10

	// Methods

	// RVA: 0x4327094 Offset: 0x4327094 VA: 0x4327094
	public void .ctor() { }

	// RVA: 0x432AFA8 Offset: 0x432AFA8 VA: 0x432AFA8
	internal bool <RefreshItemDesc>b__0(PetInfo x) { }
}
