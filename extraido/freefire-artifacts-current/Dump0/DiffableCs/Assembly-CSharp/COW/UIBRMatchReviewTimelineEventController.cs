// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewTimelineEventController : UIBaseController // TypeDefIndex: 16085
{

	// Fields
	private UIBRMatchReviewTimelineEventView m_View; // 0xB0
	private long m_TimeMs; // 0xB8
	private readonly List<UIWidget> m_DepthWidgets; // 0xC0
	private readonly List<int> m_OriginalDepths; // 0xC8
	public Action<long> OnMarkerClicked; // 0xD0
	private const float SELF_EVENT_SCALE = 1.2;
	private const string SpriteResKill = "UI_Review_icon_Event_Kill";
	private const string SpriteResDeath = "UI_Icon_Deathbox";
	private const string SpriteResRevive = "UI_Icon_BrReview_Resurrection";
	private const string SpriteResTeamWipeout = "UI_Icon_TeamWipeout";
	private const string SpriteResSpecialAirdrop = "UI_Icon_BrReview_Airdrop";
	private const string SpriteResSpecialVault = "UI_Icon_BrReview_Treasury";
	private const string SpriteResSpecialEnergyDevice = "UI_Icon_BrReview_Energydevice";
	private const string SpriteResSpecialActivity = "FF_Ui_Mission";
	private const string SpriteLowerAirline = "UI_Review_icon_Event01";
	private const string SpriteLowerZoneShrink = "UI_Review_icon_Event02";
	private const string SpriteResBooyah = "UI_Profile_Highlight_Booyah";

	// Methods

	// RVA: 0x1C20BA8 Offset: 0x1C20BA8 VA: 0x1C20BA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C20C54 Offset: 0x1C20C54 VA: 0x1C20C54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C211BC Offset: 0x1C211BC VA: 0x1C211BC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1C21218 Offset: 0x1C21218 VA: 0x1C21218 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C2140C Offset: 0x1C2140C VA: 0x1C2140C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C21468 Offset: 0x1C21468 VA: 0x1C21468 Slot: 55
	protected override void OnRecycleUIGameObject() { }

	// RVA: 0x1C1EDC8 Offset: 0x1C1EDC8 VA: 0x1C1EDC8
	public void SetUpperEvent(EJOOBILOJIF eventData, bool isSelfEvent, Color bubbleTint) { }

	// RVA: 0x1C1F018 Offset: 0x1C1F018 VA: 0x1C1F018
	public void SetLowerEvent(UIBRMatchReviewTimelineEventController.ETimelineMarkerType markerType, long timeMs) { }

	// RVA: 0x1C1EF88 Offset: 0x1C1EF88 VA: 0x1C1EF88
	public void SetPositionX(float localX) { }

	// RVA: 0x1C1F64C Offset: 0x1C1F64C VA: 0x1C1F64C
	public void SetDepthOffset(int offset) { }

	// RVA: 0x1C20EE4 Offset: 0x1C20EE4 VA: 0x1C20EE4
	private void CacheOriginalWidgetDepths() { }

	// RVA: 0x1C2128C Offset: 0x1C2128C VA: 0x1C2128C
	private void RestoreOriginalWidgetDepths() { }

	// RVA: 0x1C21AE8 Offset: 0x1C21AE8 VA: 0x1C21AE8
	private void OnButtonClicked() { }

	// RVA: 0x1C2167C Offset: 0x1C2167C VA: 0x1C2167C
	private static void ApplyUpperBubbleSprite(UISprite bubble, Color tint) { }

	// RVA: 0x1C21798 Offset: 0x1C21798 VA: 0x1C21798
	private void ApplyUpperMainIcon(UISprite target, EJOOBILOJIF eventData) { }

	// RVA: 0x1C21BF4 Offset: 0x1C21BF4 VA: 0x1C21BF4
	private static string GetSpecialEventSpriteName(FNPBLPHICIK subType) { }

	// RVA: 0x1C219FC Offset: 0x1C219FC VA: 0x1C219FC
	private void ApplyLowerMainIcon(UIBRMatchReviewTimelineEventController.ETimelineMarkerType markerType) { }

	// RVA: 0x1C21DF4 Offset: 0x1C21DF4 VA: 0x1C21DF4
	private static void ApplySprite(UISprite target, string spriteName, UIUtils.SpriteScaleType scaleType) { }

	// RVA: 0x1C21B60 Offset: 0x1C21B60 VA: 0x1C21B60
	private static void ClearSprite(UISprite target) { }

	// RVA: 0x1C214CC Offset: 0x1C214CC VA: 0x1C214CC
	private void RefreshKillMergeCountUI(EJOOBILOJIF eventData) { }

	// RVA: 0x1C21EB0 Offset: 0x1C21EB0 VA: 0x1C21EB0
	private static bool TryGetMergedKillCount(EJOOBILOJIF eventData, out int killCount) { }

	// RVA: 0x1C21FA8 Offset: 0x1C21FA8 VA: 0x1C21FA8
	public void .ctor() { }

	// RVA: 0x1C220B4 Offset: 0x1C220B4 VA: 0x1C220B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C220BC Offset: 0x1C220BC VA: 0x1C220BC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1C220C4 Offset: 0x1C220C4 VA: 0x1C220C4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C220CC Offset: 0x1C220CC VA: 0x1C220CC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1C220D4 Offset: 0x1C220D4 VA: 0x1C220D4
	public void <>iFixBaseProxy_OnRecycleUIGameObject() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETimelineMarkerType // TypeDefIndex: 16084
{

	// Fields
	public int value__; // 0x0
	public const UIBRMatchReviewTimelineEventController.ETimelineMarkerType Airline = 0;
	public const UIBRMatchReviewTimelineEventController.ETimelineMarkerType ZoneShrink = 1;
}
