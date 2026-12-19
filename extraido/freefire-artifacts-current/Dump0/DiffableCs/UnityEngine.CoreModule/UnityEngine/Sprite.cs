// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[ExcludeFromPreset]
[NativeType("Runtime/Graphics/SpriteFrame.h")]
[NativeHeader("Runtime/Graphics/SpriteUtility.h")]
[NativeHeader("Runtime/2D/Common/ScriptBindings/SpritesMarshalling.h")]
[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
public sealed class Sprite : Object // TypeDefIndex: 42502
{

	// Properties
	public Bounds bounds { get; }
	public Rect rect { get; }
	public Vector4 border { get; }
	public Texture2D texture { get; }
	public float pixelsPerUnit { get; }
	public float spriteAtlasTextureScale { get; }
	public Texture2D associatedAlphaSplitTexture { get; }
	public Vector2 pivot { get; }
	public bool packed { get; }
	public SpritePackingMode packingMode { get; }
	public SpritePackingRotation packingRotation { get; }
	public Rect textureRect { get; }
	public Vector2 textureRectOffset { get; }
	public Vector2[] vertices { get; }
	public ushort[] triangles { get; }
	public Vector2[] uv { get; }

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8DADAF4 Offset: 0x8DADAF4 VA: 0x8DADAF4
	private void .ctor() { }

	// RVA: 0x8DADB7C Offset: 0x8DADB7C VA: 0x8DADB7C
	internal int GetPackingMode() { }

	// RVA: 0x8DADBCC Offset: 0x8DADBCC VA: 0x8DADBCC
	internal int GetPackingRotation() { }

	// RVA: 0x8DADC1C Offset: 0x8DADC1C VA: 0x8DADC1C
	internal int GetPacked() { }

	// RVA: 0x8DADC6C Offset: 0x8DADC6C VA: 0x8DADC6C
	internal Rect GetTextureRect() { }

	// RVA: 0x8DADD30 Offset: 0x8DADD30 VA: 0x8DADD30
	internal Vector2 GetTextureRectOffset() { }

	// RVA: 0x8DADDF0 Offset: 0x8DADDF0 VA: 0x8DADDF0
	internal Vector4 GetInnerUVs() { }

	// RVA: 0x8DADEB4 Offset: 0x8DADEB4 VA: 0x8DADEB4
	internal Vector4 GetOuterUVs() { }

	// RVA: 0x8DADF78 Offset: 0x8DADF78 VA: 0x8DADF78
	internal Vector4 GetPadding() { }

	[FreeFunction("SpritesBindings::CreateSpriteWithoutTextureScripting")]
	// RVA: 0x8DAE03C Offset: 0x8DAE03C VA: 0x8DAE03C
	internal static Sprite CreateSpriteWithoutTextureScripting(Rect rect, Vector2 pivot, float pixelsToUnits, Texture2D texture) { }

	[FreeFunction("SpritesBindings::CreateSprite", ThrowsException = true)]
	// RVA: 0x8DAE12C Offset: 0x8DAE12C VA: 0x8DAE12C
	internal static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture) { }

	// RVA: 0x8DAE288 Offset: 0x8DAE288 VA: 0x8DAE288
	public Bounds get_bounds() { }

	// RVA: 0x8DAE364 Offset: 0x8DAE364 VA: 0x8DAE364
	public Rect get_rect() { }

	// RVA: 0x8DAE428 Offset: 0x8DAE428 VA: 0x8DAE428
	public Vector4 get_border() { }

	// RVA: 0x8DAE4EC Offset: 0x8DAE4EC VA: 0x8DAE4EC
	public Texture2D get_texture() { }

	// RVA: 0x8DAE53C Offset: 0x8DAE53C VA: 0x8DAE53C
	internal Texture2D GetSecondaryTexture(int index) { }

	// RVA: 0x8DAE5A0 Offset: 0x8DAE5A0 VA: 0x8DAE5A0
	public int GetSecondaryTextureCount() { }

	[FreeFunction("SpritesBindings::GetSecondaryTextures", ThrowsException = true, HasExplicitThis = true)]
	// RVA: 0x8DAE5F0 Offset: 0x8DAE5F0 VA: 0x8DAE5F0
	public int GetSecondaryTextures(SecondarySpriteTexture[] secondaryTexture) { }

	[NativeMethod("GetPixelsToUnits")]
	// RVA: 0x8DAE654 Offset: 0x8DAE654 VA: 0x8DAE654
	public float get_pixelsPerUnit() { }

	[NativeMethod("GetSpriteAtlasTextureScale")]
	// RVA: 0x8DAE6A4 Offset: 0x8DAE6A4 VA: 0x8DAE6A4
	public float get_spriteAtlasTextureScale() { }

	[NativeMethod("GetAlphaTexture")]
	// RVA: 0x8DAE6F4 Offset: 0x8DAE6F4 VA: 0x8DAE6F4
	public Texture2D get_associatedAlphaSplitTexture() { }

	[NativeMethod("GetPivotInPixels")]
	// RVA: 0x8DAE744 Offset: 0x8DAE744 VA: 0x8DAE744
	public Vector2 get_pivot() { }

	// RVA: 0x8DAE804 Offset: 0x8DAE804 VA: 0x8DAE804
	public bool get_packed() { }

	// RVA: 0x8DAE86C Offset: 0x8DAE86C VA: 0x8DAE86C
	public SpritePackingMode get_packingMode() { }

	// RVA: 0x8DAE8BC Offset: 0x8DAE8BC VA: 0x8DAE8BC
	public SpritePackingRotation get_packingRotation() { }

	// RVA: 0x8DAE90C Offset: 0x8DAE90C VA: 0x8DAE90C
	public Rect get_textureRect() { }

	// RVA: 0x8DAE96C Offset: 0x8DAE96C VA: 0x8DAE96C
	public Vector2 get_textureRectOffset() { }

	[FreeFunction("SpriteAccessLegacy::GetSpriteVertices", HasExplicitThis = true)]
	// RVA: 0x8DAE9C8 Offset: 0x8DAE9C8 VA: 0x8DAE9C8
	public Vector2[] get_vertices() { }

	[FreeFunction("SpriteAccessLegacy::GetSpriteIndices", HasExplicitThis = true)]
	// RVA: 0x8DAEA18 Offset: 0x8DAEA18 VA: 0x8DAEA18
	public ushort[] get_triangles() { }

	[FreeFunction("SpriteAccessLegacy::GetSpriteUVs", HasExplicitThis = true)]
	// RVA: 0x8DAEA68 Offset: 0x8DAEA68 VA: 0x8DAEA68
	public Vector2[] get_uv() { }

	// RVA: 0x8DAEAB8 Offset: 0x8DAEAB8 VA: 0x8DAEAB8
	public int GetPhysicsShapeCount() { }

	// RVA: 0x8DAEB08 Offset: 0x8DAEB08 VA: 0x8DAEB08
	public int GetPhysicsShapePointCount(int shapeIdx) { }

	[NativeMethod("GetPhysicsShapePointCount")]
	// RVA: 0x8DAEC2C Offset: 0x8DAEC2C VA: 0x8DAEC2C
	private int Internal_GetPhysicsShapePointCount(int shapeIdx) { }

	// RVA: 0x8DAEC90 Offset: 0x8DAEC90 VA: 0x8DAEC90
	public int GetPhysicsShape(int shapeIdx, List<Vector2> physicsShape) { }

	[FreeFunction("SpritesBindings::GetPhysicsShape", ThrowsException = true)]
	// RVA: 0x8DAEE08 Offset: 0x8DAEE08 VA: 0x8DAEE08
	private static void GetPhysicsShapeImpl(Sprite sprite, int shapeIdx, List<Vector2> physicsShape) { }

	// RVA: 0x8DAEE74 Offset: 0x8DAEE74 VA: 0x8DAEE74
	public void OverridePhysicsShape(IList<Vector2[]> physicsShapes) { }

	[FreeFunction("SpritesBindings::OverridePhysicsShapeCount")]
	// RVA: 0x8DAF35C Offset: 0x8DAF35C VA: 0x8DAF35C
	private static void OverridePhysicsShapeCount(Sprite sprite, int physicsShapeCount) { }

	[FreeFunction("SpritesBindings::OverridePhysicsShape", ThrowsException = true)]
	// RVA: 0x8DAF3C0 Offset: 0x8DAF3C0 VA: 0x8DAF3C0
	private static void OverridePhysicsShape(Sprite sprite, Vector2[] physicsShape, int idx) { }

	[FreeFunction("SpritesBindings::OverrideGeometry", HasExplicitThis = true)]
	// RVA: 0x8DAF42C Offset: 0x8DAF42C VA: 0x8DAF42C
	public void OverrideGeometry(Vector2[] vertices, ushort[] triangles) { }

	// RVA: 0x8DAF498 Offset: 0x8DAF498 VA: 0x8DAF498
	internal static Sprite Create(Rect rect, Vector2 pivot, float pixelsToUnits, Texture2D texture) { }

	// RVA: 0x8DAF508 Offset: 0x8DAF508 VA: 0x8DAF508
	internal static Sprite Create(Rect rect, Vector2 pivot, float pixelsToUnits) { }

	// RVA: 0x8DAF574 Offset: 0x8DAF574 VA: 0x8DAF574
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape) { }

	// RVA: 0x8DAF584 Offset: 0x8DAF584 VA: 0x8DAF584
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTextures) { }

	// RVA: 0x8DAFAE4 Offset: 0x8DAFAE4 VA: 0x8DAFAE4
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border) { }

	// RVA: 0x8DAFAF8 Offset: 0x8DAFAF8 VA: 0x8DAFAF8
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType) { }

	// RVA: 0x8DAFBF0 Offset: 0x8DAFBF0 VA: 0x8DAFBF0
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude) { }

	// RVA: 0x8DAFCDC Offset: 0x8DAFCDC VA: 0x8DAFCDC
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit) { }

	// RVA: 0x8DAFDC4 Offset: 0x8DAFDC4 VA: 0x8DAFDC4
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot) { }

	// RVA: 0x8DADCCC Offset: 0x8DADCCC VA: 0x8DADCCC
	private void GetTextureRect_Injected(out Rect ret) { }

	// RVA: 0x8DADD8C Offset: 0x8DADD8C VA: 0x8DADD8C
	private void GetTextureRectOffset_Injected(out Vector2 ret) { }

	// RVA: 0x8DADE50 Offset: 0x8DADE50 VA: 0x8DADE50
	private void GetInnerUVs_Injected(out Vector4 ret) { }

	// RVA: 0x8DADF14 Offset: 0x8DADF14 VA: 0x8DADF14
	private void GetOuterUVs_Injected(out Vector4 ret) { }

	// RVA: 0x8DADFD8 Offset: 0x8DADFD8 VA: 0x8DADFD8
	private void GetPadding_Injected(out Vector4 ret) { }

	// RVA: 0x8DAE0AC Offset: 0x8DAE0AC VA: 0x8DAE0AC
	private static Sprite CreateSpriteWithoutTextureScripting_Injected(ref Rect rect, ref Vector2 pivot, float pixelsToUnits, Texture2D texture) { }

	// RVA: 0x8DAE1DC Offset: 0x8DAE1DC VA: 0x8DAE1DC
	private static Sprite CreateSprite_Injected(Texture2D texture, ref Rect rect, ref Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, ref Vector4 border, bool generateFallbackPhysicsShape, SecondarySpriteTexture[] secondaryTexture) { }

	// RVA: 0x8DAE300 Offset: 0x8DAE300 VA: 0x8DAE300
	private void get_bounds_Injected(out Bounds ret) { }

	// RVA: 0x8DAE3C4 Offset: 0x8DAE3C4 VA: 0x8DAE3C4
	private void get_rect_Injected(out Rect ret) { }

	// RVA: 0x8DAE488 Offset: 0x8DAE488 VA: 0x8DAE488
	private void get_border_Injected(out Vector4 ret) { }

	// RVA: 0x8DAE7A0 Offset: 0x8DAE7A0 VA: 0x8DAE7A0
	private void get_pivot_Injected(out Vector2 ret) { }
}
