// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/Atlas")]
public class UIAtlas : MonoBehaviour // TypeDefIndex: 41736
{

	// Fields
	[HideInInspector]
	[SerializeField]
	private Material material; // 0x20
	[HideInInspector]
	[SerializeField]
	private List<UISpriteData> mSprites; // 0x28
	[SerializeField]
	[HideInInspector]
	private float mPixelSize; // 0x30
	[SerializeField]
	[HideInInspector]
	private UIAtlas mReplacement; // 0x38
	private int mPMA; // 0x40
	private Dictionary<string, int> mSpriteIndices; // 0x48
	public bool IsCDNMaterial; // 0x50
	private static readonly int kAlphaTexId; // 0x0
	public static bool EnableGuardMissingMaterialPropertyGet; // 0x4

	// Properties
	public Material spriteMaterial { get; set; }
	public bool premultipliedAlpha { get; }
	public List<UISpriteData> spriteList { get; set; }
	public Texture texture { get; }
	public Texture alphaTexture { get; }
	public float pixelSize { get; set; }
	public UIAtlas replacement { get; set; }

	// Methods

	// RVA: 0x15001C0 Offset: 0x15001C0 VA: 0x15001C0
	public Material get_spriteMaterial() { }

	// RVA: 0x1500270 Offset: 0x1500270 VA: 0x1500270
	public void set_spriteMaterial(Material value) { }

	// RVA: 0x15007A8 Offset: 0x15007A8 VA: 0x15007A8
	public bool get_premultipliedAlpha() { }

	// RVA: 0x15009BC Offset: 0x15009BC VA: 0x15009BC
	public List<UISpriteData> get_spriteList() { }

	// RVA: 0x1500BBC Offset: 0x1500BBC VA: 0x1500BBC
	public void set_spriteList(List<UISpriteData> value) { }

	// RVA: 0x1500C78 Offset: 0x1500C78 VA: 0x1500C78
	public Texture get_texture() { }

	// RVA: 0x1500D88 Offset: 0x1500D88 VA: 0x1500D88
	public Texture get_alphaTexture() { }

	// RVA: 0x1500FE8 Offset: 0x1500FE8 VA: 0x1500FE8
	public float get_pixelSize() { }

	// RVA: 0x1501098 Offset: 0x1501098 VA: 0x1501098
	public void set_pixelSize(float value) { }

	// RVA: 0x1501194 Offset: 0x1501194 VA: 0x1501194
	public UIAtlas get_replacement() { }

	// RVA: 0x150119C Offset: 0x150119C VA: 0x150119C
	public void set_replacement(UIAtlas value) { }

	// RVA: 0x15013A4 Offset: 0x15013A4 VA: 0x15013A4
	public UISpriteData GetSprite(string name) { }

	// RVA: 0x1501790 Offset: 0x1501790 VA: 0x1501790
	public string GetRandomSprite(string startsWith) { }

	// RVA: 0x150169C Offset: 0x150169C VA: 0x150169C
	public void MarkSpriteListAsChanged() { }

	// RVA: 0x1501ADC Offset: 0x1501ADC VA: 0x1501ADC
	public void SortAlphabetically() { }

	// RVA: 0x1501C04 Offset: 0x1501C04 VA: 0x1501C04
	public BetterList<string> GetListOfSprites() { }

	// RVA: 0x1501E60 Offset: 0x1501E60 VA: 0x1501E60
	public BetterList<string> GetListOfSprites(string match) { }

	// RVA: 0x150225C Offset: 0x150225C VA: 0x150225C
	private bool References(UIAtlas atlas) { }

	// RVA: 0x150236C Offset: 0x150236C VA: 0x150236C
	public static bool CheckIfRelated(UIAtlas a, UIAtlas b) { }

	// RVA: 0x15003AC Offset: 0x15003AC VA: 0x15003AC
	public void MarkAsChanged() { }

	// RVA: 0x1500B18 Offset: 0x1500B18 VA: 0x1500B18
	private bool Upgrade() { }

	// RVA: 0x15024D4 Offset: 0x15024D4 VA: 0x15024D4
	public void .ctor() { }

	// RVA: 0x15025C4 Offset: 0x15025C4 VA: 0x15025C4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 41735
{

	// Fields
	public static readonly UIAtlas.<>c <>9; // 0x0
	public static Comparison<UISpriteData> <>9__30_0; // 0x8

	// Methods

	// RVA: 0x150263C Offset: 0x150263C VA: 0x150263C
	private static void .cctor() { }

	// RVA: 0x15026A0 Offset: 0x15026A0 VA: 0x15026A0
	public void .ctor() { }

	// RVA: 0x15026A8 Offset: 0x15026A8 VA: 0x15026A8
	internal int <SortAlphabetically>b__30_0(UISpriteData s1, UISpriteData s2) { }
}
