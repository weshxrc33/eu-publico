// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINIP26_GachaItemController : UIBaseController, IUINIP26_GachaItemController // TypeDefIndex: 22891
{

	// Fields
	private const string BIG_REWARD_SWITCH_SELECTED_ANIM = "UIFX_Ninth_Gacha_GachaItemSuperLargeMale_Switch_01";
	private const string BIG_REWARD_SWITCH_UNSELECTED_ANIM = "UIFX_Ninth_Gacha_GachaItemSuperLargeMale_Switch_02";
	protected Action<int> m_onClickFunc; // 0xB0
	protected NIP26GachaItemViewBinding m_View; // 0xB8
	protected uint m_GachaID; // 0xC0
	protected int m_Idx; // 0xC4
	protected GachaShowItem m_GachaShowItem; // 0xC8
	protected BaseItemInfo m_Info; // 0xD0
	private UIModelGacha m_ModelGacha; // 0xD8
	private bool m_CDNReady; // 0xE0
	private CSSharedItemDataManager.StoreQuality m_ItemStoreQuality; // 0xE4
	private ResourceID m_IdleVfxResourceID; // 0xE8
	[CompilerGenerated]
	private uint <LayoutType>k__BackingField; // 0xEC

	// Properties
	public int Index { get; }
	public BaseItemInfo Info { get; }
	public uint LayoutType { get; set; }
	protected virtual bool IsBigRewardType { get; }

	// Methods

	// RVA: 0x3D101F4 Offset: 0x3D101F4 VA: 0x3D101F4
	public int get_Index() { }

	// RVA: 0x3D10254 Offset: 0x3D10254 VA: 0x3D10254 Slot: 56
	public BaseItemInfo get_Info() { }

	[CompilerGenerated]
	// RVA: 0x3D102B4 Offset: 0x3D102B4 VA: 0x3D102B4
	private void set_LayoutType(uint value) { }

	[CompilerGenerated]
	// RVA: 0x3D102BC Offset: 0x3D102BC VA: 0x3D102BC
	public uint get_LayoutType() { }

	// RVA: 0x3D0FCAC Offset: 0x3D0FCAC VA: 0x3D0FCAC Slot: 64
	protected virtual bool get_IsBigRewardType() { }

	// RVA: 0x3D102C4 Offset: 0x3D102C4 VA: 0x3D102C4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D10378 Offset: 0x3D10378 VA: 0x3D10378 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D0FD0C Offset: 0x3D0FD0C VA: 0x3D0FD0C Slot: 65
	protected virtual NIP26GachaItemViewBinding CreateItemViewBinding() { }

	// RVA: 0x3D105E8 Offset: 0x3D105E8 VA: 0x3D105E8
	protected NIP26GachaItemViewBinding CreateNIP26ItemBinding(GameObject root, TweenScale animScale, UISprite selectedBG, UIButton btnTip, UISprite qualityBG, UISprite spriteQualityPlus, UISprite quality, GameObject obtainedSprite, UILabel dropUpLabel, UISprite spriteOrangeQualityPlus, BaseItemView2 baseInfoView, GameObject finishedSprite, GameObject onlyOnceSprite, VFXCreateHelper animSprite, VFXCreateHelper flickerEffect, VFXCreateHelper vfxNormal, VFXCreateHelper selectVfx) { }

	// RVA: 0x3D0F81C Offset: 0x3D0F81C VA: 0x3D0F81C
	protected NIP26GachaItemViewBinding CreateBigRewardBinding(GameObject root, TweenScale animScale, UISprite selectedBG, UIButton btnTip, UISprite qualityBG, UISprite spriteQualityPlus, UISprite quality, GameObject obtainedSprite, UILabel dropUpLabel, UISprite spriteOrangeQualityPlus, BaseItemView2 baseInfoView, GameObject finishedSprite, GameObject onlyOnceSprite, Transform vfx, VFXCreateHelper animSprite, VFXCreateHelper flickerEffect, VFXCreateHelper vfxNormal, VFXCreateHelper selectVfx, Animation switchAnimation) { }

	// RVA: 0x3D10844 Offset: 0x3D10844 VA: 0x3D10844 Slot: 40
	public override void Hide() { }

	// RVA: 0x3D10BD8 Offset: 0x3D10BD8 VA: 0x3D10BD8 Slot: 39
	public override void Show() { }

	// RVA: 0x3D10F70 Offset: 0x3D10F70 VA: 0x3D10F70
	public void SetLayoutType(uint layoutType) { }

	// RVA: 0x3D10FD8 Offset: 0x3D10FD8 VA: 0x3D10FD8 Slot: 57
	public void InitOnClickFunc(Action<int> onClick) { }

	// RVA: 0x3D11048 Offset: 0x3D11048 VA: 0x3D11048
	protected void OnBtnTipClick() { }

	// RVA: 0x3D110C8 Offset: 0x3D110C8 VA: 0x3D110C8 Slot: 58
	public void SetCDNReady(bool cndReady) { }

	// RVA: 0x3D11190 Offset: 0x3D11190 VA: 0x3D11190 Slot: 59
	public void SetViewInfo(uint gachaID, int idx, GachaShowItem info, bool isShowDropUp = false) { }

	// RVA: 0x3D11714 Offset: 0x3D11714 VA: 0x3D11714 Slot: 66
	protected virtual void SetQualityBG(int quality, UISprite qualityBG, bool rareItem) { }

	// RVA: 0x3D11ADC Offset: 0x3D11ADC VA: 0x3D11ADC Slot: 62
	public void ShowNIP26View(UINIP26_GachaItemController.ViewStage stage, float alpha = 1, bool silent = false, bool suppressSelectVfx = false) { }

	// RVA: 0x3D11DFC Offset: 0x3D11DFC VA: 0x3D11DFC
	private void ShowBigRewardView(UINIP26_GachaItemController.ViewStage stage, float alpha, bool silent, bool suppressSelectVfx) { }

	// RVA: 0x3D12974 Offset: 0x3D12974 VA: 0x3D12974 Slot: 63
	public void PlayBigRewardSwitchAnimation(bool isSelected) { }

	// RVA: 0x3D12398 Offset: 0x3D12398 VA: 0x3D12398
	public void PlayIdleAnim() { }

	// RVA: 0x3D12184 Offset: 0x3D12184 VA: 0x3D12184
	public void PlayLoopAnim() { }

	// RVA: 0x3D10A1C Offset: 0x3D10A1C VA: 0x3D10A1C
	public void ResetAnim() { }

	// RVA: 0x3D12498 Offset: 0x3D12498 VA: 0x3D12498
	protected void PlayHilightAudio() { }

	// RVA: 0x3D122B8 Offset: 0x3D122B8 VA: 0x3D122B8
	protected void PlayTranslucentAudio() { }

	// RVA: 0x3D12834 Offset: 0x3D12834 VA: 0x3D12834
	protected void PlayGetRewardAudio() { }

	// RVA: 0x3D1160C Offset: 0x3D1160C VA: 0x3D1160C
	private void SetTransientVfxActive(bool active) { }

	// RVA: 0x3D1055C Offset: 0x3D1055C VA: 0x3D1055C
	private void SetVfxDisable() { }

	// RVA: 0x3D10D58 Offset: 0x3D10D58 VA: 0x3D10D58
	private void RefreshPersistentIdleVfx() { }

	// RVA: 0x3D11FE4 Offset: 0x3D11FE4 VA: 0x3D11FE4
	private void PlayAnimSpriteOnceVfx() { }

	// RVA: 0x3D12DC8 Offset: 0x3D12DC8 VA: 0x3D12DC8
	private void PlaySelectOnceVfx() { }

	// RVA: 0x3D12694 Offset: 0x3D12694 VA: 0x3D12694
	private void PlayGetRewardVfx() { }

	// RVA: 0x3D12C04 Offset: 0x3D12C04 VA: 0x3D12C04
	private static ResourceID GetIdleFXByQuality(CSSharedItemDataManager.StoreQuality quality) { }

	// RVA: 0x3D12578 Offset: 0x3D12578 VA: 0x3D12578
	private void SetSelectVfxActive(bool active) { }

	[IDTag(0)]
	// RVA: 0x3D119EC Offset: 0x3D119EC VA: 0x3D119EC
	private static void SetActive(GameObject gameObject, bool active) { }

	[IDTag(1)]
	// RVA: 0x3D12B14 Offset: 0x3D12B14 VA: 0x3D12B14
	private static void SetActive(VFXCreateHelper helper, bool active) { }

	// RVA: 0x3D12F68 Offset: 0x3D12F68 VA: 0x3D12F68 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D11514 Offset: 0x3D11514 VA: 0x3D11514
	private void ResizeItemIconSize() { }

	// RVA: 0x3D0FB80 Offset: 0x3D0FB80 VA: 0x3D0FB80
	public void .ctor() { }

	// RVA: 0x3D12FD4 Offset: 0x3D12FD4 VA: 0x3D12FD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D12FDC Offset: 0x3D12FDC VA: 0x3D12FDC
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3D12FE4 Offset: 0x3D12FE4 VA: 0x3D12FE4
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3D12FEC Offset: 0x3D12FEC VA: 0x3D12FEC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ViewStage // TypeDefIndex: 22890
{

	// Fields
	public int value__; // 0x0
	public const UINIP26_GachaItemController.ViewStage NORMAL = 0;
	public const UINIP26_GachaItemController.ViewStage TRANSLUCENT = 1;
	public const UINIP26_GachaItemController.ViewStage HIGHLIGHT = 2;
	public const UINIP26_GachaItemController.ViewStage SELECTED = 3;
	public const UINIP26_GachaItemController.ViewStage GET_REWARD = 4;
}
