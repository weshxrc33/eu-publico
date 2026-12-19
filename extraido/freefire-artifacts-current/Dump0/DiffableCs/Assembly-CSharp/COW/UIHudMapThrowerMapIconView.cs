// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMapThrowerMapIconView : MonoBehaviour // TypeDefIndex: 17392
{

	// Fields
	public UISprite Icon; // 0x20
	public Animation Anim; // 0x28
	[HideInInspector]
	public ulong UniqueID; // 0x30
	private uint m_ItemId; // 0x38
	private uint m_LevelObjectId; // 0x3C
	private DJPPHMNBDGN m_LevelObjectType; // 0x40

	// Properties
	public uint ItemId { get; }
	public uint LevelObjectId { get; }
	public DJPPHMNBDGN LevelObjectType { get; }

	// Methods

	// RVA: 0x2233C18 Offset: 0x2233C18 VA: 0x2233C18
	public uint get_ItemId() { }

	// RVA: 0x2233C70 Offset: 0x2233C70 VA: 0x2233C70
	public uint get_LevelObjectId() { }

	// RVA: 0x2233CC8 Offset: 0x2233CC8 VA: 0x2233CC8
	public DJPPHMNBDGN get_LevelObjectType() { }

	// RVA: 0x2233D20 Offset: 0x2233D20 VA: 0x2233D20
	public void SetData(uint itemId, ulong uniqueID, uint levelObjectId, DJPPHMNBDGN levelObjectType) { }

	// RVA: 0x2233F14 Offset: 0x2233F14 VA: 0x2233F14
	public void ShowMapIcon(bool isShow) { }

	// RVA: 0x2233F88 Offset: 0x2233F88 VA: 0x2233F88
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x2234084 Offset: 0x2234084 VA: 0x2234084
	public void .ctor() { }
}
