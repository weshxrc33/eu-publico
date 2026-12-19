// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBloodmoon_GP_MapIconController : UIBaseController // TypeDefIndex: 21152
{

	// Fields
	private const float BaseCircleDiameter = 100;
	private UIHudBloodmoon_GP_MapIconView m_View; // 0xB0
	private float m_CooldownEndServerTimeSec; // 0xB8
	private int m_LastCooldownSeconds; // 0xBC
	private bool m_IsCooldown; // 0xC0
	private bool m_IsTaskAccepted; // 0xC1
	private float m_CircleGeoScale; // 0xC4
	private Vector3 m_MapIconScale; // 0xC8

	// Methods

	// RVA: 0x3412C50 Offset: 0x3412C50 VA: 0x3412C50
	public static ResourceID GetResourceID() { }

	// RVA: 0x3412D04 Offset: 0x3412D04 VA: 0x3412D04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3412EA0 Offset: 0x3412EA0 VA: 0x3412EA0
	public void SetRangeRadius(float radius) { }

	// RVA: 0x3412FE4 Offset: 0x3412FE4 VA: 0x3412FE4
	public void SetCooldown(float remainingSeconds) { }

	// RVA: 0x3413250 Offset: 0x3413250 VA: 0x3413250
	public void SetTaskAccepted(bool isTaskAccepted) { }

	// RVA: 0x3413450 Offset: 0x3413450 VA: 0x3413450
	private void Update() { }

	// RVA: 0x34134CC Offset: 0x34134CC VA: 0x34134CC
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x3413624 Offset: 0x3413624 VA: 0x3413624
	public void UpdateBloodmoonGPIconRotation(Quaternion rotation) { }

	// RVA: 0x34137F0 Offset: 0x34137F0 VA: 0x34137F0
	public void UpdateBloodmoonGPIconScale(Vector3 mapIconScale) { }

	// RVA: 0x3412F20 Offset: 0x3412F20 VA: 0x3412F20
	private void ApplyCircleContainerScale() { }

	// RVA: 0x34138A4 Offset: 0x34138A4 VA: 0x34138A4
	public float GetCenterIconHalfExtent() { }

	// RVA: 0x3413990 Offset: 0x3413990 VA: 0x3413990
	private UISprite GetActiveCenterIconSprite() { }

	// RVA: 0x34130B4 Offset: 0x34130B4 VA: 0x34130B4
	private void RefreshCooldown(bool force) { }

	// RVA: 0x34132CC Offset: 0x34132CC VA: 0x34132CC
	private void RefreshIconState() { }

	// RVA: 0x3413D10 Offset: 0x3413D10 VA: 0x3413D10
	private static string FormatCooldown(int totalSeconds) { }

	// RVA: 0x3413E14 Offset: 0x3413E14 VA: 0x3413E14
	public void .ctor() { }

	// RVA: 0x3413EE0 Offset: 0x3413EE0 VA: 0x3413EE0
	public void <>iFixBaseProxy_OnUIInit() { }
}
