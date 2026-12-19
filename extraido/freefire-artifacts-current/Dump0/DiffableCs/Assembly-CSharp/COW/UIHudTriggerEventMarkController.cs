// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTriggerEventMarkController : UIHudNameBaseController // TypeDefIndex: 22164
{

	// Fields
	private const int DEFAULT_ZOOM_SCALE = 34;
	private readonly Color COLOR_BG_RED; // 0x108
	private readonly Color COLOR_BG_YELLOW; // 0x118
	private readonly Color COLOR_BG_INDIA_RED; // 0x128
	private readonly Color COLOR_BG_GRAY; // 0x138
	private readonly Color COLOR_LABEL_RED; // 0x148
	private readonly Color COLOR_LABEL_WHITE; // 0x158
	private readonly Color COLOR_PROGRESS_WHITE_FORE; // 0x168
	private readonly Color COLOR_PROGRESS_WHITE_BACK; // 0x178
	private readonly Color COLOR_PROGRESS_RED_FORE; // 0x188
	private readonly Color COLOR_PROGRESS_RED_BACK; // 0x198
	private UIEventTriggerView m_View; // 0x1A8
	private Vector3 m_bindWorldPosition; // 0x1B0
	private HMGPJFPFGNN m_BindPlayerID; // 0x1C0
	private bool m_NeedShowDistance; // 0x1D8
	private bool m_NeedShowTime; // 0x1D9
	private uint m_CurrentDelegate; // 0x1DC
	private InGameTriggerMaskData m_showData; // 0x1E0
	private uint m_VFXDelayCall; // 0x1E8
	private bool m_NeedRecycle; // 0x1EC

	// Methods

	// RVA: 0x3971F00 Offset: 0x3971F00 VA: 0x3971F00
	public static ResourceID GetResourceID() { }

	// RVA: 0x3971FAC Offset: 0x3971FAC VA: 0x3971FAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x397220C Offset: 0x397220C VA: 0x397220C
	public void BindWorldPosition(Vector3 targetPosition) { }

	// RVA: 0x397229C Offset: 0x397229C VA: 0x397229C
	public void HideUIShowData() { }

	// RVA: 0x397269C Offset: 0x397269C VA: 0x397269C
	public void FlashUIShowData(bool isHelpResource = true) { }

	// RVA: 0x3972804 Offset: 0x3972804 VA: 0x3972804
	public void SetUIShowData(HMGPJFPFGNN pID, InGameTriggerMaskData data, bool needRecycle) { }

	// RVA: 0x3972C30 Offset: 0x3972C30 VA: 0x3972C30
	private Color GetColorByMarkType(JLDDDFKFKFD markType) { }

	// RVA: 0x39722F4 Offset: 0x39722F4 VA: 0x39722F4
	private void ResetUI() { }

	// RVA: 0x3973104 Offset: 0x3973104 VA: 0x3973104
	public void SetShowDistance(bool enable) { }

	// RVA: 0x3972D74 Offset: 0x3972D74 VA: 0x3972D74
	public void SetShowTime(bool enable) { }

	// RVA: 0x397318C Offset: 0x397318C VA: 0x397318C
	public void UpdateTimeLabel(string val) { }

	// RVA: 0x3973238 Offset: 0x3973238 VA: 0x3973238
	public BIFGGDCGIEN GetMarkType() { }

	// RVA: 0x3973298 Offset: 0x3973298 VA: 0x3973298 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x397339C Offset: 0x397339C VA: 0x397339C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x397350C Offset: 0x397350C VA: 0x397350C
	private void SetDistance(int distance) { }

	// RVA: 0x3973610 Offset: 0x3973610 VA: 0x3973610
	private void RefreshDistanceToLocalPlayer() { }

	// RVA: 0x3973880 Offset: 0x3973880 VA: 0x3973880 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x39739B4 Offset: 0x39739B4 VA: 0x39739B4 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x3973A28 Offset: 0x3973A28 VA: 0x3973A28
	private void RefreshProgress() { }

	// RVA: 0x3973AFC Offset: 0x3973AFC VA: 0x3973AFC
	private void RefreshProgress_KnockDown() { }

	// RVA: 0x3973CF4 Offset: 0x3973CF4 VA: 0x3973CF4
	private void RefreshProgress_BeingRescured() { }

	// RVA: 0x3972DFC Offset: 0x3972DFC VA: 0x3972DFC
	private void SetProgressColorType(uint progressColor) { }

	// RVA: 0x3974130 Offset: 0x3974130 VA: 0x3974130
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39742B4 Offset: 0x39742B4 VA: 0x39742B4
	private void <FlashUIShowData>b__25_0() { }

	// RVA: 0x3974310 Offset: 0x3974310 VA: 0x3974310
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3974318 Offset: 0x3974318 VA: 0x3974318
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x3974320 Offset: 0x3974320 VA: 0x3974320
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x3974328 Offset: 0x3974328 VA: 0x3974328
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3974330 Offset: 0x3974330 VA: 0x3974330
	public void <>iFixBaseProxy_LateUpdate() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EProgressColor // TypeDefIndex: 22163
{

	// Fields
	public int value__; // 0x0
	public const UIHudTriggerEventMarkController.EProgressColor Red = 0;
	public const UIHudTriggerEventMarkController.EProgressColor White = 1;
}
