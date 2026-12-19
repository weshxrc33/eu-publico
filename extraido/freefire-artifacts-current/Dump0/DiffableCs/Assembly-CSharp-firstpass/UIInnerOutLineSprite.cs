// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/NGUI InnerOutLineSprite")]
[ExecuteInEditMode]
public class UIInnerOutLineSprite : UISprite, IInnerOutLine // TypeDefIndex: 41778
{

	// Fields
	[SerializeField]
	[HideInInspector]
	private Color mLineColor; // 0x218
	[HideInInspector]
	[SerializeField]
	private float mLineWidth; // 0x228
	[HideInInspector]
	[SerializeField]
	private bool mIsOut; // 0x22C
	private static Dictionary<int, Material[]> mCachedLineMaterials; // 0x0
	private int mMatIndex; // 0x230

	// Properties
	private int MaterialIndex { get; }
	public override UIBasicSprite.BlendType ColorOverlay { get; set; }
	public override Material material { get; }

	// Methods

	// RVA: 0x152047C Offset: 0x152047C VA: 0x152047C
	private int get_MaterialIndex() { }

	// RVA: 0x152049C Offset: 0x152049C VA: 0x152049C Slot: 60
	public void EnableInnerOutLine(bool enable) { }

	// RVA: 0x15204E0 Offset: 0x15204E0 VA: 0x15204E0 Slot: 57
	public override UIBasicSprite.BlendType get_ColorOverlay() { }

	// RVA: 0x15204E8 Offset: 0x15204E8 VA: 0x15204E8 Slot: 58
	public override void set_ColorOverlay(UIBasicSprite.BlendType value) { }

	// RVA: 0x1520540 Offset: 0x1520540 VA: 0x1520540 Slot: 37
	public override Material get_material() { }

	// RVA: 0x15209D0 Offset: 0x15209D0 VA: 0x15209D0 Slot: 59
	public override void OnColorOverLayChange() { }

	// RVA: 0x1520CE4 Offset: 0x1520CE4 VA: 0x1520CE4
	public void .ctor() { }

	// RVA: 0x1520D7C Offset: 0x1520D7C VA: 0x1520D7C
	private static void .cctor() { }
}
