// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2SkillInfoController : UIBaseController // TypeDefIndex: 17558
{

	// Fields
	private UILobbyV2SkillInfoView m_View; // 0xB0
	private uint m_SkillId; // 0xB8
	private bool m_IsPet; // 0xBC
	private bool m_IsNotEmpty; // 0xBD
	private string m_Details; // 0xC0
	private string m_Name; // 0xC8
	private bool m_IsSelf; // 0xD0
	private AvatarSkillData m_SkillData; // 0xD8

	// Methods

	// RVA: 0x2356828 Offset: 0x2356828 VA: 0x2356828
	public static ResourceID GetResourceID() { }

	// RVA: 0x23568D4 Offset: 0x23568D4 VA: 0x23568D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2356B08 Offset: 0x2356B08 VA: 0x2356B08
	public void SetViewData(uint skillId, bool isSelf, bool isPet = false) { }

	// RVA: 0x2357178 Offset: 0x2357178 VA: 0x2357178
	public void SetPetDetails(string details) { }

	// RVA: 0x23571F0 Offset: 0x23571F0 VA: 0x23571F0
	private void OnClickClick() { }

	// RVA: 0x2357B3C Offset: 0x2357B3C VA: 0x2357B3C
	public void .ctor() { }

	// RVA: 0x2357BFC Offset: 0x2357BFC VA: 0x2357BFC
	public void <>iFixBaseProxy_OnUIInit() { }
}
