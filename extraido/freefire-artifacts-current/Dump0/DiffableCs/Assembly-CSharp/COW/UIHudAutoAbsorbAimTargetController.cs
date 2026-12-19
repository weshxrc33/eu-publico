// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudAutoAbsorbAimTargetController : UIBaseController // TypeDefIndex: 21116
{

	// Fields
	private UIHudAutoAbsorbAimTargetView m_View; // 0xB0
	private uint m_MaxDistance; // 0xB8
	private float m_MaxDistanceScale; // 0xBC
	private uint m_MinDistance; // 0xC0
	private UISprite[] m_TeammateSprite; // 0xC8
	private Color m_TeammateFullHPColor; // 0xD0
	private Color m_TeammateHPLoseColor; // 0xE0

	// Methods

	// RVA: 0x33F3608 Offset: 0x33F3608 VA: 0x33F3608
	public static ResourceID GetResourceID() { }

	// RVA: 0x33F36BC Offset: 0x33F36BC VA: 0x33F36BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33F38E8 Offset: 0x33F38E8 VA: 0x33F38E8
	public void ShowData(HMGPJFPFGNN playerId, Vector2 pos, float distance = 0, uint min_distance = 0, uint max_distance = 0, float scale = 0) { }

	// RVA: 0x33F3CFC Offset: 0x33F3CFC VA: 0x33F3CFC
	private void ChangeTeammateSpriteColor(Color color) { }

	// RVA: 0x33F3DE8 Offset: 0x33F3DE8 VA: 0x33F3DE8
	public void .ctor() { }

	// RVA: 0x33F3E7C Offset: 0x33F3E7C VA: 0x33F3E7C
	public void <>iFixBaseProxy_OnUIInit() { }
}
