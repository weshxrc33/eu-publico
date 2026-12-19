// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSLobbyWarmUpController : UIBigEventWarmUpBaseController // TypeDefIndex: 15083
{

	// Fields
	private const string ActivityDescLocKey = "T_56_WYH_NB2RESYS_PREHEATDESC";
	private const int CharacterTexDepthOffset = 1;
	private const string ChangeAniSelectKonanName = "UIFX_UINB2RESYS_LobbyWarmUp_ChangeAni_Upper";
	private const string ChangeAniSelectOrochimaruName = "UIFX_UINB2RESYS_LobbyWarmUp_ChangeAni_Lower";
	private const string ChangeAniEvtSelectKonan = "NB2RE_Warmup_SelectKonan";
	private const string ChangeAniEvtSelectOrochimaru = "NB2RE_Warmup_SelectOrochimaru";
	private const float CarouselStartDelay = 1;
	private UINB2RESYSLobbyWarmUpView m_View; // 0x150
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0x158
	private BaseItemInfo m_OldBundleItem; // 0x160
	private BaseItemInfo m_NewBundleItem; // 0x168
	private BaseItemInfo m_TitlePreviewItem; // 0x170
	private bool m_OldBundleOwned; // 0x178
	private int m_CharacterTopDepth; // 0x17C
	private int m_CharacterBottomDepth; // 0x180
	private UINB2RESYSLobbyWarmUpController.ECharacterShowMode m_CharacterShowMode; // 0x184
	private ENB2RESYSBundleChoice m_ShowingBundle; // 0x188
	private uint m_CarouselDelayCall; // 0x18C
	private readonly HashSet<UINetworkTexture> m_LoadedTextures; // 0x190

	// Properties
	private ENB2RESYSBundleChoice SelectedBundle { get; }

	// Methods

	// RVA: 0x185AFD0 Offset: 0x185AFD0 VA: 0x185AFD0
	public static ResourceID GetResourceID() { }

	// RVA: 0x185B07C Offset: 0x185B07C VA: 0x185B07C Slot: 79
	protected override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x185B0D4 Offset: 0x185B0D4 VA: 0x185B0D4 Slot: 80
	protected override string GetTitleCDNUrl() { }

	// RVA: 0x185B15C Offset: 0x185B15C VA: 0x185B15C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x185B630 Offset: 0x185B630 VA: 0x185B630 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x185B79C Offset: 0x185B79C VA: 0x185B79C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x185BA70 Offset: 0x185BA70 VA: 0x185BA70 Slot: 83
	protected override void OnCloseClick() { }

	// RVA: 0x185BACC Offset: 0x185BACC VA: 0x185BACC
	private ENB2RESYSBundleChoice get_SelectedBundle() { }

	// RVA: 0x185BBE8 Offset: 0x185BBE8 VA: 0x185BBE8
	private bool HasConfirmedSelection() { }

	// RVA: 0x185BB7C Offset: 0x185BB7C VA: 0x185BB7C
	private ENB2RESYSBundleChoice GetConfirmedBundleChoice(ENB2RESYSBundleChoice choice) { }

	[IDTag(1)]
	// RVA: 0x185BC4C Offset: 0x185BC4C VA: 0x185BC4C
	private void LoadCdn() { }

	[IDTag(0)]
	// RVA: 0x185BDA4 Offset: 0x185BDA4 VA: 0x185BDA4
	private void LoadCdn(UINetworkTexture texture, int cdnType) { }

	// RVA: 0x185B8D0 Offset: 0x185B8D0 VA: 0x185B8D0
	private void StopDownloadTextures() { }

	// RVA: 0x185C0B4 Offset: 0x185C0B4 VA: 0x185C0B4 Slot: 84
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x185C168 Offset: 0x185C168 VA: 0x185C168 Slot: 85
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x185C2C4 Offset: 0x185C2C4 VA: 0x185C2C4
	private void OnNB2RESYSWarmUpInfoCallback() { }

	// RVA: 0x185C330 Offset: 0x185C330 VA: 0x185C330
	private void OnNB2RESYSWarmUpBundleChoiceCallback() { }

	// RVA: 0x185C518 Offset: 0x185C518 VA: 0x185C518 Slot: 86
	protected override void OnBigEventWarmupSettingCallback(List<BigEventShowAwardDesc> list) { }

	// RVA: 0x185B6C8 Offset: 0x185B6C8 VA: 0x185B6C8
	private void InitUI() { }

	// RVA: 0x185C404 Offset: 0x185C404 VA: 0x185C404
	private void RefreshUI() { }

	// RVA: 0x185B598 Offset: 0x185B598 VA: 0x185B598
	private void CacheCharacterDepths() { }

	// RVA: 0x185C8F0 Offset: 0x185C8F0 VA: 0x185C8F0
	private void SetFrontCharacter(ENB2RESYSBundleChoice front) { }

	// RVA: 0x185C988 Offset: 0x185C988 VA: 0x185C988
	private void SetCharacterLayer(UINetworkTexture characterTex, UINetworkTexture selectedTex, bool isFront) { }

	// RVA: 0x185C818 Offset: 0x185C818 VA: 0x185C818
	private void RefreshCharacterShow() { }

	// RVA: 0x185CA40 Offset: 0x185CA40 VA: 0x185CA40
	private void ShowStaticCharacter(ENB2RESYSBundleChoice bundle) { }

	// RVA: 0x185CB38 Offset: 0x185CB38 VA: 0x185CB38
	private void StartCarousel() { }

	// RVA: 0x185D010 Offset: 0x185D010 VA: 0x185D010
	private void PlayNextCarouselAni() { }

	// RVA: 0x185C470 Offset: 0x185C470 VA: 0x185C470
	private void PlaySelectedBundleAni() { }

	// RVA: 0x185CC7C Offset: 0x185CC7C VA: 0x185CC7C
	private void SetSelectedBgVisible(bool visible) { }

	// RVA: 0x185D168 Offset: 0x185D168 VA: 0x185D168
	private float PlayChangeAni(ENB2RESYSBundleChoice bundle) { }

	// RVA: 0x185CD74 Offset: 0x185CD74 VA: 0x185CD74
	private void SampleChangeAniEnd(ENB2RESYSBundleChoice bundle) { }

	// RVA: 0x185B808 Offset: 0x185B808 VA: 0x185B808
	private void StopChangeAni() { }

	// RVA: 0x185D3A0 Offset: 0x185D3A0 VA: 0x185D3A0
	private string GetChangeAniName(ENB2RESYSBundleChoice bundle) { }

	// RVA: 0x185D464 Offset: 0x185D464 VA: 0x185D464
	private void OnChangeAniEvt(string evtName) { }

	// RVA: 0x185D584 Offset: 0x185D584 VA: 0x185D584
	private void OnClickOpenSelect() { }

	// RVA: 0x185D9A8 Offset: 0x185D9A8 VA: 0x185D9A8
	private void OnClickTitlePreview() { }

	// RVA: 0x185DA04 Offset: 0x185DA04 VA: 0x185DA04
	private void OpenItemPreview(BaseItemInfo itemInfo) { }

	// RVA: 0x185DB88 Offset: 0x185DB88 VA: 0x185DB88
	public void .ctor() { }

	// RVA: 0x185DC14 Offset: 0x185DC14 VA: 0x185DC14
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x185DC1C Offset: 0x185DC1C VA: 0x185DC1C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x185DC24 Offset: 0x185DC24 VA: 0x185DC24
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x185DC2C Offset: 0x185DC2C VA: 0x185DC2C
	public void <>iFixBaseProxy_OnCloseClick() { }

	// RVA: 0x185DC34 Offset: 0x185DC34 VA: 0x185DC34
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x185DC3C Offset: 0x185DC3C VA: 0x185DC3C
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ECharacterShowMode // TypeDefIndex: 15082
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSLobbyWarmUpController.ECharacterShowMode None = 0;
	public const UINB2RESYSLobbyWarmUpController.ECharacterShowMode Static = 1;
	public const UINB2RESYSLobbyWarmUpController.ECharacterShowMode Carousel = 2;
}
