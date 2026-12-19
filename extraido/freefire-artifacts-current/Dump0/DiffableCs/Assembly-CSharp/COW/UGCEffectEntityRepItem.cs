// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCEffectEntityRepItem // TypeDefIndex: 13971
{

	// Fields
	public const int PROP_ID_EFFECTTYPE = -250000;
	public const int PROP_ID_COLOR = -250001;
	public const int PROP_ID_PLAYSPEED = -250002;
	public const int PROP_ID_SHOWTEXTURE = -250003;
	public const int PROP_ID_DIFFUSEALPHA = -250004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnEffectTypeChangeEvent; // 0x18
	public Action<int> OnColorChangeEvent; // 0x20
	public Action<int> OnPlaySpeedChangeEvent; // 0x28
	public Action<string> OnShowTextureChangeEvent; // 0x30
	[CompilerGenerated]
	private string <EffectType>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <PlaySpeed>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <ShowTexture>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public string EffectType { get; set; }
	public int Color { get; set; }
	public int PlaySpeed { get; set; }
	public string ShowTexture { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCA0CC Offset: 0x6FCA0CC VA: 0x6FCA0CC
	public string get_EffectType() { }

	[CompilerGenerated]
	// RVA: 0x6FCA0D4 Offset: 0x6FCA0D4 VA: 0x6FCA0D4
	private void set_EffectType(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA0DC Offset: 0x6FCA0DC VA: 0x6FCA0DC
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x6FCA0E4 Offset: 0x6FCA0E4 VA: 0x6FCA0E4
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA0EC Offset: 0x6FCA0EC VA: 0x6FCA0EC
	public int get_PlaySpeed() { }

	[CompilerGenerated]
	// RVA: 0x6FCA0F4 Offset: 0x6FCA0F4 VA: 0x6FCA0F4
	private void set_PlaySpeed(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA0FC Offset: 0x6FCA0FC VA: 0x6FCA0FC
	public string get_ShowTexture() { }

	[CompilerGenerated]
	// RVA: 0x6FCA104 Offset: 0x6FCA104 VA: 0x6FCA104
	private void set_ShowTexture(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA10C Offset: 0x6FCA10C VA: 0x6FCA10C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCA114 Offset: 0x6FCA114 VA: 0x6FCA114
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCA11C Offset: 0x6FCA11C VA: 0x6FCA11C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCA320 Offset: 0x6FCA320 VA: 0x6FCA320
	public void OnDestroy() { }

	// RVA: 0x6FCA448 Offset: 0x6FCA448 VA: 0x6FCA448
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
