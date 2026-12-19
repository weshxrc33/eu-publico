// Dll : UnityEngine.TerrainModule.dll
// Namespace: UnityEngine
[MovedFrom("UnityEngine.Experimental.TerrainAPI")]
public static class TerrainCallbacks // TypeDefIndex: 44445
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static TerrainCallbacks.HeightmapChangedCallback heightmapChanged; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static TerrainCallbacks.TextureChangedCallback textureChanged; // 0x8

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8E2F32C Offset: 0x8E2F32C VA: 0x8E2F32C
	internal static void InvokeHeightmapChangedCallback(TerrainData terrainData, RectInt heightRegion, bool synched) { }

	[RequiredByNativeCode]
	// RVA: 0x8E2F480 Offset: 0x8E2F480 VA: 0x8E2F480
	internal static void InvokeTextureChangedCallback(TerrainData terrainData, string textureName, RectInt texelRegion, bool synched) { }
}

// Dll : UnityEngine.TerrainModule.dll
// Namespace: 
public sealed class HeightmapChangedCallback : MulticastDelegate // TypeDefIndex: 44443
{

	// Methods

	// RVA: 0x8E2F648 Offset: 0x8E2F648 VA: 0x8E2F648
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8E2F704 Offset: 0x8E2F704 VA: 0x8E2F704 Slot: 13
	public virtual void Invoke(Terrain terrain, RectInt heightRegion, bool synched);
}

// Dll : UnityEngine.TerrainModule.dll
// Namespace: 
public sealed class TextureChangedCallback : MulticastDelegate // TypeDefIndex: 44444
{

	// Methods

	// RVA: 0x8E2F7EC Offset: 0x8E2F7EC VA: 0x8E2F7EC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8E2F8A8 Offset: 0x8E2F8A8 VA: 0x8E2F8A8 Slot: 13
	public virtual void Invoke(Terrain terrain, string textureName, RectInt texelRegion, bool synched);
}
