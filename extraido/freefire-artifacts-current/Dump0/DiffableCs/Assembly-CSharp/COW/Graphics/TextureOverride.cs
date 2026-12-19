// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[ExecuteInEditMode]
public class TextureOverride : MonoBehaviour // TypeDefIndex: 32624
{

	// Fields
	public int materialIndex; // 0x20
	public string[] textureNames; // 0x28
	public string[] texturePaths; // 0x30
	public List<TextureOverride.OverrideMode> overrideModeList; // 0x38
	private MeshRenderer renderer; // 0x40
	private bool needRegistActivityChanged; // 0x48

	// Methods

	// RVA: 0x56ADC30 Offset: 0x56ADC30 VA: 0x56ADC30
	private void Awake() { }

	// RVA: 0x56ADE7C Offset: 0x56ADE7C VA: 0x56ADE7C
	private void Start() { }

	// RVA: 0x56AE094 Offset: 0x56AE094 VA: 0x56AE094
	protected void OnDestroy() { }

	// RVA: 0x56AE1BC Offset: 0x56AE1BC VA: 0x56AE1BC
	public bool NeedRegistToSceneGraphics() { }

	// RVA: 0x56AE2E0 Offset: 0x56AE2E0 VA: 0x56AE2E0
	public Material GetMaterial() { }

	// RVA: 0x56AE034 Offset: 0x56AE034 VA: 0x56AE034
	private void OnActivityChanged() { }

	// RVA: 0x56AE464 Offset: 0x56AE464 VA: 0x56AE464
	public Material ApplyOverrideTextures() { }

	// RVA: 0x56AE9EC Offset: 0x56AE9EC VA: 0x56AE9EC
	private Material SetOverrideTextures(string[] overrideTexPaths) { }

	// RVA: 0x56AED18 Offset: 0x56AED18 VA: 0x56AED18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TextureOverrideType // TypeDefIndex: 32621
{

	// Fields
	public int value__; // 0x0
	public const TextureOverride.TextureOverrideType Type_Snow = 0;
	public const TextureOverride.TextureOverrideType Type_RTShadow = 1;
	public const TextureOverride.TextureOverrideType Type_HD = 2;
	public const TextureOverride.TextureOverrideType Type_RegionActivity = 3;
	public const TextureOverride.TextureOverrideType Type_Dynamic = 4;
	public const TextureOverride.TextureOverrideType Type_Count = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class OverrideMode // TypeDefIndex: 32622
{

	// Fields
	public TextureOverride.TextureOverrideType type; // 0x10
	public string sub_type; // 0x18
	public string[] textureOverridePaths; // 0x20

	// Methods

	// RVA: 0x56AEDA4 Offset: 0x56AEDA4 VA: 0x56AEDA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 32623
{

	// Fields
	public Dictionary<int, int> type_index_map; // 0x10

	// Methods

	// RVA: 0x56ADE74 Offset: 0x56ADE74 VA: 0x56ADE74
	public void .ctor() { }

	// RVA: 0x56AEDAC Offset: 0x56AEDAC VA: 0x56AEDAC
	internal int <Awake>b__0(TextureOverride.OverrideMode mode_a, TextureOverride.OverrideMode mode_b) { }
}
