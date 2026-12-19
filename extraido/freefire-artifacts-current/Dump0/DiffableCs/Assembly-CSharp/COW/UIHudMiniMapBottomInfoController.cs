// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMiniMapBottomInfoController : UIBaseController // TypeDefIndex: 21694
{

	// Fields
	private UIHudMiniMapBottomInfoView m_View; // 0xB0
	private MiniMapBottomInfoEvent m_Data; // 0xB8
	private MutableString m_CountdownStr; // 0xC0
	private bool m_HasTimeWarning; // 0xC8
	private uint m_VfxHolderID; // 0xCC
	private ResourceID m_CurrentVfxRes; // 0xD0
	private UIHudMiniMapBottomInfoUIFXStateSwitch m_WarningStateSwitcher; // 0xD8
	private uint m_IconLoadTicket; // 0xE0
	private Vector2Int m_DefaultStyleIconSize; // 0xE4
	private Vector2Int m_SafeZoneStyleIconSize; // 0xEC
	private int m_SafeZoneProgressGradientMaxWidth; // 0xF4
	private float m_TickCount; // 0xF8
	private const float TICK_INTERVAL = 0.1;
	private int m_RemainSecond; // 0xFC

	// Properties
	private bool UseSafeZoneStyle { get; }
	private UILabel Countdown { get; }
	private UILabel Info { get; }
	private UISprite Icon { get; }
	private UIProgressBar Progress { get; }

	// Methods

	// RVA: 0x3711E18 Offset: 0x3711E18 VA: 0x3711E18
	private bool get_UseSafeZoneStyle() { }

	// RVA: 0x3711E88 Offset: 0x3711E88 VA: 0x3711E88
	private UILabel get_Countdown() { }

	// RVA: 0x3711F54 Offset: 0x3711F54 VA: 0x3711F54
	private UILabel get_Info() { }

	// RVA: 0x3712020 Offset: 0x3712020 VA: 0x3712020
	private UISprite get_Icon() { }

	// RVA: 0x37120EC Offset: 0x37120EC VA: 0x37120EC
	private UIProgressBar get_Progress() { }

	// RVA: 0x37121B8 Offset: 0x37121B8 VA: 0x37121B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x371226C Offset: 0x371226C VA: 0x371226C Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x37122CC Offset: 0x37122CC VA: 0x37122CC
	public static bool DontDestroy() { }

	// RVA: 0x3712318 Offset: 0x3712318 VA: 0x3712318 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3712494 Offset: 0x3712494 VA: 0x3712494 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x37125B8 Offset: 0x37125B8 VA: 0x37125B8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x37128EC Offset: 0x37128EC VA: 0x37128EC
	private void SetUIData(GEvent data) { }

	// RVA: 0x3712754 Offset: 0x3712754 VA: 0x3712754
	private static void RestoreIconSize(UISprite icon, Vector2Int size) { }

	// RVA: 0x37126AC Offset: 0x37126AC VA: 0x37126AC
	private void CancelIconLoad() { }

	// RVA: 0x37140E4 Offset: 0x37140E4 VA: 0x37140E4
	private void Update() { }

	// RVA: 0x3714238 Offset: 0x3714238 VA: 0x3714238
	private void UpdateCountDown(float remainSecond) { }

	// RVA: 0x3713970 Offset: 0x3713970 VA: 0x3713970
	private void ShowRemainSecond(int remainSecond) { }

	// RVA: 0x3713E00 Offset: 0x3713E00 VA: 0x3713E00
	private void RefreshUIFX() { }

	// RVA: 0x371445C Offset: 0x371445C VA: 0x371445C
	private void OnVfxAttached(uint uniqueID, ResourceID resID, GameObject instance) { }

	// RVA: 0x371436C Offset: 0x371436C VA: 0x371436C
	private void SetWarningState(bool isRed) { }

	// RVA: 0x371318C Offset: 0x371318C VA: 0x371318C
	private void ApplyProgressColor(Color color1, Color color2, Nullable<Color> frontColor) { }

	// RVA: 0x3713580 Offset: 0x3713580 VA: 0x3713580
	private void UpdateProgress() { }

	// RVA: 0x37127F0 Offset: 0x37127F0 VA: 0x37127F0
	private void ReleaseUIFX() { }

	// RVA: 0x37146F8 Offset: 0x37146F8 VA: 0x37146F8
	private float DefaultGetProgress() { }

	// RVA: 0x37147C0 Offset: 0x37147C0 VA: 0x37147C0
	public void .ctor() { }

	// RVA: 0x371489C Offset: 0x371489C VA: 0x371489C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x37148A4 Offset: 0x37148A4 VA: 0x37148A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37148AC Offset: 0x37148AC VA: 0x37148AC
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x37148B4 Offset: 0x37148B4 VA: 0x37148B4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 21693
{

	// Fields
	public UIHudMiniMapBottomInfoController <>4__this; // 0x10
	public bool useSafeZoneStyle; // 0x18
	public MiniMapBottomInfoEvent currentData; // 0x20

	// Methods

	// RVA: 0x3713184 Offset: 0x3713184 VA: 0x3713184
	public void .ctor() { }

	// RVA: 0x37148BC Offset: 0x37148BC VA: 0x37148BC
	internal void <SetUIData>b__0() { }
}
