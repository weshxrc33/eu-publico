// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIMaskEffectSprite : UIEffectSprite // TypeDefIndex: 39382
{

	// Fields
	[SerializeField]
	[HideInInspector]
	private Shader mShader; // 0x238
	private Material mMaterial; // 0x240
	private static Dictionary<int, Dictionary<int, Material>> mCachedAtlasMaterials; // 0x0

	// Properties
	public override Material material { get; }

	// Methods

	// RVA: 0x72ED990 Offset: 0x72ED990 VA: 0x72ED990 Slot: 37
	public override Material get_material() { }

	// RVA: 0x72EDD48 Offset: 0x72EDD48 VA: 0x72EDD48
	public void .ctor() { }

	// RVA: 0x72EDDFC Offset: 0x72EDDFC VA: 0x72EDDFC
	private static void .cctor() { }
}
