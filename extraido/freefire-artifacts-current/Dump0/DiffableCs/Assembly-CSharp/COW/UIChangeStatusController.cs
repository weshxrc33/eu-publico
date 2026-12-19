// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChangeStatusController : UIBaseController // TypeDefIndex: 19958
{

	// Fields
	private UIChangeStatusView m_View; // 0xB0
	private const string DefaultPowerTagDescKey = "T_54_MF_PERK_TIPS";
	private Color NewColor; // 0xB8
	private Color ReworkColor; // 0xC8
	private string m_TagDescKey; // 0xD8
	private string m_PowerTagDescKey; // 0xE0
	private Vector3 m_DefaultPowerIconLocalPosition; // 0xE8
	private bool m_HasCachedDefaultPowerIconLocalPosition; // 0xF4

	// Methods

	// RVA: 0x2E6F858 Offset: 0x2E6F858 VA: 0x2E6F858
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E6F904 Offset: 0x2E6F904 VA: 0x2E6F904 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E6FC54 Offset: 0x2E6FC54 VA: 0x2E6FC54
	public void SetData(uint tagType, string tagDescKey, bool isPower = false, string powerTagDescKey = "T_54_MF_PERK_TIPS") { }

	// RVA: 0x2E70014 Offset: 0x2E70014 VA: 0x2E70014
	private bool IsSkillMightyPowerTagOpen() { }

	// RVA: 0x2E700DC Offset: 0x2E700DC VA: 0x2E700DC
	public void AdjustPowerIconAnchor(bool isPower, uint tagType) { }

	// RVA: 0x2E6FBBC Offset: 0x2E6FBBC VA: 0x2E6FBBC
	private void CacheDefaultPowerIconLocalPosition() { }

	// RVA: 0x2E7041C Offset: 0x2E7041C VA: 0x2E7041C
	private void OnTipsClick() { }

	// RVA: 0x2E7056C Offset: 0x2E7056C VA: 0x2E7056C
	private void OnPowerTipsClick() { }

	// RVA: 0x2E706B0 Offset: 0x2E706B0 VA: 0x2E706B0
	public void .ctor() { }

	// RVA: 0x2E70788 Offset: 0x2E70788 VA: 0x2E70788
	public void <>iFixBaseProxy_OnUIInit() { }
}
