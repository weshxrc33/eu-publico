// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTaskNameIconController : UIHudNameBaseController // TypeDefIndex: 24027
{

	// Fields
	private UIHudTaskNameIconView m_View; // 0x108
	private LevelTaskZone bindedLevelObject; // 0x110
	private bool m_onlyEmergency; // 0x118
	private bool m_isEmergency; // 0x119
	private TutorialEventEnum m_CurTutType; // 0x11C

	// Properties
	public LevelTaskZone BindedLevelObject { get; }
	public bool IsEmergency { get; }
	private bool IsInTutorial { get; }

	// Methods

	// RVA: 0x423AEC0 Offset: 0x423AEC0 VA: 0x423AEC0
	public LevelTaskZone get_BindedLevelObject() { }

	// RVA: 0x423AF20 Offset: 0x423AF20 VA: 0x423AF20
	public bool get_IsEmergency() { }

	// RVA: 0x423AF80 Offset: 0x423AF80 VA: 0x423AF80
	public static ResourceID GetResourceID() { }

	// RVA: 0x423B02C Offset: 0x423B02C VA: 0x423B02C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x423B260 Offset: 0x423B260 VA: 0x423B260 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x423B380 Offset: 0x423B380 VA: 0x423B380
	public void BindLevelObject(LevelTaskZone obj) { }

	// RVA: 0x423B3E8 Offset: 0x423B3E8 VA: 0x423B3E8
	public void ClearBind() { }

	// RVA: 0x423B56C Offset: 0x423B56C VA: 0x423B56C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x423B690 Offset: 0x423B690 VA: 0x423B690 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x423B6F0 Offset: 0x423B6F0 VA: 0x423B6F0
	public void SetEmergency(bool isEmergency) { }

	// RVA: 0x423B754 Offset: 0x423B754 VA: 0x423B754
	private void RefreshIconVisibility() { }

	// RVA: 0x423B860 Offset: 0x423B860 VA: 0x423B860
	private void OnRefreshIcon(bool onlyEmergency) { }

	// RVA: 0x423B8CC Offset: 0x423B8CC VA: 0x423B8CC Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x423B4A4 Offset: 0x423B4A4 VA: 0x423B4A4
	private bool get_IsInTutorial() { }

	// RVA: 0x423BA0C Offset: 0x423BA0C VA: 0x423BA0C
	public void ShowTutorial(bool isWolf) { }

	// RVA: 0x423BB58 Offset: 0x423BB58 VA: 0x423BB58
	public void .ctor() { }

	// RVA: 0x423BB60 Offset: 0x423BB60 VA: 0x423BB60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x423BB68 Offset: 0x423BB68 VA: 0x423BB68
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x423BB70 Offset: 0x423BB70 VA: 0x423BB70
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x423BB78 Offset: 0x423BB78 VA: 0x423BB78
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x423BB80 Offset: 0x423BB80 VA: 0x423BB80
	public void <>iFixBaseProxy_UpdateNamePosition() { }
}
