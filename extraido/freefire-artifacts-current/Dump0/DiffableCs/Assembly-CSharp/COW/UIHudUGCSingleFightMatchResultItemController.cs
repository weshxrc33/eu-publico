// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCSingleFightMatchResultItemController : UIHudMatchResultItemBaseController // TypeDefIndex: 17923
{

	// Fields
	protected UIHudUGCSingleFightMatchResultItemView m_View; // 0x2A0
	private TeammateStats m_Player; // 0x2A8

	// Methods

	// RVA: 0x24E8D6C Offset: 0x24E8D6C VA: 0x24E8D6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x24E8E18 Offset: 0x24E8E18 VA: 0x24E8E18
	public void .ctor() { }

	// RVA: 0x24E8E20 Offset: 0x24E8E20 VA: 0x24E8E20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24E915C Offset: 0x24E915C VA: 0x24E915C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x24E92C4 Offset: 0x24E92C4 VA: 0x24E92C4 Slot: 78
	protected override void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x24E93F8 Offset: 0x24E93F8 VA: 0x24E93F8 Slot: 96
	protected virtual void UpdatePlayerData(TeammateStats player) { }

	// RVA: 0x24E9978 Offset: 0x24E9978 VA: 0x24E9978
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x24E9AF8 Offset: 0x24E9AF8 VA: 0x24E9AF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24E9B00 Offset: 0x24E9B00 VA: 0x24E9B00
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x24E9B08 Offset: 0x24E9B08 VA: 0x24E9B08
	public void <>iFixBaseProxy_OnSetPlayerData(TeammateStats P0, bool P1) { }
}
