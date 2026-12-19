// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.U2D
[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlasManager.h")]
[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlas.h")]
[StaticAccessor("GetSpriteAtlasManager()")]
public class SpriteAtlasManager // TypeDefIndex: 42505
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<string, Action<SpriteAtlas>> atlasRequested; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<SpriteAtlas> atlasRegistered; // 0x8

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8DB0508 Offset: 0x8DB0508 VA: 0x8DB0508
	private static bool RequestAtlas(string tag) { }

	[RequiredByNativeCode]
	// RVA: 0x8DB05C8 Offset: 0x8DB05C8 VA: 0x8DB05C8
	private static void PostRegisteredAtlas(SpriteAtlas spriteAtlas) { }

	// RVA: 0x8DB0644 Offset: 0x8DB0644 VA: 0x8DB0644
	internal static void Register(SpriteAtlas spriteAtlas) { }
}
