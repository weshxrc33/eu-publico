// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public class ResourcesAPI // TypeDefIndex: 42403
{

	// Fields
	private static ResourcesAPI s_DefaultAPI; // 0x0
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static ResourcesAPI <overrideAPI>k__BackingField; // 0x8

	// Properties
	internal static ResourcesAPI ActiveAPI { get; }
	public static ResourcesAPI overrideAPI { get; }

	// Methods

	// RVA: 0x8D97700 Offset: 0x8D97700 VA: 0x8D97700
	internal static ResourcesAPI get_ActiveAPI() { }

	[CompilerGenerated]
	// RVA: 0x8D97800 Offset: 0x8D97800 VA: 0x8D97800
	public static ResourcesAPI get_overrideAPI() { }

	// RVA: 0x8D9787C Offset: 0x8D9787C VA: 0x8D9787C
	protected internal void .ctor() { }

	// RVA: 0x8D97884 Offset: 0x8D97884 VA: 0x8D97884 Slot: 4
	protected internal virtual Object[] FindObjectsOfTypeAll(Type systemTypeInstance) { }

	// RVA: 0x8D978D4 Offset: 0x8D978D4 VA: 0x8D978D4 Slot: 5
	protected internal virtual Shader FindShaderByName(string name) { }

	// RVA: 0x8D97924 Offset: 0x8D97924 VA: 0x8D97924 Slot: 6
	protected internal virtual Object Load(string path, Type systemTypeInstance) { }

	// RVA: 0x8D9798C Offset: 0x8D9798C VA: 0x8D9798C Slot: 7
	protected internal virtual ResourceRequest LoadAsync(string path, Type systemTypeInstance) { }

	// RVA: 0x8D97A14 Offset: 0x8D97A14 VA: 0x8D97A14 Slot: 8
	protected internal virtual void UnloadAsset(Object assetToUnload) { }

	// RVA: 0x8D97A64 Offset: 0x8D97A64 VA: 0x8D97A64
	private static void .cctor() { }
}
