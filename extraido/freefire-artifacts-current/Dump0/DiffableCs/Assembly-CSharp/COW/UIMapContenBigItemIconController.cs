// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIMapContenBigItemIconController : UIBaseController // TypeDefIndex: 22700
{

	// Fields
	private UIMapContenBigItemIcon_2NBGPView m_View; // 0xB0
	private float m_FillAmount; // 0xB8
	private float MAXPROCESS; // 0xBC
	private uint m_UniqueID; // 0xC0
	private InteractiveState m_CurrentState; // 0xC4
	private uint m_BigItemType; // 0xC8
	private MFFOFAGPKNP m_BigItemState; // 0xCC
	private Vector3 m_CacheWorldPos; // 0xD0
	private int m_Time; // 0xDC
	private MutableString m_TextBuilder; // 0xE0
	private uint m_DelayID; // 0xE8
	private float m_DisplayTime; // 0xEC
	public static GEventBigItemIcon BigItemMapIconEvent; // 0x0

	// Methods

	// RVA: 0x3C1CAC8 Offset: 0x3C1CAC8 VA: 0x3C1CAC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C1CB74 Offset: 0x3C1CB74 VA: 0x3C1CB74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C1CEB8 Offset: 0x3C1CEB8 VA: 0x3C1CEB8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3C1CDC0 Offset: 0x3C1CDC0 VA: 0x3C1CDC0
	private void ResetData() { }

	// RVA: 0x3C1CF24 Offset: 0x3C1CF24 VA: 0x3C1CF24
	public void SetViewData(uint uniqueID, uint bigItemType, MFFOFAGPKNP bigItemState, Vector3 worldPos, float displayTime = 5) { }

	// RVA: 0x3C1D184 Offset: 0x3C1D184 VA: 0x3C1D184
	private void OnEnterInteract(GEvent param) { }

	// RVA: 0x3C1D27C Offset: 0x3C1D27C VA: 0x3C1D27C
	public void SetState(InteractiveState state) { }

	// RVA: 0x3C1D2DC Offset: 0x3C1D2DC VA: 0x3C1D2DC
	private void ShowIcon(string spriteName) { }

	// RVA: 0x3C1D4E0 Offset: 0x3C1D4E0 VA: 0x3C1D4E0
	public void SetTime(int time) { }

	// RVA: 0x3C1D56C Offset: 0x3C1D56C VA: 0x3C1D56C
	private void SetGameObjectVisibleByState() { }

	// RVA: 0x3C1D0D0 Offset: 0x3C1D0D0 VA: 0x3C1D0D0
	private void SwitchIcon() { }

	// RVA: 0x3C1CFF4 Offset: 0x3C1CFF4 VA: 0x3C1CFF4
	private void ShowView() { }

	// RVA: 0x3C1D684 Offset: 0x3C1D684 VA: 0x3C1D684
	public uint GetBigItemUniqueID() { }

	// RVA: 0x3C1D6DC Offset: 0x3C1D6DC VA: 0x3C1D6DC
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x3C1D818 Offset: 0x3C1D818 VA: 0x3C1D818
	public void SyncPosition(Vector3 vector3) { }

	// RVA: 0x3C1DA90 Offset: 0x3C1DA90 VA: 0x3C1DA90
	private void HideGameObject() { }

	// RVA: 0x3C1DB04 Offset: 0x3C1DB04 VA: 0x3C1DB04
	public void .ctor() { }

	// RVA: 0x3C1DB98 Offset: 0x3C1DB98 VA: 0x3C1DB98
	private static void .cctor() { }

	// RVA: 0x3C1DC20 Offset: 0x3C1DC20 VA: 0x3C1DC20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C1DC28 Offset: 0x3C1DC28 VA: 0x3C1DC28
	public void <>iFixBaseProxy_OnUIClose() { }
}
