// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2BigEventTemplateController : UIBaseController, IBigEventTemplateLobbyIconBanner // TypeDefIndex: 17481
{

	// Fields
	private UILobbyNewEventBigEventTemplateView m_View; // 0xB0
	private UICountDownController m_BigEventTemplateCountDownCtrl; // 0xB8
	private UINewDownloadInfoController m_BigEventTemplateEntranceDownloadCtrl; // 0xC0
	private UITipsNormalController m_RedTipsCtrl; // 0xC8
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xD0
	private float m_NextCheckTime; // 0xD8
	private ResourceID m_BigEventTemplateEntranceEffectVFXResID; // 0xDC
	private GameObject m_BigEventTemplateEntranceEffectVFXGO; // 0xE0
	private EBigEventTemplateUseType m_TemplateUseType; // 0xE8
	private UILobbyV2BigEventTemplateController.EntranceLocation m_EntranceLocation; // 0xEC
	[CompilerGenerated]
	private BigEventTemplateLobbyIconBannerStatus <BannerStatus>k__BackingField; // 0xF0
	private GameObject m_FlyEffectGo; // 0xF8
	private GameObject m_BannerAppearEffectGo; // 0x100
	private GameObject m_BannerDisappearEffectGo; // 0x108
	private readonly float FlyDuration; // 0x110
	private readonly string BannerAnimInLeft; // 0x118
	private readonly string BannerAnimOutLeft; // 0x120
	private float OpenedDuration; // 0x128
	private float m_CurrentExecuteStatusPoint; // 0x12C
	private Vector3 m_FlyStartPoint; // 0x130
	private Vector3 m_ControlPoint; // 0x13C
	private bool m_FlyComplete; // 0x148
	private CustomEventLobbyIconDesc m_LobbyIconDesc; // 0x150
	private uint m_BannerAnimKey; // 0x158
	private Transform BigEventTemplateBannerEffect; // 0x160
	private UILabel BigEventTemplateBannerLabel; // 0x168
	private UINetworkTexture BigEventTemplateBannerTexture; // 0x170
	private UISprite BigEventTemplateBannerSprite; // 0x178
	private Animation BigEventTemplateBannerAnimation; // 0x180
	private string BigEventTemplateBannerAnimIn; // 0x188
	private string BigEventTemplateBannerAnimOut; // 0x190

	// Properties
	public BigEventTemplateLobbyIconBannerStatus BannerStatus { get; set; }

	// Methods

	// RVA: 0x22C67D0 Offset: 0x22C67D0 VA: 0x22C67D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x22C687C Offset: 0x22C687C VA: 0x22C687C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22C6D20 Offset: 0x22C6D20 VA: 0x22C6D20 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x22C70D8 Offset: 0x22C70D8 VA: 0x22C70D8
	private void OnClickBtnBigEventTemplate() { }

	// RVA: 0x22C755C Offset: 0x22C755C VA: 0x22C755C
	protected bool IsDurningWarmupTime() { }

	// RVA: 0x22C75EC Offset: 0x22C75EC VA: 0x22C75EC
	private void InitBtnBigEventTemplateClickSound() { }

	// RVA: 0x22C76EC Offset: 0x22C76EC VA: 0x22C76EC
	public void UpdateBigEventTemplateEntrance(int entranceLocation) { }

	// RVA: 0x22C7FA0 Offset: 0x22C7FA0 VA: 0x22C7FA0
	public void RefreshTemplateBigEventEntranceDownloadState() { }

	// RVA: 0x22C8348 Offset: 0x22C8348 VA: 0x22C8348
	private void FixedUpdate() { }

	// RVA: 0x22C8634 Offset: 0x22C8634 VA: 0x22C8634
	private void LateUpdate() { }

	// RVA: 0x22C8A0C Offset: 0x22C8A0C VA: 0x22C8A0C
	public void ResetTipsContainer(bool isShow) { }

	// RVA: 0x22C8A94 Offset: 0x22C8A94 VA: 0x22C8A94
	public void ResetBigEventTemplateEntranceIntro() { }

	// RVA: 0x22C8D4C Offset: 0x22C8D4C VA: 0x22C8D4C
	public bool RefreshBigEventTemplateEntranceIntro() { }

	// RVA: 0x22C9144 Offset: 0x22C9144 VA: 0x22C9144
	public void SetTemplateUseType(EBigEventTemplateUseType useType) { }

	// RVA: 0x22C91AC Offset: 0x22C91AC VA: 0x22C91AC
	protected void OnSetImageTextureSuccess() { }

	[CompilerGenerated]
	// RVA: 0x22C9320 Offset: 0x22C9320 VA: 0x22C9320 Slot: 56
	public BigEventTemplateLobbyIconBannerStatus get_BannerStatus() { }

	[CompilerGenerated]
	// RVA: 0x22C9328 Offset: 0x22C9328 VA: 0x22C9328
	private void set_BannerStatus(BigEventTemplateLobbyIconBannerStatus value) { }

	// RVA: 0x22C9330 Offset: 0x22C9330 VA: 0x22C9330 Slot: 57
	public void PlayFlyEffect(CustomEventLobbyIconDesc desc, Vector3 position) { }

	// RVA: 0x22C6E7C Offset: 0x22C6E7C VA: 0x22C6E7C
	private void ClearBannerData() { }

	// RVA: 0x22C6B84 Offset: 0x22C6B84 VA: 0x22C6B84
	private void RefershBannerContainer() { }

	// RVA: 0x22C6C30 Offset: 0x22C6C30 VA: 0x22C6C30
	private void InitBanner() { }

	// RVA: 0x22C869C Offset: 0x22C869C VA: 0x22C869C
	private void ExecuteFlyStatus() { }

	// RVA: 0x22C9C38 Offset: 0x22C9C38 VA: 0x22C9C38
	private Vector3 GetPosByBezierCurve(float t, Vector3 endPoint) { }

	// RVA: 0x22C9A64 Offset: 0x22C9A64 VA: 0x22C9A64
	private void ExecuteBannerOpeningStatus() { }

	// RVA: 0x22C8970 Offset: 0x22C8970 VA: 0x22C8970
	private void ExecuteBannerOpenedStatus() { }

	// RVA: 0x22C9EAC Offset: 0x22C9EAC VA: 0x22C9EAC
	private void ExecuteBannerClosingStatus() { }

	// RVA: 0x22C9890 Offset: 0x22C9890 VA: 0x22C9890
	private GameObject CreateEffectGo(string res_id, Transform parent) { }

	// RVA: 0x22C9D48 Offset: 0x22C9D48 VA: 0x22C9D48
	private bool PlayAnim(Animation anim, string strAnim, out float length) { }

	// RVA: 0x22CA04C Offset: 0x22CA04C VA: 0x22CA04C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x22CA144 Offset: 0x22CA144 VA: 0x22CA144
	private void <UpdateBigEventTemplateEntrance>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x22CA230 Offset: 0x22CA230 VA: 0x22CA230
	private void <ExecuteBannerOpeningStatus>b__56_0() { }

	[CompilerGenerated]
	// RVA: 0x22CA240 Offset: 0x22CA240 VA: 0x22CA240
	private void <ExecuteBannerClosingStatus>b__58_0() { }

	// RVA: 0x22CA250 Offset: 0x22CA250 VA: 0x22CA250
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22CA258 Offset: 0x22CA258 VA: 0x22CA258
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EntranceLocation // TypeDefIndex: 17480
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2BigEventTemplateController.EntranceLocation None = 0;
	public const UILobbyV2BigEventTemplateController.EntranceLocation BigEvent = 1;
	public const UILobbyV2BigEventTemplateController.EntranceLocation RevBtn = 2;
}
