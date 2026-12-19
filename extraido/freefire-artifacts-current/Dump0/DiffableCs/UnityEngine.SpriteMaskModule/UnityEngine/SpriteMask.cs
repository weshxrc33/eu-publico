// Dll : UnityEngine.SpriteMaskModule.dll
// Namespace: UnityEngine
[RejectDragAndDropMaterial]
[NativeType(Header = "Modules/SpriteMask/Public/SpriteMask.h")]
public sealed class SpriteMask : Renderer // TypeDefIndex: 44553
{

	// Properties
	public int frontSortingLayerID { get; set; }
	public int frontSortingOrder { get; set; }
	public int backSortingLayerID { get; set; }
	public int backSortingOrder { get; set; }
	public float alphaCutoff { get; set; }
	public Sprite sprite { get; set; }
	public bool isCustomRangeActive { get; set; }
	public SpriteSortPoint spriteSortPoint { get; set; }

	// Methods

	// RVA: 0x8E2EAE8 Offset: 0x8E2EAE8 VA: 0x8E2EAE8
	public int get_frontSortingLayerID() { }

	// RVA: 0x8E2EB38 Offset: 0x8E2EB38 VA: 0x8E2EB38
	public void set_frontSortingLayerID(int value) { }

	// RVA: 0x8E2EB9C Offset: 0x8E2EB9C VA: 0x8E2EB9C
	public int get_frontSortingOrder() { }

	// RVA: 0x8E2EBEC Offset: 0x8E2EBEC VA: 0x8E2EBEC
	public void set_frontSortingOrder(int value) { }

	// RVA: 0x8E2EC50 Offset: 0x8E2EC50 VA: 0x8E2EC50
	public int get_backSortingLayerID() { }

	// RVA: 0x8E2ECA0 Offset: 0x8E2ECA0 VA: 0x8E2ECA0
	public void set_backSortingLayerID(int value) { }

	// RVA: 0x8E2ED04 Offset: 0x8E2ED04 VA: 0x8E2ED04
	public int get_backSortingOrder() { }

	// RVA: 0x8E2ED54 Offset: 0x8E2ED54 VA: 0x8E2ED54
	public void set_backSortingOrder(int value) { }

	// RVA: 0x8E2EDB8 Offset: 0x8E2EDB8 VA: 0x8E2EDB8
	public float get_alphaCutoff() { }

	// RVA: 0x8E2EE08 Offset: 0x8E2EE08 VA: 0x8E2EE08
	public void set_alphaCutoff(float value) { }

	// RVA: 0x8E2EE6C Offset: 0x8E2EE6C VA: 0x8E2EE6C
	public Sprite get_sprite() { }

	// RVA: 0x8E2EEBC Offset: 0x8E2EEBC VA: 0x8E2EEBC
	public void set_sprite(Sprite value) { }

	[NativeMethod("IsCustomRangeActive")]
	// RVA: 0x8E2EF20 Offset: 0x8E2EF20 VA: 0x8E2EF20
	public bool get_isCustomRangeActive() { }

	[NativeMethod("SetCustomRangeActive")]
	// RVA: 0x8E2EF70 Offset: 0x8E2EF70 VA: 0x8E2EF70
	public void set_isCustomRangeActive(bool value) { }

	// RVA: 0x8E2EFD4 Offset: 0x8E2EFD4 VA: 0x8E2EFD4
	public SpriteSortPoint get_spriteSortPoint() { }

	// RVA: 0x8E2F024 Offset: 0x8E2F024 VA: 0x8E2F024
	public void set_spriteSortPoint(SpriteSortPoint value) { }

	// RVA: 0x8E2F088 Offset: 0x8E2F088 VA: 0x8E2F088
	internal Bounds GetSpriteBounds() { }

	// RVA: 0x8E2F164 Offset: 0x8E2F164 VA: 0x8E2F164
	public void .ctor() { }

	// RVA: 0x8E2F100 Offset: 0x8E2F100 VA: 0x8E2F100
	private void GetSpriteBounds_Injected(out Bounds ret) { }
}
