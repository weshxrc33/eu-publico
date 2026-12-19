// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_SkillButtonController : UIHUDUGC_InternalHudController // TypeDefIndex: 19671
{

	// Fields
	private UIHUDUGC_SkillButtonView m_View; // 0xC8
	private UGCSkillButtonHudRepItem m_LogicComponent; // 0xD0
	private UGCEntityRepItem m_BaseRepItem; // 0xD8
	private Dictionary<UIWidget, Color> m_Colors; // 0xE0
	private string m_Name; // 0xE8
	private float m_CDTime; // 0xF0
	private float m_CDDurationTime; // 0xF4

	// Methods

	// RVA: 0x2CB41BC Offset: 0x2CB41BC VA: 0x2CB41BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2CB4268 Offset: 0x2CB4268 VA: 0x2CB4268 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2CB44E4 Offset: 0x2CB44E4 VA: 0x2CB44E4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2CB4564 Offset: 0x2CB4564 VA: 0x2CB4564 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2CB49E0 Offset: 0x2CB49E0 VA: 0x2CB49E0 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2CB4A94 Offset: 0x2CB4A94 VA: 0x2CB4A94
	private void Update() { }

	// RVA: 0x2CB4B74 Offset: 0x2CB4B74 VA: 0x2CB4B74
	private void OnClickButton() { }

	// RVA: 0x2CB4D84 Offset: 0x2CB4D84 VA: 0x2CB4D84
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2CB4EB4 Offset: 0x2CB4EB4 VA: 0x2CB4EB4
	private void OnNameChanged(string cur) { }

	// RVA: 0x2CB4F40 Offset: 0x2CB4F40 VA: 0x2CB4F40
	private void OnIconSpriteChanged(string cur) { }

	// RVA: 0x2CB5168 Offset: 0x2CB5168 VA: 0x2CB5168
	private void OnIconColorChanged(int cur) { }

	// RVA: 0x2CB52C4 Offset: 0x2CB52C4 VA: 0x2CB52C4
	private void OnSizeChanged(int cur) { }

	// RVA: 0x2CB535C Offset: 0x2CB535C VA: 0x2CB535C
	private void OnLocalPositionChanged(Vector3 cur) { }

	// RVA: 0x2CB5408 Offset: 0x2CB5408 VA: 0x2CB5408
	private void OnCountChanged(int cur) { }

	// RVA: 0x2CB5504 Offset: 0x2CB5504 VA: 0x2CB5504
	private void OnCDStartTimeChanged(int cur) { }

	// RVA: 0x2CB5638 Offset: 0x2CB5638 VA: 0x2CB5638
	private void OnCDDurationTimeChanged(int cur) { }

	// RVA: 0x2CB576C Offset: 0x2CB576C VA: 0x2CB576C
	private void OnGreyChanged(bool cur) { }

	// RVA: 0x2CB5AF8 Offset: 0x2CB5AF8 VA: 0x2CB5AF8
	public void .ctor() { }

	// RVA: 0x2CB5BB0 Offset: 0x2CB5BB0 VA: 0x2CB5BB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2CB5BB8 Offset: 0x2CB5BB8 VA: 0x2CB5BB8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2CB5BC0 Offset: 0x2CB5BC0 VA: 0x2CB5BC0
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2CB5BC8 Offset: 0x2CB5BC8 VA: 0x2CB5BC8
	public void <>iFixBaseProxy_DestroyEntity() { }
}
