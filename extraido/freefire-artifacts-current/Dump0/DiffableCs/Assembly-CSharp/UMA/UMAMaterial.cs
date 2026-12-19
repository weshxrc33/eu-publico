// Dll : Assembly-CSharp.dll
// Namespace: UMA
public class UMAMaterial : ScriptableObject // TypeDefIndex: 1147
{

	// Fields
	public Material material; // 0x18
	public UMAMaterial.MaterialType materialType; // 0x20
	[HideInInspector]
	public bool useSkin; // 0x24
	public UMAMaterial.MaskType maskType; // 0x28
	public UMAMaterial.MaterialChannel[] channels; // 0x30
	private bool validated; // 0x38

	// Methods

	// RVA: 0x1AC4AF8 Offset: 0x1AC4AF8 VA: 0x1AC4AF8
	private void OnEnable() { }

	// RVA: 0x1AC1E28 Offset: 0x1AC1E28 VA: 0x1AC1E28
	public bool Equals(UMAMaterial material) { }

	// RVA: 0x1AC4B24 Offset: 0x1AC4B24 VA: 0x1AC4B24
	public bool ValidateChannels() { }

	// RVA: 0x1AC4BEC Offset: 0x1AC4BEC VA: 0x1AC4BEC
	private bool DoValidateChannels() { }

	// RVA: 0x1AC4C88 Offset: 0x1AC4C88 VA: 0x1AC4C88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MaskType // TypeDefIndex: 1143
{

	// Fields
	public int value__; // 0x0
	public const UMAMaterial.MaskType None = 0;
	public const UMAMaterial.MaskType UseSkin = 1;
	public const UMAMaterial.MaskType ColorMask = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MaterialType // TypeDefIndex: 1144
{

	// Fields
	public int value__; // 0x0
	public const UMAMaterial.MaterialType Atlas = 1;
	public const UMAMaterial.MaterialType NoAtlas = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ChannelType // TypeDefIndex: 1145
{

	// Fields
	public int value__; // 0x0
	public const UMAMaterial.ChannelType Texture = 0;
	public const UMAMaterial.ChannelType NormalMap = 1;
	public const UMAMaterial.ChannelType MaterialColor = 2;
	public const UMAMaterial.ChannelType TintedTexture = 3;
	public const UMAMaterial.ChannelType DiffuseTexture = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MaterialChannel // TypeDefIndex: 1146
{

	// Fields
	public UMAMaterial.ChannelType channelType; // 0x10
	public RenderTextureFormat textureFormat; // 0x14
	public string materialPropertyName; // 0x18
	private int _materialPropertyID; // 0x20

	// Properties
	public int materialPropertyID { get; }

	// Methods

	// RVA: 0x1ABE0D8 Offset: 0x1ABE0D8 VA: 0x1ABE0D8
	public int get_materialPropertyID() { }

	// RVA: 0x1AC4C98 Offset: 0x1AC4C98 VA: 0x1AC4C98
	public void .ctor() { }
}
