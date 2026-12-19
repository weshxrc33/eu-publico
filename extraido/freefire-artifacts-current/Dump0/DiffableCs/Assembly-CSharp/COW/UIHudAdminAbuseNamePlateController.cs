// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseNamePlateController : UIHudNameBaseController // TypeDefIndex: 15790
{

	// Fields
	private static readonly Vector3 NAME_PLATE_LOCAL_OFFSET; // 0x0
	private const float DEFAULT_ADMIN_PLAYER_NAME_PLATE_DISTANCE = 20;
	private const string MAX_HUD_NAME_DISTANCE_KEY = "MaxHudNameDistance";
	private UIHudAdminAbuseNamePlateView m_View; // 0x108
	private Transform m_Target; // 0x110
	private UIHudAdminAbuseNamePlateController.ENamePlateTargetType m_TargetType; // 0x118
	private HMGPJFPFGNN m_BoundPlayerID; // 0x120
	private Player m_BoundPlayer; // 0x138
	private float m_MaxHudNameDistance; // 0x140
	private bool m_NamePlateVisible; // 0x144
	private bool m_AdminNamePlateAllowed; // 0x145

	// Methods

	// RVA: 0x1ADCFC0 Offset: 0x1ADCFC0 VA: 0x1ADCFC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1ADD06C Offset: 0x1ADD06C VA: 0x1ADD06C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1ADD20C Offset: 0x1ADD20C VA: 0x1ADD20C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1ADD2E8 Offset: 0x1ADD2E8 VA: 0x1ADD2E8
	private void RefreshAdminNamePlateAllowed() { }

	// RVA: 0x1ADD390 Offset: 0x1ADD390 VA: 0x1ADD390 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1ADD458 Offset: 0x1ADD458 VA: 0x1ADD458 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x1ADD528 Offset: 0x1ADD528 VA: 0x1ADD528 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x1ADD5A0 Offset: 0x1ADD5A0 VA: 0x1ADD5A0 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x1ADD600 Offset: 0x1ADD600 VA: 0x1ADD600 Slot: 62
	protected override void OnDistanceChanged(float distance) { }

	// RVA: 0x1ADD69C Offset: 0x1ADD69C VA: 0x1ADD69C
	private void SetNamePlateVisible(bool visible) { }

	// RVA: 0x1ADD778 Offset: 0x1ADD778 VA: 0x1ADD778
	public void BindAdminAvatar(Transform target, string nickName) { }

	// RVA: 0x1ADD8A4 Offset: 0x1ADD8A4 VA: 0x1ADD8A4
	public void BindAdminPlayer(Player player) { }

	// RVA: 0x1ADDA64 Offset: 0x1ADDA64 VA: 0x1ADDA64
	public bool IsBoundPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x1ADDB98 Offset: 0x1ADDB98 VA: 0x1ADDB98
	public void .ctor() { }

	// RVA: 0x1ADDC1C Offset: 0x1ADDC1C VA: 0x1ADDC1C
	private static void .cctor() { }

	// RVA: 0x1ADDC74 Offset: 0x1ADDC74 VA: 0x1ADDC74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1ADDC7C Offset: 0x1ADDC7C VA: 0x1ADDC7C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1ADDC84 Offset: 0x1ADDC84 VA: 0x1ADDC84
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1ADDC8C Offset: 0x1ADDC8C VA: 0x1ADDC8C
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x1ADDC94 Offset: 0x1ADDC94 VA: 0x1ADDC94
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x1ADDC9C Offset: 0x1ADDC9C VA: 0x1ADDC9C
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x1ADDCA4 Offset: 0x1ADDCA4 VA: 0x1ADDCA4
	public void <>iFixBaseProxy_OnDistanceChanged(float P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ENamePlateTargetType // TypeDefIndex: 15789
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbuseNamePlateController.ENamePlateTargetType AdminAvatar = 0;
	public const UIHudAdminAbuseNamePlateController.ENamePlateTargetType AdminPlayer = 1;
}
