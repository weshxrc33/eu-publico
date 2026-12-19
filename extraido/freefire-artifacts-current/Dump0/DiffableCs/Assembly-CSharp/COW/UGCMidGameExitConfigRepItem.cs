// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMidGameExitConfigRepItem // TypeDefIndex: 14048
{

	// Fields
	public const int PROP_ID_TITLE = -396000;
	public const int PROP_ID_CONTENT = -396001;
	public const int PROP_ID_OPTIONS = -396002;
	public const int PROP_ID_SHOWBACKGROUND = -396003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTitleChangeEvent; // 0x18
	public Action<string> OnContentChangeEvent; // 0x20
	public Action<List<object>> OnOptionsChangeEvent; // 0x28
	public Action<bool> OnShowBackgroundChangeEvent; // 0x30
	[CompilerGenerated]
	private string <Title>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <Content>k__BackingField; // 0x40
	[CompilerGenerated]
	private List<object> <Options>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <ShowBackground>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x58

	// Properties
	public string Title { get; set; }
	public string Content { get; set; }
	public List<object> Options { get; set; }
	public bool ShowBackground { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7255C28 Offset: 0x7255C28 VA: 0x7255C28
	public string get_Title() { }

	[CompilerGenerated]
	// RVA: 0x7255C30 Offset: 0x7255C30 VA: 0x7255C30
	private void set_Title(string value) { }

	[CompilerGenerated]
	// RVA: 0x7255C38 Offset: 0x7255C38 VA: 0x7255C38
	public string get_Content() { }

	[CompilerGenerated]
	// RVA: 0x7255C40 Offset: 0x7255C40 VA: 0x7255C40
	private void set_Content(string value) { }

	[CompilerGenerated]
	// RVA: 0x7255C48 Offset: 0x7255C48 VA: 0x7255C48
	public List<object> get_Options() { }

	[CompilerGenerated]
	// RVA: 0x7255C50 Offset: 0x7255C50 VA: 0x7255C50
	private void set_Options(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7255C58 Offset: 0x7255C58 VA: 0x7255C58
	public bool get_ShowBackground() { }

	[CompilerGenerated]
	// RVA: 0x7255C60 Offset: 0x7255C60 VA: 0x7255C60
	private void set_ShowBackground(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7255C68 Offset: 0x7255C68 VA: 0x7255C68
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7255C70 Offset: 0x7255C70 VA: 0x7255C70
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7255C78 Offset: 0x7255C78 VA: 0x7255C78
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7255E80 Offset: 0x7255E80 VA: 0x7255E80
	public void OnDestroy() { }

	// RVA: 0x7255FA8 Offset: 0x7255FA8 VA: 0x7255FA8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
