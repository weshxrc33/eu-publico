// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequireComponent]
[NativeType(app = , SpawnPointList = , <>4__this = , , circles = , CannotTakeDamageGO = , <SlideGroupID>k__BackingField = , , FromRatio = , overflowDelegate = , app = , m_Materials = , message = , listener = )]
public sealed class SpriteRenderer : Renderer // TypeDefIndex: 42496
{

	// Fields
	private UnityEvent<SpriteRenderer> m_SpriteChangeEvent; // 0x18

	// Properties
	internal bool shouldSupportTiling { get; }
	public Sprite sprite { get; set; }
	public SpriteDrawMode drawMode { get; set; }
	public Vector2 size { get; set; }
	public float adaptiveModeThreshold { get; set; }
	public SpriteTileMode tileMode { get; set; }
	public Color color { get; set; }
	public SpriteMaskInteraction maskInteraction { get; set; }
	public bool flipX { get; set; }
	public bool flipY { get; set; }
	public SpriteSortPoint spriteSortPoint { get; set; }

	// Methods

	// RVA: 0x8DACC34 Offset: 0x8DACC34 VA: 0x8DACC34
	public void RegisterSpriteChangeCallback(UnityAction<SpriteRenderer> callback) { }

	// RVA: 0x8DACCEC Offset: 0x8DACCEC VA: 0x8DACCEC
	public void UnregisterSpriteChangeCallback(UnityAction<SpriteRenderer> callback) { }

	[RequiredByNativeCode]
	// RVA: 0x8DACD5C Offset: 0x8DACD5C VA: 0x8DACD5C
	private void InvokeSpriteChanged() { }

	[NativeMethod("ShouldSupportTiling")]
	// RVA: 0x8DACE58 Offset: 0x8DACE58 VA: 0x8DACE58
	internal bool get_shouldSupportTiling() { }

	// RVA: 0x8DACEA8 Offset: 0x8DACEA8 VA: 0x8DACEA8
	public Sprite get_sprite() { }

	// RVA: 0x8DACEF8 Offset: 0x8DACEF8 VA: 0x8DACEF8
	public void set_sprite(Sprite value) { }

	// RVA: 0x8DACF5C Offset: 0x8DACF5C VA: 0x8DACF5C
	public SpriteDrawMode get_drawMode() { }

	// RVA: 0x8DACFAC Offset: 0x8DACFAC VA: 0x8DACFAC
	public void set_drawMode(SpriteDrawMode value) { }

	// RVA: 0x8DAD010 Offset: 0x8DAD010 VA: 0x8DAD010
	public Vector2 get_size() { }

	// RVA: 0x8DAD0D0 Offset: 0x8DAD0D0 VA: 0x8DAD0D0
	public void set_size(Vector2 value) { }

	// RVA: 0x8DAD1A4 Offset: 0x8DAD1A4 VA: 0x8DAD1A4
	public float get_adaptiveModeThreshold() { }

	// RVA: 0x8DAD1F4 Offset: 0x8DAD1F4 VA: 0x8DAD1F4
	public void set_adaptiveModeThreshold(float value) { }

	// RVA: 0x8DAD258 Offset: 0x8DAD258 VA: 0x8DAD258
	public SpriteTileMode get_tileMode() { }

	// RVA: 0x8DAD2A8 Offset: 0x8DAD2A8 VA: 0x8DAD2A8
	public void set_tileMode(SpriteTileMode value) { }

	// RVA: 0x8DAD30C Offset: 0x8DAD30C VA: 0x8DAD30C
	public Color get_color() { }

	// RVA: 0x8DAD3D0 Offset: 0x8DAD3D0 VA: 0x8DAD3D0
	public void set_color(Color value) { }

	// RVA: 0x8DAD4A8 Offset: 0x8DAD4A8 VA: 0x8DAD4A8
	public SpriteMaskInteraction get_maskInteraction() { }

	// RVA: 0x8DAD4F8 Offset: 0x8DAD4F8 VA: 0x8DAD4F8
	public void set_maskInteraction(SpriteMaskInteraction value) { }

	// RVA: 0x8DAD55C Offset: 0x8DAD55C VA: 0x8DAD55C
	public bool get_flipX() { }

	// RVA: 0x8DAD5AC Offset: 0x8DAD5AC VA: 0x8DAD5AC
	public void set_flipX(bool value) { }

	// RVA: 0x8DAD610 Offset: 0x8DAD610 VA: 0x8DAD610
	public bool get_flipY() { }

	// RVA: 0x8DAD660 Offset: 0x8DAD660 VA: 0x8DAD660
	public void set_flipY(bool value) { }

	// RVA: 0x8DAD6C4 Offset: 0x8DAD6C4 VA: 0x8DAD6C4
	public SpriteSortPoint get_spriteSortPoint() { }

	// RVA: 0x8DAD714 Offset: 0x8DAD714 VA: 0x8DAD714
	public void set_spriteSortPoint(SpriteSortPoint value) { }

	// RVA: 0x8DAD778 Offset: 0x8DAD778 VA: 0x8DAD778
	private IntPtr GetCurrentMeshDataPtr() { }

	// RVA: 0x8DAD7C8 Offset: 0x8DAD7C8 VA: 0x8DAD7C8
	internal Mesh.MeshDataArray GetCurrentMeshData() { }

	[NativeMethod(Name = "GetSpriteBounds")]
	// RVA: 0x8DAD8B4 Offset: 0x8DAD8B4 VA: 0x8DAD8B4
	internal Bounds Internal_GetSpriteBounds(SpriteDrawMode mode) { }

	// RVA: 0x8DAD9A0 Offset: 0x8DAD9A0 VA: 0x8DAD9A0
	internal void GetSecondaryTextureProperties(MaterialPropertyBlock mbp) { }

	// RVA: 0x8DADA04 Offset: 0x8DADA04 VA: 0x8DADA04
	internal Bounds GetSpriteBounds() { }

	// RVA: 0x8DADAB0 Offset: 0x8DADAB0 VA: 0x8DADAB0
	public void .ctor() { }

	// RVA: 0x8DAD06C Offset: 0x8DAD06C VA: 0x8DAD06C
	private void get_size_Injected(out Vector2 ret) { }

	// RVA: 0x8DAD140 Offset: 0x8DAD140 VA: 0x8DAD140
	private void set_size_Injected(ref Vector2 value) { }

	// RVA: 0x8DAD36C Offset: 0x8DAD36C VA: 0x8DAD36C
	private void get_color_Injected(out Color ret) { }

	// RVA: 0x8DAD444 Offset: 0x8DAD444 VA: 0x8DAD444
	private void set_color_Injected(ref Color value) { }

	// RVA: 0x8DAD934 Offset: 0x8DAD934 VA: 0x8DAD934
	private void Internal_GetSpriteBounds_Injected(SpriteDrawMode mode, out Bounds ret) { }
}
