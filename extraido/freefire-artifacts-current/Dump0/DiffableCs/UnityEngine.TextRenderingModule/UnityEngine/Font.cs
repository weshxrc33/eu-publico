// Dll : UnityEngine.TextRenderingModule.dll
// Namespace: UnityEngine
[StaticAccessor("TextRenderingPrivate")]
[NativeHeader(<HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , )]
[NativeHeader(m_Materials = , nullReferenceDelegate = , Center = , arithmeticDelegate = , circles = , willRenderCanvases = , nullReferenceDelegate = , AvoidPlayerColliders = , ioDelegate = , invalidCastDelegate = , <Header>k__BackingField = , <HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , colliders = , swigCPtr = , nullReferenceDelegate = , m_Materials = , nullReferenceDelegate = , Center = , arithmeticDelegate = , circles = , willRenderCanvases = , nullReferenceDelegate = , DoubleColon = , , <HasExplicitThis>k__BackingField = , swigCMemOwn = , argumentNullDelegate = , swigCPtr = , nullReferenceDelegate = , m_Materials = , nullReferenceDelegate = , <Name>k__BackingField = , willRenderCanvases = , nullReferenceDelegate = , )]
public sealed class Font : Object // TypeDefIndex: 44440
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<Font> textureRebuilt; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private Font.FontTextureRebuildCallback m_FontTextureRebuildCallback; // 0x18

	// Properties
	public Material material { get; set; }
	public string[] fontNames { get; set; }
	public bool dynamic { get; }
	public int ascent { get; }
	public int fontSize { get; }
	public CharacterInfo[] characterInfo { get; set; }
	[NativeProperty("LineSpacing", false)]
	public int lineHeight { get; }
	[Obsolete("Font.textureRebuildCallback has been deprecated. Use Font.textureRebuilt instead.")]
	public Font.FontTextureRebuildCallback textureRebuildCallback { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E3316C Offset: 0x8E3316C VA: 0x8E3316C
	public static void add_textureRebuilt(Action<Font> value) { }

	[CompilerGenerated]
	// RVA: 0x8E3323C Offset: 0x8E3323C VA: 0x8E3323C
	public static void remove_textureRebuilt(Action<Font> value) { }

	[CompilerGenerated]
	// RVA: 0x8E3330C Offset: 0x8E3330C VA: 0x8E3330C
	private void add_m_FontTextureRebuildCallback(Font.FontTextureRebuildCallback value) { }

	[CompilerGenerated]
	// RVA: 0x8E333B0 Offset: 0x8E333B0 VA: 0x8E333B0
	private void remove_m_FontTextureRebuildCallback(Font.FontTextureRebuildCallback value) { }

	// RVA: 0x8E33454 Offset: 0x8E33454 VA: 0x8E33454
	public Material get_material() { }

	// RVA: 0x8E334A4 Offset: 0x8E334A4 VA: 0x8E334A4
	public void set_material(Material value) { }

	// RVA: 0x8E33508 Offset: 0x8E33508 VA: 0x8E33508
	public string[] get_fontNames() { }

	// RVA: 0x8E33558 Offset: 0x8E33558 VA: 0x8E33558
	public void set_fontNames(string[] value) { }

	// RVA: 0x8E335BC Offset: 0x8E335BC VA: 0x8E335BC
	public bool get_dynamic() { }

	// RVA: 0x8E3360C Offset: 0x8E3360C VA: 0x8E3360C
	public int get_ascent() { }

	// RVA: 0x8E3365C Offset: 0x8E3365C VA: 0x8E3365C
	public int get_fontSize() { }

	[FreeFunction("TextRenderingPrivate::GetFontCharacterInfo", HasExplicitThis = true)]
	// RVA: 0x8E336AC Offset: 0x8E336AC VA: 0x8E336AC
	public CharacterInfo[] get_characterInfo() { }

	[FreeFunction("TextRenderingPrivate::SetFontCharacterInfo", HasExplicitThis = true)]
	// RVA: 0x8E336FC Offset: 0x8E336FC VA: 0x8E336FC
	public void set_characterInfo(CharacterInfo[] value) { }

	// RVA: 0x8E33760 Offset: 0x8E33760 VA: 0x8E33760
	public int get_lineHeight() { }

	// RVA: 0x8E337B0 Offset: 0x8E337B0 VA: 0x8E337B0
	public Font.FontTextureRebuildCallback get_textureRebuildCallback() { }

	// RVA: 0x8E337B8 Offset: 0x8E337B8 VA: 0x8E337B8
	public void set_textureRebuildCallback(Font.FontTextureRebuildCallback value) { }

	// RVA: 0x8E337C0 Offset: 0x8E337C0 VA: 0x8E337C0
	public void .ctor() { }

	// RVA: 0x8E338F0 Offset: 0x8E338F0 VA: 0x8E338F0
	public void .ctor(string name) { }

	// RVA: 0x8E33A7C Offset: 0x8E33A7C VA: 0x8E33A7C
	private void .ctor(string[] names, int size) { }

	// RVA: 0x8E33BB4 Offset: 0x8E33BB4 VA: 0x8E33BB4
	public static Font CreateDynamicFontFromOSFont(string fontname, int size) { }

	// RVA: 0x8E33D00 Offset: 0x8E33D00 VA: 0x8E33D00
	public static Font CreateDynamicFontFromOSFont(string[] fontnames, int size) { }

	[RequiredByNativeCode]
	// RVA: 0x8E33E04 Offset: 0x8E33E04 VA: 0x8E33E04
	internal static void InvokeTextureRebuilt_Internal(Font font) { }

	// RVA: 0x8E33EA0 Offset: 0x8E33EA0 VA: 0x8E33EA0
	public static int GetMaxVertsForString(string str) { }

	// RVA: 0x8E33EC0 Offset: 0x8E33EC0 VA: 0x8E33EC0
	internal static Font GetDefault() { }

	// RVA: 0x8E33F00 Offset: 0x8E33F00 VA: 0x8E33F00
	public bool HasCharacter(char c) { }

	// RVA: 0x8E33F64 Offset: 0x8E33F64 VA: 0x8E33F64
	private bool HasCharacter(int c) { }

	// RVA: 0x8E33FC8 Offset: 0x8E33FC8 VA: 0x8E33FC8
	public static string[] GetOSInstalledFontNames() { }

	// RVA: 0x8E34008 Offset: 0x8E34008 VA: 0x8E34008
	public static string[] GetPathsToOSFonts() { }

	// RVA: 0x8E3388C Offset: 0x8E3388C VA: 0x8E3388C
	private static void Internal_CreateFont(Font self, string name) { }

	// RVA: 0x8E33A18 Offset: 0x8E33A18 VA: 0x8E33A18
	private static void Internal_CreateFontFromPath(Font self, string fontPath) { }

	// RVA: 0x8E33B48 Offset: 0x8E33B48 VA: 0x8E33B48
	private static void Internal_CreateDynamicFont(Font self, string[] _names, int size) { }

	[FreeFunction("TextRenderingPrivate::GetCharacterInfo", HasExplicitThis = true)]
	// RVA: 0x8E34048 Offset: 0x8E34048 VA: 0x8E34048
	public bool GetCharacterInfo(char ch, out CharacterInfo info, int size, FontStyle style) { }

	[ExcludeFromDocs]
	// RVA: 0x8E340D0 Offset: 0x8E340D0 VA: 0x8E340D0
	public bool GetCharacterInfo(char ch, out CharacterInfo info, int size) { }

	[ExcludeFromDocs]
	// RVA: 0x8E34158 Offset: 0x8E34158 VA: 0x8E34158
	public bool GetCharacterInfo(char ch, out CharacterInfo info) { }

	// RVA: 0x8E341D4 Offset: 0x8E341D4 VA: 0x8E341D4
	public void RequestCharactersInTexture(string characters, int size, FontStyle style) { }

	[ExcludeFromDocs]
	// RVA: 0x8E34254 Offset: 0x8E34254 VA: 0x8E34254
	public void RequestCharactersInTexture(string characters, int size) { }

	[ExcludeFromDocs]
	// RVA: 0x8E342C8 Offset: 0x8E342C8 VA: 0x8E342C8
	public void RequestCharactersInTexture(string characters) { }
}

// Dll : UnityEngine.TextRenderingModule.dll
// Namespace: 
public sealed class FontTextureRebuildCallback : MulticastDelegate // TypeDefIndex: 44439
{

	// Methods

	// RVA: 0x8E34394 Offset: 0x8E34394 VA: 0x8E34394
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8E34434 Offset: 0x8E34434 VA: 0x8E34434 Slot: 13
	public virtual void Invoke();
}
