// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ProfileCustomDragTemplate : MonoBehaviour, IEventContext // TypeDefIndex: 18315
{

	// Fields
	public const float SCALE = 0.85;
	public UIWidget FrameWidget; // 0x20
	public ProfileCustomModuleData ModuleData; // 0x28
	public Bounds CachedBounds; // 0x30
	public UISprite TabSprite; // 0x48
	private Vector2Int m_CellSize; // 0x50

	// Properties
	public Vector2Int CellSize { get; set; }

	// Methods

	// RVA: 0x27083B0 Offset: 0x27083B0 VA: 0x27083B0
	public Vector2Int get_CellSize() { }

	// RVA: 0x2707CF8 Offset: 0x2707CF8 VA: 0x2707CF8
	public void set_CellSize(Vector2Int value) { }

	// RVA: 0x2708410 Offset: 0x2708410 VA: 0x2708410
	public void RefreshBounds(Transform relativeTrans) { }

	// RVA: 0x2707E70 Offset: 0x2707E70 VA: 0x2707E70
	public void SetSpriteByTabType() { }

	// RVA: 0x270852C Offset: 0x270852C VA: 0x270852C
	public void .ctor() { }
}
