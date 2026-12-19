// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBuffTemplateController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21197
{

	// Fields
	private UIHudBuffTemplateView m_View; // 0xB0
	public BountyPickupStatus BountyStatus; // 0xB8
	private float m_TotalLife; // 0xBC
	private float m_CurrentLife; // 0xC0
	private FNBMPIOFBIP m_BuffEffect; // 0xC4
	[CompilerGenerated]
	private HLLNCFBFMKG <BuffBevTypeID>k__BackingField; // 0xC8
	public ulong BuffHUDDataUID; // 0xD0
	public uint BuffECADataID; // 0xD8
	private bool m_IsShowingNextNum; // 0xDC
	private VisualInstanceHolder m_VfxHolder; // 0xE0
	private bool m_GunBuffValue; // 0xE8
	private bool m_IsLeftGunBuff; // 0xE9

	// Properties
	public HLLNCFBFMKG BuffBevTypeID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3456CB8 Offset: 0x3456CB8 VA: 0x3456CB8
	public HLLNCFBFMKG get_BuffBevTypeID() { }

	[CompilerGenerated]
	// RVA: 0x3456CC0 Offset: 0x3456CC0 VA: 0x3456CC0
	public void set_BuffBevTypeID(HLLNCFBFMKG value) { }

	// RVA: 0x3456CC8 Offset: 0x3456CC8 VA: 0x3456CC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3456D74 Offset: 0x3456D74 VA: 0x3456D74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34571E4 Offset: 0x34571E4 VA: 0x34571E4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x345724C Offset: 0x345724C VA: 0x345724C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x34573B4 Offset: 0x34573B4 VA: 0x34573B4
	private void OnShowCustomVFX(uint id, uint id1) { }

	// RVA: 0x3457674 Offset: 0x3457674 VA: 0x3457674
	private void OnShowCustomVFXByUID(GEvent gEvent) { }

	// RVA: 0x3457758 Offset: 0x3457758 VA: 0x3457758
	public void ShowCustomVFXByHUDUID(GNHIAAEGGMD hudVFXData, bool isForce) { }

	// RVA: 0x34579E0 Offset: 0x34579E0 VA: 0x34579E0
	private void HideShowCustomVFXByHUDUID() { }

	// RVA: 0x3457A64 Offset: 0x3457A64 VA: 0x3457A64 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3457AC8 Offset: 0x3457AC8 VA: 0x3457AC8
	public void SetUIData(EKPHLHBPONG bevData) { }

	// RVA: 0x3457FDC Offset: 0x3457FDC VA: 0x3457FDC
	public void SetUIDataFromBuffHUDData(PIPCPNCPOKF hudData, ALDENEKEKBP updateInfo) { }

	// RVA: 0x34585A8 Offset: 0x34585A8 VA: 0x34585A8
	public void UpdateChildCount(List<PIPCPNCPOKF> childBuffHudData) { }

	// RVA: 0x34584A8 Offset: 0x34584A8 VA: 0x34584A8
	public void UpdateLayers(uint level) { }

	// RVA: 0x34587CC Offset: 0x34587CC VA: 0x34587CC
	public void UpdateLifeTime(float life) { }

	// RVA: 0x345874C Offset: 0x345874C VA: 0x345874C
	public void UpdateCDTime(float leftTime, float durationTime = 0) { }

	// RVA: 0x3458A88 Offset: 0x3458A88 VA: 0x3458A88
	public void SetTipsEffect(bool active) { }

	// RVA: 0x34586E4 Offset: 0x34586E4 VA: 0x34586E4
	public void SetBuffEffect(FNBMPIOFBIP buffEffectDurationType) { }

	// RVA: 0x3458B4C Offset: 0x3458B4C VA: 0x3458B4C
	public void HideReset() { }

	// RVA: 0x3458BC8 Offset: 0x3458BC8 VA: 0x3458BC8
	public bool IsBuffShow() { }

	// RVA: 0x3458C30 Offset: 0x3458C30 VA: 0x3458C30
	public void PlayBuffEffectOnce() { }

	// RVA: 0x3458844 Offset: 0x3458844 VA: 0x3458844
	private void UpdateCDProgress() { }

	// RVA: 0x3458D34 Offset: 0x3458D34 VA: 0x3458D34
	private void Update() { }

	// RVA: 0x3458DD8 Offset: 0x3458DD8 VA: 0x3458DD8
	private void OnPress(GameObject ob) { }

	// RVA: 0x3458EE4 Offset: 0x3458EE4 VA: 0x3458EE4
	public void SetGunBuff(bool gunBuff, bool isLeftGunBuff) { }

	// RVA: 0x3459060 Offset: 0x3459060 VA: 0x3459060
	private void OnShowEnergyStoneBuffTutorial() { }

	// RVA: 0x345915C Offset: 0x345915C VA: 0x345915C
	private void OnShowMatchStartBuffTutorial() { }

	// RVA: 0x3457D44 Offset: 0x3457D44 VA: 0x3457D44
	public void SetNextNum(int num) { }

	// RVA: 0x3459340 Offset: 0x3459340 VA: 0x3459340
	public void .ctor() { }

	// RVA: 0x34593D8 Offset: 0x34593D8 VA: 0x34593D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34593E0 Offset: 0x34593E0 VA: 0x34593E0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
