// Dll : mscorlib.dll
// Namespace: System.Resources
[ComVisible(true)]
[Serializable]
public class ResourceManager // TypeDefIndex: 40960
{

	// Fields
	[Obsolete("call InternalGetResourceSet instead")]
	protected Hashtable ResourceSets; // 0x10
	private Dictionary<string, ResourceSet> _resourceSets; // 0x18
	protected Assembly MainAssembly; // 0x20
	private CultureInfo _neutralResourcesCulture; // 0x28
	private ResourceManager.CultureNameResourceSetPair _lastUsedResourceCache; // 0x30
	private bool UseManifest; // 0x38
	[OptionalField(VersionAdded = 1)]
	private bool UseSatelliteAssem; // 0x39
	[OptionalField]
	private UltimateResourceFallbackLocation _fallbackLoc; // 0x3C
	[OptionalField(VersionAdded = 1)]
	private Assembly _callingAssembly; // 0x40
	[OptionalField(VersionAdded = 4)]
	private RuntimeAssembly m_callingAssembly; // 0x48
	private IResourceGroveler resourceGroveler; // 0x50
	public static readonly int MagicNumber; // 0x0
	public static readonly int HeaderVersionNumber; // 0x4
	private static readonly Type _minResourceSet; // 0x8
	internal static readonly string ResReaderTypeName; // 0x10
	internal static readonly string ResSetTypeName; // 0x18
	internal static readonly string MscorlibName; // 0x20
	internal static readonly int DEBUG; // 0x28

	// Methods

	// RVA: 0x8A61364 Offset: 0x8A61364 VA: 0x8A61364
	private void Init() { }

	// RVA: 0x8A614A0 Offset: 0x8A614A0 VA: 0x8A614A0
	protected void .ctor() { }

	[OnDeserializing]
	// RVA: 0x8A61620 Offset: 0x8A61620 VA: 0x8A61620
	private void OnDeserializing(StreamingContext ctx) { }

	[OnDeserialized]
	// RVA: 0x8A61664 Offset: 0x8A61664 VA: 0x8A61664
	private void OnDeserialized(StreamingContext ctx) { }

	[OnSerializing]
	// RVA: 0x8A618A8 Offset: 0x8A618A8 VA: 0x8A618A8
	private void OnSerializing(StreamingContext ctx) { }

	// RVA: 0x8A6192C Offset: 0x8A6192C VA: 0x8A6192C
	internal static bool CompareNames(string asmTypeName1, string typeName2, AssemblyName asmName2) { }

	// RVA: 0x8A61BC0 Offset: 0x8A61BC0 VA: 0x8A61BC0
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class CultureNameResourceSetPair // TypeDefIndex: 40958
{

	// Methods

	// RVA: 0x8A61598 Offset: 0x8A61598 VA: 0x8A61598
	public void .ctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal class ResourceManagerMediator // TypeDefIndex: 40959
{

	// Fields
	private ResourceManager _rm; // 0x10

	// Methods

	// RVA: 0x8A615A0 Offset: 0x8A615A0 VA: 0x8A615A0
	internal void .ctor(ResourceManager rm) { }
}
