// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSkillEffectCountingController : UIBaseController // TypeDefIndex: 22030
{

	// Fields
	public const uint VISIBILITY_STATE_LIVE = 268435456;
	private UIHudSkillEffectCountingView m_View; // 0xB0
	private OOADMBAGAPO m_ActiveSkill; // 0xB8
	private bool m_AlwaysKeep; // 0xC0
	private int m_Index; // 0xC4

	// Methods

	// RVA: 0x38D6500 Offset: 0x38D6500 VA: 0x38D6500
	public static ResourceID GetResourceID() { }

	// RVA: 0x38D65AC Offset: 0x38D65AC VA: 0x38D65AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38D6974 Offset: 0x38D6974 VA: 0x38D6974 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38D6B68 Offset: 0x38D6B68 VA: 0x38D6B68
	public void TriggerActiveSkill(OOADMBAGAPO newActiveSkill) { }

	// RVA: 0x38D6D6C Offset: 0x38D6D6C VA: 0x38D6D6C
	public bool GetAlwayKeep() { }

	// RVA: 0x38D6DCC Offset: 0x38D6DCC VA: 0x38D6DCC
	public void StopActiveSkill() { }

	// RVA: 0x38D6E54 Offset: 0x38D6E54 VA: 0x38D6E54
	private void Update() { }

	// RVA: 0x38D6F14 Offset: 0x38D6F14 VA: 0x38D6F14
	private void OnClick() { }

	// RVA: 0x38D6FD8 Offset: 0x38D6FD8 VA: 0x38D6FD8
	private void OnUpdateSkillIcon() { }

	// RVA: 0x38D70B0 Offset: 0x38D70B0 VA: 0x38D70B0
	private void OnLocalPlayerDead() { }

	// RVA: 0x38D711C Offset: 0x38D711C VA: 0x38D711C
	public void SetIndex(int index) { }

	// RVA: 0x38D7184 Offset: 0x38D7184 VA: 0x38D7184
	private void OnAddLocalPlayer() { }

	// RVA: 0x38D7278 Offset: 0x38D7278 VA: 0x38D7278
	public uint GetSkillId() { }

	// RVA: 0x38D72EC Offset: 0x38D72EC VA: 0x38D72EC
	public ResourceID GetIcon() { }

	// RVA: 0x38D73B8 Offset: 0x38D73B8 VA: 0x38D73B8
	public void .ctor() { }

	// RVA: 0x38D7440 Offset: 0x38D7440 VA: 0x38D7440
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38D7448 Offset: 0x38D7448 VA: 0x38D7448
	public void <>iFixBaseProxy_OnUIDestory() { }
}
