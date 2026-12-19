// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudVoiceboxController : UIHudNameBaseController // TypeDefIndex: 19325
{

	// Fields
	private UIHudVoiceboxView m_View; // 0x108
	private HMGPJFPFGNN m_TargetPlayerID; // 0x110
	private Player m_Player; // 0x128
	private uint m_HideDelayCallID; // 0x130
	private uint m_ShowDelayCallID; // 0x134
	private float m_PointMarkShowDis; // 0x138

	// Methods

	// RVA: 0x2B56A48 Offset: 0x2B56A48 VA: 0x2B56A48
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B56AF4 Offset: 0x2B56AF4 VA: 0x2B56AF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B56CF4 Offset: 0x2B56CF4 VA: 0x2B56CF4
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x2B56FF4 Offset: 0x2B56FF4 VA: 0x2B56FF4
	public void BindPlayer(HMGPJFPFGNN player_id, bool show, float delay, bool isMute, ulong account_id) { }

	// RVA: 0x2B56E94 Offset: 0x2B56E94 VA: 0x2B56E94
	public void UnBindPlayer() { }

	// RVA: 0x2B574E8 Offset: 0x2B574E8 VA: 0x2B574E8 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x2B57650 Offset: 0x2B57650 VA: 0x2B57650 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x2B57760 Offset: 0x2B57760 VA: 0x2B57760 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B577C4 Offset: 0x2B577C4 VA: 0x2B577C4 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x2B57824 Offset: 0x2B57824 VA: 0x2B57824 Slot: 62
	protected override void OnDistanceChanged(float distance) { }

	// RVA: 0x2B578B4 Offset: 0x2B578B4 VA: 0x2B578B4
	public void SetDistance(float value) { }

	// RVA: 0x2B57928 Offset: 0x2B57928 VA: 0x2B57928 Slot: 76
	protected override bool IsVisibleWithZoneType(int zonetype) { }

	// RVA: 0x2B579A4 Offset: 0x2B579A4 VA: 0x2B579A4
	public void TryHide(HMGPJFPFGNN pid, float delay) { }

	// RVA: 0x2B57374 Offset: 0x2B57374 VA: 0x2B57374
	private void DelayShow(float delay) { }

	// RVA: 0x2B57B1C Offset: 0x2B57B1C VA: 0x2B57B1C
	private void ShowGameObject() { }

	// RVA: 0x2B57B90 Offset: 0x2B57B90 VA: 0x2B57B90 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x2B57BF0 Offset: 0x2B57BF0 VA: 0x2B57BF0
	public void .ctor() { }

	// RVA: 0x2B57BF8 Offset: 0x2B57BF8 VA: 0x2B57BF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B57C00 Offset: 0x2B57C00 VA: 0x2B57C00
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x2B57C08 Offset: 0x2B57C08 VA: 0x2B57C08
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x2B57C10 Offset: 0x2B57C10 VA: 0x2B57C10
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2B57C18 Offset: 0x2B57C18 VA: 0x2B57C18
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x2B57C20 Offset: 0x2B57C20 VA: 0x2B57C20
	public void <>iFixBaseProxy_OnDistanceChanged(float P0) { }

	// RVA: 0x2B57C28 Offset: 0x2B57C28 VA: 0x2B57C28
	public bool <>iFixBaseProxy_IsVisibleWithZoneType(int P0) { }

	// RVA: 0x2B57C30 Offset: 0x2B57C30 VA: 0x2B57C30
	public bool <>iFixBaseProxy_NeedShowDistance() { }
}
