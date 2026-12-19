// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudLockedWarningController : UIBaseController // TypeDefIndex: 32196
{

	// Fields
	private UIHudLockedWarningView m_View; // 0xB0
	private List<LevelMissileBase> m_BindMissiles; // 0xB8
	private const float SountRange = 30;
	private Dictionary<LevelMissileBase, GameObject> m_WarningSounds; // 0xC0
	private ONIFEDDFOOH m_LastPawn; // 0xC8

	// Methods

	// RVA: 0x5579D64 Offset: 0x5579D64 VA: 0x5579D64
	public static ResourceID GetResourceID() { }

	// RVA: 0x5579E10 Offset: 0x5579E10 VA: 0x5579E10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x5579FAC Offset: 0x5579FAC VA: 0x5579FAC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x557A02C Offset: 0x557A02C VA: 0x557A02C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x557A2F0 Offset: 0x557A2F0 VA: 0x557A2F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x557A35C Offset: 0x557A35C VA: 0x557A35C
	internal void BindMissile(LevelMissileBase m) { }

	// RVA: 0x557A550 Offset: 0x557A550 VA: 0x557A550
	internal void UnBindMissile(LevelMissileBase m) { }

	// RVA: 0x557A7D4 Offset: 0x557A7D4 VA: 0x557A7D4
	private void HideAndClearStates() { }

	// RVA: 0x557A8A4 Offset: 0x557A8A4 VA: 0x557A8A4
	private void Update() { }

	// RVA: 0x557AD68 Offset: 0x557AD68 VA: 0x557AD68
	private void StartSound(Entity target, LevelMissileBase m) { }

	// RVA: 0x557A65C Offset: 0x557A65C VA: 0x557A65C
	private void StopSound(LevelMissileBase m) { }

	// RVA: 0x557A098 Offset: 0x557A098 VA: 0x557A098
	private void StopAllSounds() { }

	// RVA: 0x557AFE8 Offset: 0x557AFE8 VA: 0x557AFE8
	public void .ctor() { }

	// RVA: 0x557B0A0 Offset: 0x557B0A0 VA: 0x557B0A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x557B0A8 Offset: 0x557B0A8 VA: 0x557B0A8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x557B0B0 Offset: 0x557B0B0 VA: 0x557B0B0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x557B0B8 Offset: 0x557B0B8 VA: 0x557B0B8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
