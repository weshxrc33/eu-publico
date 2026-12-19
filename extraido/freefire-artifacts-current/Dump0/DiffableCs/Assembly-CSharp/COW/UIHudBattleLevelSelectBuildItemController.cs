// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBattleLevelSelectBuildItemController : UIBaseController // TypeDefIndex: 16241
{

	// Fields
	private const string m_InAnimName = "UIFX_BattleLevel_SelectBuildItemIn";
	private const string m_ExpandAnimName = "UIFX_BattleLevel_SelectBuildItemExpand";
	private const string m_StyleBgInAnimName = "UIFX_BattleLevel_SelectBuildItemBGIn";
	private bool m_IsLocalSelected; // 0xAA
	private Animation m_StyleBgAnim; // 0xB0
	private BattleLevelSelectBuildItemBgStyle m_StyleBgAnimHelper; // 0xB8
	private BJEJIPHIAKJ m_BattleLevelModule; // 0xC0
	private UIHudBattleLevelSelectBuildItemView m_View; // 0xC8
	private readonly List<GameObject> m_Clone3PIcon; // 0xD0
	[CompilerGenerated]
	private byte <BuildID>k__BackingField; // 0xD8

	// Properties
	public byte BuildID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1C9756C Offset: 0x1C9756C VA: 0x1C9756C
	public byte get_BuildID() { }

	[CompilerGenerated]
	// RVA: 0x1C97574 Offset: 0x1C97574 VA: 0x1C97574
	private void set_BuildID(byte value) { }

	// RVA: 0x1C9757C Offset: 0x1C9757C VA: 0x1C9757C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C97620 Offset: 0x1C97620 VA: 0x1C97620 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C97CA0 Offset: 0x1C97CA0 VA: 0x1C97CA0
	private void AddEventDelegates() { }

	// RVA: 0x1C97880 Offset: 0x1C97880 VA: 0x1C97880
	private void SetupDefaultState() { }

	// RVA: 0x1C97D9C Offset: 0x1C97D9C VA: 0x1C97D9C
	private void SetupBriefAbilities(BattleLevelBuildConfigData battleLevelBuildConfigData) { }

	// RVA: 0x1C98008 Offset: 0x1C98008 VA: 0x1C98008
	private void SetupDetailedAbilities(BattleLevelBuildConfigData battleLevelBuildConfigData) { }

	// RVA: 0x1C984EC Offset: 0x1C984EC VA: 0x1C984EC
	private void RefreshLocalSelected(bool selected, bool animated, bool force) { }

	// RVA: 0x1C98B1C Offset: 0x1C98B1C VA: 0x1C98B1C
	private void RefreshOtherSelected(int selectCount) { }

	// RVA: 0x1C97B10 Offset: 0x1C97B10 VA: 0x1C97B10
	private void CheckCenterAnimAdjustLayer() { }

	// RVA: 0x1C98E64 Offset: 0x1C98E64 VA: 0x1C98E64
	private void CheckBgStyleAnimAdjustLayer() { }

	// RVA: 0x1C99074 Offset: 0x1C99074 VA: 0x1C99074
	private void PlayInAnim() { }

	// RVA: 0x1C99108 Offset: 0x1C99108 VA: 0x1C99108
	private void PlayStyleBgInAnim() { }

	// RVA: 0x1C98688 Offset: 0x1C98688 VA: 0x1C98688
	private void PlayRefreshAbilitiesAnim(bool selected) { }

	// RVA: 0x1C987D0 Offset: 0x1C987D0 VA: 0x1C987D0
	private void PlayStyleBgRefreshAbilitiesAnim(bool selected) { }

	// RVA: 0x1C988B8 Offset: 0x1C988B8 VA: 0x1C988B8
	private void SampleRefreshAbilitiesAnimLastFrame(bool selected) { }

	// RVA: 0x1C98A00 Offset: 0x1C98A00 VA: 0x1C98A00
	private void SampleStyleBgRefreshAbilitiesAnimLastFrame(bool selected) { }

	// RVA: 0x1C991F0 Offset: 0x1C991F0 VA: 0x1C991F0
	private void OnSelectBtnClick() { }

	// RVA: 0x1C99318 Offset: 0x1C99318 VA: 0x1C99318
	public void SetViewData(byte buildID, bool localSelected, int otherPlayerSelectCount) { }

	// RVA: 0x1C99904 Offset: 0x1C99904 VA: 0x1C99904
	public void SetLocalSelected(bool selected) { }

	// RVA: 0x1C9998C Offset: 0x1C9998C VA: 0x1C9998C
	public void SetOtherSelected(int selectCount) { }

	// RVA: 0x1C99A2C Offset: 0x1C99A2C VA: 0x1C99A2C
	public void .ctor() { }

	// RVA: 0x1C99AE4 Offset: 0x1C99AE4 VA: 0x1C99AE4
	public void <>iFixBaseProxy_OnUIInit() { }
}
