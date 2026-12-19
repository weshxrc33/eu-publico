// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSFRoleplayNotebookMapItemController : UIBaseController // TypeDefIndex: 19146
{

	// Fields
	private UIHudSFRoleplayNotebookMapItemView m_View; // 0xB0
	private DJPPHMNBDGN m_LevelObjectType; // 0xB8
	private uint m_LevelObjectID; // 0xBC
	private bool m_InCD; // 0xC0
	private float m_CDEndTime; // 0xC4
	private MutableString m_CountStr; // 0xC8
	private int m_CurrentCountDown; // 0xD0

	// Methods

	// RVA: 0x2A585AC Offset: 0x2A585AC VA: 0x2A585AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A58660 Offset: 0x2A58660 VA: 0x2A58660 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A588C0 Offset: 0x2A588C0 VA: 0x2A588C0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A58938 Offset: 0x2A58938 VA: 0x2A58938
	private void Update() { }

	// RVA: 0x2A58D30 Offset: 0x2A58D30 VA: 0x2A58D30 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2A590E0 Offset: 0x2A590E0 VA: 0x2A590E0
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x2A58DC8 Offset: 0x2A58DC8 VA: 0x2A58DC8
	public void RefreshView() { }

	// RVA: 0x2A59174 Offset: 0x2A59174 VA: 0x2A59174
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x2A592CC Offset: 0x2A592CC VA: 0x2A592CC
	public void InitLevelObjectInfo(DJPPHMNBDGN levelObjectType, uint levelObjectID) { }

	// RVA: 0x2A59348 Offset: 0x2A59348 VA: 0x2A59348
	public uint GetLevelObjectID() { }

	// RVA: 0x2A593A0 Offset: 0x2A593A0 VA: 0x2A593A0
	public DJPPHMNBDGN GetLevelObjectType() { }

	// RVA: 0x2A593F8 Offset: 0x2A593F8 VA: 0x2A593F8
	public void .ctor() { }

	// RVA: 0x2A59480 Offset: 0x2A59480 VA: 0x2A59480
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A59488 Offset: 0x2A59488 VA: 0x2A59488
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2A59490 Offset: 0x2A59490 VA: 0x2A59490
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
