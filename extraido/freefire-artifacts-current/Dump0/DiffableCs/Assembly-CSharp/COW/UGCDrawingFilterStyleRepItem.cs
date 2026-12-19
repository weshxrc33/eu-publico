// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCDrawingFilterStyleRepItem // TypeDefIndex: 13969
{

	// Fields
	public const int PROP_ID_PENCILSIZE = -482000;
	public const int PROP_ID_PENCILCORRECTION = -482001;
	public const int PROP_ID_PENCILCOLOR = -482002;
	public const int PROP_ID_PAPERCOLOR = -482003;
	public const int PROP_ID_CORNERLOSE = -482004;
	public const int PROP_ID_PAPERTEX = -482005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnPencilSizeChangeEvent; // 0x18
	public Action<float> OnPencilCorrectionChangeEvent; // 0x20
	public Action<int> OnPencilColorChangeEvent; // 0x28
	public Action<int> OnPaperColorChangeEvent; // 0x30
	public Action<float> OnCornerLoseChangeEvent; // 0x38
	public Action<string> OnPaperTexChangeEvent; // 0x40
	[CompilerGenerated]
	private float <PencilSize>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <PencilCorrection>k__BackingField; // 0x4C
	[CompilerGenerated]
	private int <PencilColor>k__BackingField; // 0x50
	[CompilerGenerated]
	private int <PaperColor>k__BackingField; // 0x54
	[CompilerGenerated]
	private float <CornerLose>k__BackingField; // 0x58
	[CompilerGenerated]
	private string <PaperTex>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x68

	// Properties
	public float PencilSize { get; set; }
	public float PencilCorrection { get; set; }
	public int PencilColor { get; set; }
	public int PaperColor { get; set; }
	public float CornerLose { get; set; }
	public string PaperTex { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC974C Offset: 0x6FC974C VA: 0x6FC974C
	public float get_PencilSize() { }

	[CompilerGenerated]
	// RVA: 0x6FC9754 Offset: 0x6FC9754 VA: 0x6FC9754
	private void set_PencilSize(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC975C Offset: 0x6FC975C VA: 0x6FC975C
	public float get_PencilCorrection() { }

	[CompilerGenerated]
	// RVA: 0x6FC9764 Offset: 0x6FC9764 VA: 0x6FC9764
	private void set_PencilCorrection(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC976C Offset: 0x6FC976C VA: 0x6FC976C
	public int get_PencilColor() { }

	[CompilerGenerated]
	// RVA: 0x6FC9774 Offset: 0x6FC9774 VA: 0x6FC9774
	private void set_PencilColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC977C Offset: 0x6FC977C VA: 0x6FC977C
	public int get_PaperColor() { }

	[CompilerGenerated]
	// RVA: 0x6FC9784 Offset: 0x6FC9784 VA: 0x6FC9784
	private void set_PaperColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC978C Offset: 0x6FC978C VA: 0x6FC978C
	public float get_CornerLose() { }

	[CompilerGenerated]
	// RVA: 0x6FC9794 Offset: 0x6FC9794 VA: 0x6FC9794
	private void set_CornerLose(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC979C Offset: 0x6FC979C VA: 0x6FC979C
	public string get_PaperTex() { }

	[CompilerGenerated]
	// RVA: 0x6FC97A4 Offset: 0x6FC97A4 VA: 0x6FC97A4
	private void set_PaperTex(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC97AC Offset: 0x6FC97AC VA: 0x6FC97AC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC97B4 Offset: 0x6FC97B4 VA: 0x6FC97B4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC97BC Offset: 0x6FC97BC VA: 0x6FC97BC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC99F8 Offset: 0x6FC99F8 VA: 0x6FC99F8
	public void OnDestroy() { }

	// RVA: 0x6FC9B40 Offset: 0x6FC9B40 VA: 0x6FC9B40
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
