// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILeaderBoardTitleIconController : UIBaseController // TypeDefIndex: 22471
{

	// Fields
	private UILeaderBoardTitleIconView m_View; // 0xB0
	private GameObject m_VFX; // 0xB8
	private Dictionary<ResourceID, GameObject> m_VFXDict; // 0xC0
	private ELeaderBoardTitleIconType m_IconType; // 0xC8
	private bool m_IsVisible; // 0xCC
	private uint m_DelayCallID; // 0xD0
	private GameObject m_LeaderBoardTitleIconVFX; // 0xD8

	// Properties
	public bool IsIconVisible { get; }

	// Methods

	// RVA: 0x3B0ECFC Offset: 0x3B0ECFC VA: 0x3B0ECFC
	public bool get_IsIconVisible() { }

	// RVA: 0x3B0ED5C Offset: 0x3B0ED5C VA: 0x3B0ED5C Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3B0EDB8 Offset: 0x3B0EDB8 VA: 0x3B0EDB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B0EE64 Offset: 0x3B0EE64 VA: 0x3B0EE64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B0F000 Offset: 0x3B0F000 VA: 0x3B0F000 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B0F0B8 Offset: 0x3B0F0B8 VA: 0x3B0F0B8
	private void SetRankLabels(uint rank) { }

	// RVA: 0x3B0F1DC Offset: 0x3B0F1DC VA: 0x3B0F1DC
	private void SetVFX(ResourceID iconVfxRes) { }

	[IDTag(1)]
	// RVA: 0x3B0F464 Offset: 0x3B0F464 VA: 0x3B0F464
	public void SetData(uint rank, uint iconType, Vector3 scale, bool isPeakTitle = false) { }

	[IDTag(0)]
	// RVA: 0x3B0CAA8 Offset: 0x3B0CAA8 VA: 0x3B0CAA8
	public void SetData(uint rank, ResourceID iconRes, ResourceID iconVFXRes, Vector3 scale, Color iconLabelColor, Color iconShadowColor, bool isPeakTitle = false) { }

	// RVA: 0x3B0F830 Offset: 0x3B0F830 VA: 0x3B0F830
	public Vector2 GetIconSize() { }

	// RVA: 0x3B0F8EC Offset: 0x3B0F8EC VA: 0x3B0F8EC
	public void SetIconVisibility(bool isVisible) { }

	// RVA: 0x3B0E0E0 Offset: 0x3B0E0E0 VA: 0x3B0E0E0
	public void SetVFXVisibility(bool isVisible) { }

	// RVA: 0x3B0F9C8 Offset: 0x3B0F9C8 VA: 0x3B0F9C8
	public void SetIconDelayShow(float time) { }

	// RVA: 0x3B0FAF4 Offset: 0x3B0FAF4 VA: 0x3B0FAF4
	public void PlayIconEnterEffect() { }

	// RVA: 0x3B0FC54 Offset: 0x3B0FC54 VA: 0x3B0FC54
	public void SetScaleByTeamUpRecommendReason() { }

	// RVA: 0x3B0E9B8 Offset: 0x3B0E9B8 VA: 0x3B0E9B8
	public void SetView(UILeaderBoardTitleIconView view) { }

	// RVA: 0x3B0FCC8 Offset: 0x3B0FCC8 VA: 0x3B0FCC8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B0FD8C Offset: 0x3B0FD8C VA: 0x3B0FD8C
	private void <SetIconDelayShow>b__20_0() { }

	// RVA: 0x3B0FE1C Offset: 0x3B0FE1C VA: 0x3B0FE1C
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3B0FE98 Offset: 0x3B0FE98 VA: 0x3B0FE98
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B0FEA0 Offset: 0x3B0FEA0 VA: 0x3B0FEA0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
