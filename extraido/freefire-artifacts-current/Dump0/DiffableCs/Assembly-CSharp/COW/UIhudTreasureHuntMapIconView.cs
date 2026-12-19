// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIhudTreasureHuntMapIconView : MonoBehaviour // TypeDefIndex: 19328
{

	// Fields
	public UISprite Icon; // 0x20
	private ETreasureHuntMapIconState m_State; // 0x28
	private DJPPHMNBDGN m_LevelObjectType; // 0x2C
	private uint m_LevelObjectID; // 0x30
	private ResourceID m_UIFXResID; // 0x34
	private VisualInstanceHolder m_UIFXHolder; // 0x38

	// Properties
	public ETreasureHuntMapIconState State { get; set; }

	// Methods

	// RVA: 0x2B58510 Offset: 0x2B58510 VA: 0x2B58510
	public ETreasureHuntMapIconState get_State() { }

	// RVA: 0x2B58570 Offset: 0x2B58570 VA: 0x2B58570
	public void set_State(ETreasureHuntMapIconState value) { }

	// RVA: 0x2B585D8 Offset: 0x2B585D8 VA: 0x2B585D8
	public void RefreshView(ETreasureHuntMapIconState state, ResourceID uifxResID) { }

	// RVA: 0x2B58750 Offset: 0x2B58750 VA: 0x2B58750
	private uint GetIconResIDByState(ETreasureHuntMapIconState state) { }

	// RVA: 0x2B589DC Offset: 0x2B589DC VA: 0x2B589DC
	public void ShowUIFX() { }

	// RVA: 0x2B58BC4 Offset: 0x2B58BC4 VA: 0x2B58BC4
	public void OnDestroy() { }

	// RVA: 0x2B58C48 Offset: 0x2B58C48 VA: 0x2B58C48
	public void InitLevelObjectInfo(DJPPHMNBDGN levelObjectType, uint levelObjectID) { }

	// RVA: 0x2B58CC4 Offset: 0x2B58CC4 VA: 0x2B58CC4
	public uint GetLevelObjectID() { }

	// RVA: 0x2B58D1C Offset: 0x2B58D1C VA: 0x2B58D1C
	public DJPPHMNBDGN GetLevelObjectType() { }

	// RVA: 0x2B58D74 Offset: 0x2B58D74 VA: 0x2B58D74
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x2B58E70 Offset: 0x2B58E70 VA: 0x2B58E70
	public void .ctor() { }
}
