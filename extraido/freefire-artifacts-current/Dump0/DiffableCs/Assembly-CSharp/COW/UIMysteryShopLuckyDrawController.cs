// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopLuckyDrawController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18075
{

	// Fields
	private UIMysteryShopLuckyDrawView m_View; // 0xB0
	private UIModelMysteryShop m_Model; // 0xB8
	private UIMysteryShopController m_Host; // 0xC0
	private UIMysteryShopButtonController m_GetLuckButtonCtrl; // 0xC8
	private UIMysteryShopButtonController m_StopButtonCtrl; // 0xD0
	private UIMysteryShopButtonController m_GoShopButtonCtrl; // 0xD8
	private UIMysteryShopButtonController m_ReDrawButtonCtrl; // 0xE0
	private UIMysteryShopNumberController m_NumberCtrl; // 0xE8
	private UIMysteryShopLuckyShareController m_LuckyShareCtrl; // 0xF0
	private GameObject m_DiscountBannerVFX; // 0xF8
	private AudioResource m_RandomStateLoopAudioSource; // 0x100
	private readonly List<ulong> m_LuckyDrawPreviewItemList; // 0x108
	private uint m_LuckyDrawPreviewCarouselDelayCall; // 0x110
	private uint m_LuckyDrawPreviewSwitchDelayCall; // 0x114
	private int m_LuckyDrawPreviewItemIndex; // 0x118
	private int m_PreviewInteractionFingerId; // 0x11C
	private UIMysteryShopLuckyDrawController.EDrawState m_DrawState; // 0x120
	private uint m_CurrentDiscount; // 0x124
	private uint m_CurrentResultType; // 0x128
	private bool m_IsWaitingForShopInfo; // 0x12C
	private bool m_HasRequestedDrawResult; // 0x12D
	private bool m_ShowResultWithoutStopAnimation; // 0x12E
	private bool m_IsPreviewInteracting; // 0x12F
	private const float LuckyDrawPreviewSwitchDelaySeconds = 0.3;

	// Methods

	// RVA: 0x2615A18 Offset: 0x2615A18 VA: 0x2615A18
	public static ResourceID GetResourceID() { }

	// RVA: 0x2615ACC Offset: 0x2615ACC VA: 0x2615ACC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2616434 Offset: 0x2616434 VA: 0x2616434 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26167B8 Offset: 0x26167B8 VA: 0x26167B8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2616850 Offset: 0x2616850 VA: 0x2616850
	private void Update() { }

	// RVA: 0x2613B74 Offset: 0x2613B74 VA: 0x2613B74
	public void SetHost(UIMysteryShopController host) { }

	// RVA: 0x26134CC Offset: 0x26134CC VA: 0x26134CC
	public void RefreshContent() { }

	// RVA: 0x2614394 Offset: 0x2614394 VA: 0x2614394
	public bool HandleBackButton() { }

	// RVA: 0x2616EAC Offset: 0x2616EAC VA: 0x2616EAC
	private void RefreshLuckyDrawPreviewItems() { }

	// RVA: 0x2617580 Offset: 0x2617580 VA: 0x2617580
	private bool HasSameLuckyDrawPreviewItems(List<ulong> previewItemList) { }

	// RVA: 0x2616D8C Offset: 0x2616D8C VA: 0x2616D8C
	private void ShowCurrentLuckyDrawPreviewItem() { }

	// RVA: 0x26176B8 Offset: 0x26176B8 VA: 0x26176B8
	private void ScheduleLuckyDrawPreviewCarousel() { }

	// RVA: 0x2617820 Offset: 0x2617820 VA: 0x2617820
	private void OnLuckyDrawPreviewCarousel() { }

	// RVA: 0x2617914 Offset: 0x2617914 VA: 0x2617914
	private void PlayLuckyDrawPreviewSwitchAnimation(Action onCompleted) { }

	// RVA: 0x26169B0 Offset: 0x26169B0 VA: 0x26169B0
	private void HandlePreviewTouchInput() { }

	// RVA: 0x2616C70 Offset: 0x2616C70 VA: 0x2616C70
	private bool TryBeginPreviewInteraction(Vector2 screenPosition) { }

	// RVA: 0x2616BEC Offset: 0x2616BEC VA: 0x2616BEC
	private void EndPreviewInteraction() { }

	// RVA: 0x2616FBC Offset: 0x2616FBC VA: 0x2616FBC
	private void RefreshDrawTitleCdn() { }

	// RVA: 0x261713C Offset: 0x261713C VA: 0x261713C
	private void RefreshDiscountBannerVFX() { }

	// RVA: 0x26172B0 Offset: 0x26172B0 VA: 0x26172B0
	private void ShowInitState() { }

	// RVA: 0x2617BC0 Offset: 0x2617BC0 VA: 0x2617BC0
	private void ShowDrawingState() { }

	// RVA: 0x2617F0C Offset: 0x2617F0C VA: 0x2617F0C
	private void ShowWaitingResultState(bool showResultWithoutStopAnimation) { }

	// RVA: 0x2617F88 Offset: 0x2617F88 VA: 0x2617F88
	private void PlayStopAnimation(CSGetMysteryLuckyDrawNewRes result) { }

	// RVA: 0x2618008 Offset: 0x2618008 VA: 0x2618008
	private void ShowResult(CSGetMysteryLuckyDrawNewRes result) { }

	// RVA: 0x261833C Offset: 0x261833C VA: 0x261833C
	private void OnBtnGetLuckClick() { }

	// RVA: 0x261849C Offset: 0x261849C VA: 0x261849C
	private void OnBtnStopClick() { }

	// RVA: 0x2617440 Offset: 0x2617440 VA: 0x2617440
	private void RequestDrawResult(bool showResultWithoutStopAnimation) { }

	// RVA: 0x2617D6C Offset: 0x2617D6C VA: 0x2617D6C
	private void PlayRandomStateSound() { }

	// RVA: 0x2616558 Offset: 0x2616558 VA: 0x2616558
	private void StopRandomStateSound(bool playStopSound) { }

	// RVA: 0x2618604 Offset: 0x2618604 VA: 0x2618604
	private void OnBtnGoShopClick() { }

	// RVA: 0x2618754 Offset: 0x2618754 VA: 0x2618754
	private void OnBtnReDrawClick() { }

	// RVA: 0x26188A4 Offset: 0x26188A4 VA: 0x26188A4
	private void OnBtnShareClick() { }

	// RVA: 0x2618DCC Offset: 0x2618DCC VA: 0x2618DCC
	private void ClearLuckyDrawPreviewCarouselDelayCall() { }

	// RVA: 0x2617B04 Offset: 0x2617B04 VA: 0x2617B04
	private void ClearLuckyDrawPreviewSwitchDelayCall() { }

	// RVA: 0x26166C4 Offset: 0x26166C4 VA: 0x26166C4
	private void PauseLuckyDrawPreviewSwitching() { }

	// RVA: 0x2618E88 Offset: 0x2618E88 VA: 0x2618E88 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2618F14 Offset: 0x2618F14 VA: 0x2618F14 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2619084 Offset: 0x2619084 VA: 0x2619084
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2619144 Offset: 0x2619144 VA: 0x2619144
	private void <OnLuckyDrawPreviewCarousel>b__37_0() { }

	[CompilerGenerated]
	// RVA: 0x26191CC Offset: 0x26191CC VA: 0x26191CC
	private void <RefreshDrawTitleCdn>b__42_0() { }

	[CompilerGenerated]
	// RVA: 0x2619240 Offset: 0x2619240 VA: 0x2619240
	private void <OnBtnShareClick>b__56_0() { }

	// RVA: 0x261926C Offset: 0x261926C VA: 0x261926C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2619274 Offset: 0x2619274 VA: 0x2619274
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x261927C Offset: 0x261927C VA: 0x261927C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EDrawState // TypeDefIndex: 18073
{

	// Fields
	public int value__; // 0x0
	public const UIMysteryShopLuckyDrawController.EDrawState Init = 0;
	public const UIMysteryShopLuckyDrawController.EDrawState Drawing = 1;
	public const UIMysteryShopLuckyDrawController.EDrawState WaitingResult = 2;
	public const UIMysteryShopLuckyDrawController.EDrawState Result = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 18074
{

	// Fields
	public UIMysteryShopLuckyDrawController <>4__this; // 0x10
	public Action onCompleted; // 0x18

	// Methods

	// RVA: 0x2617AFC Offset: 0x2617AFC VA: 0x2617AFC
	public void .ctor() { }

	// RVA: 0x2619284 Offset: 0x2619284 VA: 0x2619284
	internal void <PlayLuckyDrawPreviewSwitchAnimation>b__0() { }
}
