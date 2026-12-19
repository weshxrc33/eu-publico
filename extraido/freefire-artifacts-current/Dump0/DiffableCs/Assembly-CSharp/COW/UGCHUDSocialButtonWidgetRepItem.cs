// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHUDSocialButtonWidgetRepItem // TypeDefIndex: 14013
{

	// Fields
	public const int PROP_ID_PLAYER = -402000;
	public const int PROP_ID_FUNCTIONTYPE = -402001;
	public const int PROP_ID_BUTTONSTYLE = -402002;
	public const int PROP_ID_ALPHA = -402003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnPlayerChangeEvent; // 0x18
	public Action<int> OnFunctionTypeChangeEvent; // 0x20
	public Action<int> OnButtonStyleChangeEvent; // 0x28
	public Action<float> OnAlphaChangeEvent; // 0x30
	[CompilerGenerated]
	private string <Player>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <FunctionType>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <ButtonStyle>k__BackingField; // 0x44
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public string Player { get; set; }
	public int FunctionType { get; set; }
	public int ButtonStyle { get; set; }
	public float Alpha { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724ADCC Offset: 0x724ADCC VA: 0x724ADCC
	public string get_Player() { }

	[CompilerGenerated]
	// RVA: 0x724ADD4 Offset: 0x724ADD4 VA: 0x724ADD4
	private void set_Player(string value) { }

	[CompilerGenerated]
	// RVA: 0x724ADDC Offset: 0x724ADDC VA: 0x724ADDC
	public int get_FunctionType() { }

	[CompilerGenerated]
	// RVA: 0x724ADE4 Offset: 0x724ADE4 VA: 0x724ADE4
	private void set_FunctionType(int value) { }

	[CompilerGenerated]
	// RVA: 0x724ADEC Offset: 0x724ADEC VA: 0x724ADEC
	public int get_ButtonStyle() { }

	[CompilerGenerated]
	// RVA: 0x724ADF4 Offset: 0x724ADF4 VA: 0x724ADF4
	private void set_ButtonStyle(int value) { }

	[CompilerGenerated]
	// RVA: 0x724ADFC Offset: 0x724ADFC VA: 0x724ADFC
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x724AE04 Offset: 0x724AE04 VA: 0x724AE04
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x724AE0C Offset: 0x724AE0C VA: 0x724AE0C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724AE14 Offset: 0x724AE14 VA: 0x724AE14
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724AE1C Offset: 0x724AE1C VA: 0x724AE1C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724B004 Offset: 0x724B004 VA: 0x724B004
	public void OnDestroy() { }

	// RVA: 0x724B12C Offset: 0x724B12C VA: 0x724B12C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
