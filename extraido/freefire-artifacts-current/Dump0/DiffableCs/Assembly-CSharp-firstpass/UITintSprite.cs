// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/NGUI TintSprite")]
[ExecuteInEditMode]
public class UITintSprite : UISprite, ITint // TypeDefIndex: 41818
{

	// Fields
	private const string TintShaderName = "BRMobile/ArtVFX/UIFX/Tint";
	private static Dictionary<int, Material[]> mCachedTintMaterials; // 0x0
	private int mMatIndex; // 0x218

	// Properties
	private int MaterialIndex { get; }
	public override UIBasicSprite.BlendType ColorOverlay { get; set; }
	public override Material material { get; }

	// Methods

	// RVA: 0x13FDD3C Offset: 0x13FDD3C VA: 0x13FDD3C
	private int get_MaterialIndex() { }

	// RVA: 0x13FDD5C Offset: 0x13FDD5C VA: 0x13FDD5C Slot: 60
	public void EnableTint(bool enable) { }

	// RVA: 0x13FDDA0 Offset: 0x13FDDA0 VA: 0x13FDDA0 Slot: 57
	public override UIBasicSprite.BlendType get_ColorOverlay() { }

	// RVA: 0x13FDDA8 Offset: 0x13FDDA8 VA: 0x13FDDA8 Slot: 58
	public override void set_ColorOverlay(UIBasicSprite.BlendType value) { }

	// RVA: 0x13FDE00 Offset: 0x13FDE00 VA: 0x13FDE00 Slot: 37
	public override Material get_material() { }

	// RVA: 0x13FE28C Offset: 0x13FE28C VA: 0x13FE28C Slot: 59
	public override void OnColorOverLayChange() { }

	// RVA: 0x13FE460 Offset: 0x13FE460 VA: 0x13FE460
	public void .ctor() { }

	// RVA: 0x13FE540 Offset: 0x13FE540 VA: 0x13FE540
	private static void .cctor() { }
}
