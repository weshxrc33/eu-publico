// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRematchInvitePlayerItemController : UIBaseController // TypeDefIndex: 23262
{

	// Fields
	private readonly string[] PlayerIndexSpriteNames; // 0xB0
	private UIRematchInvitePlayerItemView m_View; // 0xB8

	// Methods

	// RVA: 0x3ED2C04 Offset: 0x3ED2C04 VA: 0x3ED2C04
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ED2CB8 Offset: 0x3ED2CB8 VA: 0x3ED2CB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ED301C Offset: 0x3ED301C VA: 0x3ED301C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3ED3090 Offset: 0x3ED3090 VA: 0x3ED3090
	public void SetViewData(UIPostMatchTeamUpCountDownController.PlayerData playerPostData, bool needShowDivider, bool isMvp = false) { }

	// RVA: 0x3ED3484 Offset: 0x3ED3484 VA: 0x3ED3484
	private TeammateStats FindLastMatchStats(UIModelMatch modelMatch, ulong accountId) { }

	// RVA: 0x3ED2E48 Offset: 0x3ED2E48 VA: 0x3ED2E48
	private void ResetState() { }

	// RVA: 0x3ED35E8 Offset: 0x3ED35E8 VA: 0x3ED35E8
	private void RefreshPlayerIndexSprite(int teamIndex) { }

	// RVA: 0x3ED37B0 Offset: 0x3ED37B0 VA: 0x3ED37B0
	public void .ctor() { }

	// RVA: 0x3ED3934 Offset: 0x3ED3934 VA: 0x3ED3934
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ED393C Offset: 0x3ED393C VA: 0x3ED393C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
