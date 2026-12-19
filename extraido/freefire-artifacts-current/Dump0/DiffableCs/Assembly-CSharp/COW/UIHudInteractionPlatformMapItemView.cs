// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudInteractionPlatformMapItemView : MonoBehaviour // TypeDefIndex: 21523
{

	// Fields
	private static readonly Color InteractedColor; // 0x0
	public UISprite Icon; // 0x20
	private Color m_DefaultColor; // 0x28
	private bool m_DefaultColorCached; // 0x38
	private uint m_LevelObjectId; // 0x3C
	private DJPPHMNBDGN m_LevelObjectType; // 0x40

	// Properties
	public uint LevelObjectId { get; }
	public DJPPHMNBDGN LevelObjectType { get; }

	// Methods

	// RVA: 0x361B768 Offset: 0x361B768 VA: 0x361B768
	public uint get_LevelObjectId() { }

	// RVA: 0x361B7C0 Offset: 0x361B7C0 VA: 0x361B7C0
	public DJPPHMNBDGN get_LevelObjectType() { }

	// RVA: 0x361B818 Offset: 0x361B818 VA: 0x361B818
	public void SetIcon(ResourceID iconResID) { }

	// RVA: 0x361B934 Offset: 0x361B934 VA: 0x361B934
	public void SetInteracted(bool hasInteracted) { }

	// RVA: 0x361BAAC Offset: 0x361BAAC VA: 0x361BAAC
	public void InitLevelObjectInfo(DJPPHMNBDGN levelObjectType, uint levelObjectID) { }

	// RVA: 0x361BB28 Offset: 0x361BB28 VA: 0x361BB28
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x361BC24 Offset: 0x361BC24 VA: 0x361BC24
	public void .ctor() { }

	// RVA: 0x361BC2C Offset: 0x361BC2C VA: 0x361BC2C
	private static void .cctor() { }
}
