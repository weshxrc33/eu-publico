// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLvObjInteractAreaInfo : UIBaseController // TypeDefIndex: 21631
{

	// Fields
	private const uint VISIBILITY_STATE_DETECTIVE_SCAN_WARNING = 67108864;
	private UIHudLvObjInteractAreaInfoView m_View; // 0xB0
	private float m_FillAmount; // 0xB8
	private uint m_BindId; // 0xBC
	private float m_ProcessMax; // 0xC0
	private InteractiveState m_CurrentState; // 0xC4
	private int m_CurrentStep; // 0xC8
	private Vector3 m_InitPos; // 0xCC
	private bool m_Conflict; // 0xD8
	private List<GameObject> m_IconList; // 0xE0
	private bool m_PlayerIn; // 0xE8

	// Methods

	// RVA: 0x36D7898 Offset: 0x36D7898 VA: 0x36D7898
	public static ResourceID GetResourceID() { }

	// RVA: 0x36D7944 Offset: 0x36D7944 VA: 0x36D7944 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36D7D9C Offset: 0x36D7D9C VA: 0x36D7D9C
	private void BindOptionalBundleSprites() { }

	// RVA: 0x36D80B4 Offset: 0x36D80B4 VA: 0x36D80B4
	private void OnDetectiveScanWarningStateChanged(bool showing) { }

	// RVA: 0x36D822C Offset: 0x36D822C VA: 0x36D822C
	private void OnConflictUIHUD(bool otherShow) { }

	// RVA: 0x36D8160 Offset: 0x36D8160 VA: 0x36D8160
	private void ChangePos() { }

	// RVA: 0x36D82C4 Offset: 0x36D82C4 VA: 0x36D82C4
	private void OnTimeChanged(GEvent param) { }

	// RVA: 0x36D83D8 Offset: 0x36D83D8 VA: 0x36D83D8
	private void SetTime(int time, int[] interactTimes) { }

	// RVA: 0x36D8660 Offset: 0x36D8660 VA: 0x36D8660
	private void OnStateChanged(GEvent param) { }

	// RVA: 0x36D8814 Offset: 0x36D8814 VA: 0x36D8814
	private void SetIcon(int bigItemType) { }

	// RVA: 0x36D8A40 Offset: 0x36D8A40 VA: 0x36D8A40
	private void OnVisibleChanged(GEvent param) { }

	// RVA: 0x36D8E9C Offset: 0x36D8E9C VA: 0x36D8E9C
	private void SetIcons(int[] interactTimes) { }

	// RVA: 0x36D8040 Offset: 0x36D8040 VA: 0x36D8040
	private void RetsetProcess() { }

	// RVA: 0x36D8544 Offset: 0x36D8544 VA: 0x36D8544
	private void UpdateTeamInfo(float fillAmount) { }

	// RVA: 0x36D92D0 Offset: 0x36D92D0 VA: 0x36D92D0
	private void OnPlayerCountChanged(uint id, int value) { }

	// RVA: 0x36D936C Offset: 0x36D936C VA: 0x36D936C
	private void OnPlayerActiveChanged(uint id, bool flag1) { }

	// RVA: 0x36D87B4 Offset: 0x36D87B4 VA: 0x36D87B4
	private bool CanShowTeamInfo() { }

	// RVA: 0x36D8D08 Offset: 0x36D8D08 VA: 0x36D8D08
	private void PlayerCountChange(int value) { }

	// RVA: 0x36D945C Offset: 0x36D945C VA: 0x36D945C
	public void .ctor() { }

	// RVA: 0x36D951C Offset: 0x36D951C VA: 0x36D951C
	public void <>iFixBaseProxy_OnUIInit() { }
}
