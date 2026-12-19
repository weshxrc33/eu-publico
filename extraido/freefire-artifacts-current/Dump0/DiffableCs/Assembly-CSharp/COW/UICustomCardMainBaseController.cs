// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UICustomCardMainBaseController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14883
{

	// Fields
	protected GameObject m_DrawRootGo; // 0xB0
	protected UIButton m_DrawOneBtn; // 0xB8
	protected UINetworkTexture m_DrawOneBtnTexture; // 0xC0
	protected UILabel m_DrawOneBtnLabel; // 0xC8
	protected GameObject m_DrawFreeRedGo; // 0xD0
	protected GameObject tokenDrawOneRootGo; // 0xD8
	protected UISprite m_tokenDrawOneSprite; // 0xE0
	protected UILabel m_tokenDrawOneConsumeLabel; // 0xE8
	protected UIButton m_DrawFiveBtn; // 0xF0
	protected UINetworkTexture m_DrawFiveBtnTexture; // 0xF8
	protected UILabel m_DrawFiveBtnLabel; // 0x100
	protected GameObject tokenDrawFiveRootGo; // 0x108
	protected UISprite m_tokenDrawFiveSprite; // 0x110
	protected UILabel m_tokenDrawFiveConsumeLabel; // 0x118
	protected UINetworkTexture m_FloorRewardSmallBoxTexture; // 0x120
	protected UIButton m_FloorRewardSmallBoxBtn; // 0x128
	protected GameObject m_FloorRewardSmallGo; // 0x130
	protected UINetworkTexture m_FloorRewardBoxTexture; // 0x138
	protected Transform m_FloorRewardBoxEffectParent; // 0x140
	protected UIButton m_FloorRewardBoxBtn; // 0x148
	protected UINetworkTexture m_JackpotBtnTexture; // 0x150
	protected UILabel m_JackpotBtnLabel; // 0x158
	protected UIButton m_JackpotBtn; // 0x160
	protected Animation m_Anim; // 0x168
	protected List<UIBigEvent_CustomCard_MainCardInfoController> cards; // 0x170
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0x178
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x180
	private ResourceID m_BoxEffectVFXResID; // 0x188
	private GameObject m_BoxEffectVFXGO; // 0x190
	private ResourceID m_SmallBoxEffectVFXResID; // 0x198
	private GameObject m_SmallBoxEffectVFXGO; // 0x1A0
	private ResourceID m_StageEffectVFXResID; // 0x1A8
	private GameObject m_StageEffectVFXGO; // 0x1B0
	private ResourceID m_AppearEffectVFXResID; // 0x1B8
	private GameObject m_AppearEffectVFXGO; // 0x1C0
	private ResourceID m_CombineEffectVFXResID; // 0x1C8
	private GameObject m_CombineEffectVFXGO; // 0x1D0
	private ResourceID m_DrawOneBtnEffectVFXResID; // 0x1D8
	private GameObject m_DrawOneBtnEffectVFXGO; // 0x1E0
	private ResourceID m_DrawFiveBtnEffectVFXResID; // 0x1E8
	private GameObject m_DrawFiveBtnEffectVFXGO; // 0x1F0
	private ResourceID m_FloorFlyEffectVFXResID; // 0x1F8
	private GameObject m_FloorFlyEffectVFXGO; // 0x200
	private uint m_CurrentFloorPrompt; // 0x208
	private bool isOpenning; // 0x20C
	private uint m_AnimDelayKey; // 0x210
	private float m_temp_length; // 0x214
	private bool isLoopFloorReward; // 0x218
	private const string CARD_COMBINE_ANIM = "UIFX_Ui_CustomCard_MainCard_Combine";
	private const string CARD_STAND_ANIM = "UIFX_Ui_CustomCard_MainCard_Stand";
	private const string SMALL_BOX_STAND_ANIM = "UIFX_Ui_CustomCard_holographic_Appear_Stand";
	private const string SMALL_BOX_DISAPPEAR_ANIM = "UIFX_Ui_CustomCard_holographic_Appear_death";
	private const string FLOOR_FLY_STAND_ANIM = "UIFX_CustomCard_TrailEffect01";
	private const string FLOOR_FLY_BOMB_ANIM = "UIFX_CustomCard_TrailEffect02";
	private const string CARDMAIN_IN_ANIM_END_EVT = "CustomCard_In_End";
	private const string BOX_APPEAR_ANIM_START_EVT = "CustomCard_Appear_Start";
	private const string BOX_APPEAR_ANIM_END_EVT = "CustomCard_Appear_End";
	private const string CARD_COMBINE_ANIM_END_EVT = "CustomCard_Box_Receive_End";
	protected const float CARD_ANIM_INTERVAL = 0;
	protected const float FLOOR_FLY_EFFECT_DURATION = 0.5;
	protected const float FLOOR_FLY_EFFECT_BOMB_DURATION = 1;
	private int mCardCombimeAnimStage; // 0x21C
	private AutoOpenIntegrationData m_CacheFloorRewardData; // 0x220
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x228

	// Properties
	protected virtual string BoxAppearAnim { get; }
	protected virtual string BoxShakeAnim { get; }
	protected virtual string CardCombineAnim { get; }
	protected virtual string CardMainStandAnim { get; }
	protected virtual string CardMainInAnim { get; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x178084C Offset: 0x178084C VA: 0x178084C Slot: 61
	protected virtual string get_BoxAppearAnim() { }

	// RVA: 0x17808CC Offset: 0x17808CC VA: 0x17808CC Slot: 62
	protected virtual string get_BoxShakeAnim() { }

	// RVA: 0x178094C Offset: 0x178094C VA: 0x178094C Slot: 63
	protected virtual string get_CardCombineAnim() { }

	// RVA: 0x17809CC Offset: 0x17809CC VA: 0x17809CC Slot: 64
	protected virtual string get_CardMainStandAnim() { }

	// RVA: 0x1780A4C Offset: 0x1780A4C VA: 0x1780A4C Slot: 65
	protected virtual string get_CardMainInAnim() { }

	// RVA: 0x1780ACC Offset: 0x1780ACC VA: 0x1780ACC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1781104 Offset: 0x1781104 VA: 0x1781104 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x17814A4 Offset: 0x17814A4 VA: 0x17814A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1781BB0 Offset: 0x1781BB0 VA: 0x1781BB0
	public bool GetFreeDrawGuide(out UIWidget targetWidget, out UIButton finishButton) { }

	//  Slot: 66
	public abstract void CreateCard();

	// RVA: 0x1781C4C Offset: 0x1781C4C VA: 0x1781C4C
	public float GetAppearDelay(int index, int length, float interval) { }

	// RVA: 0x1781DA4 Offset: 0x1781DA4 VA: 0x1781DA4
	protected void PlayCardAnim(string strAnim) { }

	// RVA: 0x1781F70 Offset: 0x1781F70 VA: 0x1781F70
	protected bool PlayAnim(string strAnim, out float length) { }

	[IDTag(1)]
	// RVA: 0x1781084 Offset: 0x1781084 VA: 0x1781084
	private bool IsVailAnimEvent(string strAnim, string strEvt) { }

	[IDTag(0)]
	// RVA: 0x17820D4 Offset: 0x17820D4 VA: 0x17820D4
	private bool IsVailAnimEvent(Animation anim, string strAnim, string strEvt) { }

	// RVA: 0x17822D4 Offset: 0x17822D4 VA: 0x17822D4
	private void InitCDN() { }

	// RVA: 0x17826B4 Offset: 0x17826B4 VA: 0x17826B4
	private void InitEffectVFX() { }

	// RVA: 0x1782F74 Offset: 0x1782F74 VA: 0x1782F74
	private void RefershFloorRewardBoxCdn() { }

	// RVA: 0x17824C4 Offset: 0x17824C4 VA: 0x17824C4
	private void RefershDrawView() { }

	// RVA: 0x1783110 Offset: 0x1783110 VA: 0x1783110
	private void InitView() { }

	// RVA: 0x1783204 Offset: 0x1783204 VA: 0x1783204
	private void RefershCardView() { }

	// RVA: 0x1783374 Offset: 0x1783374 VA: 0x1783374
	private void RefershFloorRewardBox() { }

	// RVA: 0x1783C1C Offset: 0x1783C1C VA: 0x1783C1C
	private void OnClickDrawOneBtn() { }

	// RVA: 0x1783C98 Offset: 0x1783C98 VA: 0x1783C98
	private void OnClickDrawFiveBtn() { }

	// RVA: 0x1783D14 Offset: 0x1783D14 VA: 0x1783D14
	private void OnClickFloorRewardBoxBtn() { }

	// RVA: 0x1783D94 Offset: 0x1783D94 VA: 0x1783D94
	private void OnClickFloorRewardPreviewBtn() { }

	// RVA: 0x1784080 Offset: 0x1784080 VA: 0x1784080
	private void OnClickJackpotBtn() { }

	// RVA: 0x1784190 Offset: 0x1784190 VA: 0x1784190 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17842E4 Offset: 0x17842E4 VA: 0x17842E4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1784398 Offset: 0x1784398 VA: 0x1784398
	private void CreateFloorRewardAppearEffect() { }

	// RVA: 0x1784818 Offset: 0x1784818 VA: 0x1784818
	private void CreateCardCombineAppearEffect() { }

	// RVA: 0x1784C00 Offset: 0x1784C00 VA: 0x1784C00
	private bool CreateFloorFlyEffect() { }

	// RVA: 0x1784F70 Offset: 0x1784F70 VA: 0x1784F70
	private void OnRedPointCallback() { }

	// RVA: 0x1784FC8 Offset: 0x1784FC8 VA: 0x1784FC8
	private void OnRecordCardSourceCallback(uint id) { }

	// RVA: 0x178506C Offset: 0x178506C VA: 0x178506C
	private void OnExchangePopupWndCloseCallback() { }

	// RVA: 0x1785664 Offset: 0x1785664 VA: 0x1785664
	private void OnCommonRewardWndFinishCallback(RewardWndCfg cfg) { }

	// RVA: 0x17856E4 Offset: 0x17856E4 VA: 0x17856E4
	private void OnFloorRewardReceiveCallback(AutoOpenIntegrationData ctx) { }

	// RVA: 0x178510C Offset: 0x178510C VA: 0x178510C
	private void ExecuteFloorRewardAnim() { }

	// RVA: 0x1785C30 Offset: 0x1785C30 VA: 0x1785C30
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x17862DC Offset: 0x17862DC VA: 0x17862DC
	private void OnEnterAnimDelayCallback() { }

	// RVA: 0x1786338 Offset: 0x1786338 VA: 0x1786338
	private void OnFloorRewardAppearAnimEndDelayCallback() { }

	// RVA: 0x1786394 Offset: 0x1786394 VA: 0x1786394
	private void OnFloorRewardReceiveAnimEndDelayCallback() { }

	// RVA: 0x1786A18 Offset: 0x1786A18 VA: 0x1786A18
	private void OnFloorFlyEffectTweenFinished() { }

	// RVA: 0x1786770 Offset: 0x1786770 VA: 0x1786770
	private void OnFloorFlyFinishDelayCallback() { }

	// RVA: 0x1786C54 Offset: 0x1786C54 VA: 0x1786C54 Slot: 67
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1786CAC Offset: 0x1786CAC VA: 0x1786CAC Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1786CB4 Offset: 0x1786CB4 VA: 0x1786CB4
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1781228 Offset: 0x1781228 VA: 0x1781228 Slot: 60
	public void OnTemplateUIInit() { }

	// RVA: 0x1786CBC Offset: 0x1786CBC VA: 0x1786CBC
	protected void .ctor() { }

	// RVA: 0x1786D94 Offset: 0x1786D94 VA: 0x1786D94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1786D9C Offset: 0x1786D9C VA: 0x1786D9C
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1786DA4 Offset: 0x1786DA4 VA: 0x1786DA4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
