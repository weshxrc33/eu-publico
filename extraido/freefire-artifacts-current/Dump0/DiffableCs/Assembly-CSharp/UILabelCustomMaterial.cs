// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[RequireComponent]
public class UILabelCustomMaterial : MonoBehaviour // TypeDefIndex: 880
{

	// Fields
	public bool addMode; // 0x20
	public Texture detailTex; // 0x28
	public Vector2 detailTilling; // 0x30
	public Vector2 detailPanner; // 0x38
	[ColorUsage(true, true)]
	public Color color; // 0x40
	private Material fontMaterial; // 0x50
	private Vector3 posTemp; // 0x58
	private UILabel label; // 0x68
	private int _LabelPos_ID; // 0x70
	private int _Color_ID; // 0x74
	private int _rFontSize_ID; // 0x78
	private int _DetailTex_ID; // 0x7C
	private int _DetailPanner_ID; // 0x80

	// Properties
	private int LabelPosID { get; }
	private int ColorID { get; }
	private int rFontSizeID { get; }
	private int DetailTexID { get; }
	private int DetailPannerID { get; }

	// Methods

	// RVA: 0x157E4E8 Offset: 0x157E4E8 VA: 0x157E4E8
	private int get_LabelPosID() { }

	// RVA: 0x157E558 Offset: 0x157E558 VA: 0x157E558
	private int get_ColorID() { }

	// RVA: 0x157E5C8 Offset: 0x157E5C8 VA: 0x157E5C8
	private int get_rFontSizeID() { }

	// RVA: 0x157E638 Offset: 0x157E638 VA: 0x157E638
	private int get_DetailTexID() { }

	// RVA: 0x157E6A8 Offset: 0x157E6A8 VA: 0x157E6A8
	private int get_DetailPannerID() { }

	// RVA: 0x157E718 Offset: 0x157E718 VA: 0x157E718
	private void Start() { }

	// RVA: 0x157EB90 Offset: 0x157EB90 VA: 0x157EB90
	private void OnEnable() { }

	// RVA: 0x157ED10 Offset: 0x157ED10 VA: 0x157ED10
	private void OnDisable() { }

	// RVA: 0x157EDF4 Offset: 0x157EDF4 VA: 0x157EDF4
	public void OnCustomMaterialRender(Material mat) { }

	// RVA: 0x157E940 Offset: 0x157E940 VA: 0x157E940
	private void SetMaterialProperty(Material mat) { }

	// RVA: 0x157F00C Offset: 0x157F00C VA: 0x157F00C
	public void .ctor() { }
}
