// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTriggerGrenadeController : UIBaseController // TypeDefIndex: 22165
{

	// Fields
	private UIHudTriggerGrenadeView m_View; // 0xB0
	private float m_EndTime; // 0xB8
	private float m_ExplosionTime; // 0xBC
	private Vector3 m_pos; // 0xC0
	private ResourceID m_BeepSoundID; // 0xCC
	private AudioResource m_AudioSource; // 0xD0
	private LKPCMJACNML m_Grenade; // 0xD8
	private float m_LastRemainingTime; // 0xE0
	private float m_LastProgress; // 0xE4
	private bool m_EnterDangerTime; // 0xE8
	private bool m_UGCVisible; // 0xE9

	// Methods

	// RVA: 0x398CE98 Offset: 0x398CE98 VA: 0x398CE98
	public static ResourceID GetResourceID() { }

	// RVA: 0x398CF44 Offset: 0x398CF44 VA: 0x398CF44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x398D4B0 Offset: 0x398D4B0 VA: 0x398D4B0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x398D5FC Offset: 0x398D5FC VA: 0x398D5FC
	public void ResetVisibilityOnOpenHud() { }

	// RVA: 0x398D680 Offset: 0x398D680 VA: 0x398D680 Slot: 42
	public override void SetUGCVisibility(bool v) { }

	// RVA: 0x398D6EC Offset: 0x398D6EC VA: 0x398D6EC
	private void OnBtnClick() { }

	// RVA: 0x398DC60 Offset: 0x398DC60 VA: 0x398DC60
	public UIHudGrenadeCancelController OpenCancelHud() { }

	// RVA: 0x398D964 Offset: 0x398D964 VA: 0x398D964
	private void OnGrenadeTrigger() { }

	// RVA: 0x398DE88 Offset: 0x398DE88 VA: 0x398DE88
	private void OnChangeVisible(UiGrenadeCrosshairFireContext ctx) { }

	// RVA: 0x398E164 Offset: 0x398E164 VA: 0x398E164
	private void Update() { }

	// RVA: 0x398E660 Offset: 0x398E660 VA: 0x398E660
	public float Progress() { }

	// RVA: 0x398D2B8 Offset: 0x398D2B8 VA: 0x398D2B8
	private void ResetStatus() { }

	// RVA: 0x398E758 Offset: 0x398E758 VA: 0x398E758
	private void OnExecute() { }

	// RVA: 0x398D430 Offset: 0x398D430 VA: 0x398D430
	private void ApplyUGCVisibility() { }

	// RVA: 0x398E7E4 Offset: 0x398E7E4 VA: 0x398E7E4
	public void SetDefaultPos(Vector3 pos) { }

	// RVA: 0x398E878 Offset: 0x398E878 VA: 0x398E878
	private void OnReleaseGrenadeTutorialInForceTutorialGame() { }

	// RVA: 0x398E964 Offset: 0x398E964 VA: 0x398E964
	public void .ctor() { }

	// RVA: 0x398E9F0 Offset: 0x398E9F0 VA: 0x398E9F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x398E9F8 Offset: 0x398E9F8 VA: 0x398E9F8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x398EA00 Offset: 0x398EA00 VA: 0x398EA00
	public void <>iFixBaseProxy_SetUGCVisibility(bool P0) { }
}
