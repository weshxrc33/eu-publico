// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCRoundInfoHudRepItem // TypeDefIndex: 14102
{

	// Fields
	public const int PROP_ID_TITLE = -370000;
	public const int PROP_ID_SUBTITLE = -370001;
	public const int PROP_ID_BACKGROUNDCOLOR1 = -370002;
	public const int PROP_ID_BACKGROUNDCOLOR2 = -370003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTitleChangeEvent; // 0x18
	public Action<string> OnSubTitleChangeEvent; // 0x20
	public Action<int> OnBackgroundColor1ChangeEvent; // 0x28
	public Action<int> OnBackgroundColor2ChangeEvent; // 0x30
	[CompilerGenerated]
	private string <Title>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <SubTitle>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <BackgroundColor1>k__BackingField; // 0x48
	[CompilerGenerated]
	private int <BackgroundColor2>k__BackingField; // 0x4C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public string Title { get; set; }
	public string SubTitle { get; set; }
	public int BackgroundColor1 { get; set; }
	public int BackgroundColor2 { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7799780 Offset: 0x7799780 VA: 0x7799780
	public string get_Title() { }

	[CompilerGenerated]
	// RVA: 0x7799788 Offset: 0x7799788 VA: 0x7799788
	private void set_Title(string value) { }

	[CompilerGenerated]
	// RVA: 0x7799790 Offset: 0x7799790 VA: 0x7799790
	public string get_SubTitle() { }

	[CompilerGenerated]
	// RVA: 0x7799798 Offset: 0x7799798 VA: 0x7799798
	private void set_SubTitle(string value) { }

	[CompilerGenerated]
	// RVA: 0x77997A0 Offset: 0x77997A0 VA: 0x77997A0
	public int get_BackgroundColor1() { }

	[CompilerGenerated]
	// RVA: 0x77997A8 Offset: 0x77997A8 VA: 0x77997A8
	private void set_BackgroundColor1(int value) { }

	[CompilerGenerated]
	// RVA: 0x77997B0 Offset: 0x77997B0 VA: 0x77997B0
	public int get_BackgroundColor2() { }

	[CompilerGenerated]
	// RVA: 0x77997B8 Offset: 0x77997B8 VA: 0x77997B8
	private void set_BackgroundColor2(int value) { }

	[CompilerGenerated]
	// RVA: 0x77997C0 Offset: 0x77997C0 VA: 0x77997C0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77997C8 Offset: 0x77997C8 VA: 0x77997C8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77997D0 Offset: 0x77997D0 VA: 0x77997D0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77999C8 Offset: 0x77999C8 VA: 0x77999C8
	public void OnDestroy() { }

	// RVA: 0x7799AF0 Offset: 0x7799AF0 VA: 0x7799AF0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
