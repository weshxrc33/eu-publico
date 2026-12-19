// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayerHeadHudRepItem // TypeDefIndex: 14083
{

	// Fields
	public const int PROP_ID_MAINCOLOR = -374000;
	public const int PROP_ID_LOSEHPCOLOR = -374001;
	public const int PROP_ID_GAINHPCOLOR = -374002;
	public const int PROP_ID_BACKGRCOLOR = -374003;
	public const int PROP_ID_ALPHA = -374004;
	public const int PROP_ID_SCALE = -374005;
	public const int PROP_ID_PLAYERNAME = -374006;
	public const int PROP_ID_LEVEL = -374007;
	public const int PROP_ID_WIDTH = -374008;
	public const int PROP_ID_FOLLOWTARGET = -374009;
	public const int PROP_ID_OFFSET = -374010;
	public const int PROP_ID_LINESPACING = -374011;
	public const int PROP_ID_TOTALHP = -374012;
	public const int PROP_ID_CURRENTHP = -374013;
	public const int PROP_ID_ISOPENTWEEN = -374014;
	public const int PROP_ID_ISLOCALPOS = -374015;
	public const int PROP_ID_VISIBLEPLAYERS = -374016;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnMainColorChangeEvent; // 0x18
	public Action<int> OnLoseHpColorChangeEvent; // 0x20
	public Action<int> OnGainHpColorChangeEvent; // 0x28
	public Action<int> OnBackGrColorChangeEvent; // 0x30
	public Action<float> OnAlphaChangeEvent; // 0x38
	public Action<Vector3> OnScaleChangeEvent; // 0x40
	public Action<string> OnPlayerNameChangeEvent; // 0x48
	public Action<int> OnLevelChangeEvent; // 0x50
	public Action<int> OnWidthChangeEvent; // 0x58
	public Action<string> OnFollowTargetChangeEvent; // 0x60
	public Action<Vector3> OnOffsetChangeEvent; // 0x68
	public Action<int> OnLineSpacingChangeEvent; // 0x70
	public Action<int> OnTotalHpChangeEvent; // 0x78
	public Action<int> OnCurrentHpChangeEvent; // 0x80
	public Action<bool> OnIsOpenTweenChangeEvent; // 0x88
	public Action<bool> OnIsLocalPosChangeEvent; // 0x90
	public Action<List<object>> OnVisiblePlayersChangeEvent; // 0x98
	[CompilerGenerated]
	private int <MainColor>k__BackingField; // 0xA0
	[CompilerGenerated]
	private int <LoseHpColor>k__BackingField; // 0xA4
	[CompilerGenerated]
	private int <GainHpColor>k__BackingField; // 0xA8
	[CompilerGenerated]
	private int <BackGrColor>k__BackingField; // 0xAC
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0xB0
	[CompilerGenerated]
	private Vector3 <Scale>k__BackingField; // 0xB4
	[CompilerGenerated]
	private string <PlayerName>k__BackingField; // 0xC0
	[CompilerGenerated]
	private int <Level>k__BackingField; // 0xC8
	[CompilerGenerated]
	private int <Width>k__BackingField; // 0xCC
	[CompilerGenerated]
	private string <FollowTarget>k__BackingField; // 0xD0
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0xD8
	[CompilerGenerated]
	private int <LineSpacing>k__BackingField; // 0xE4
	[CompilerGenerated]
	private int <TotalHp>k__BackingField; // 0xE8
	[CompilerGenerated]
	private int <CurrentHp>k__BackingField; // 0xEC
	[CompilerGenerated]
	private bool <IsOpenTween>k__BackingField; // 0xF0
	[CompilerGenerated]
	private bool <IsLocalPos>k__BackingField; // 0xF1
	[CompilerGenerated]
	private List<object> <VisiblePlayers>k__BackingField; // 0xF8
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x100

	// Properties
	public int MainColor { get; set; }
	public int LoseHpColor { get; set; }
	public int GainHpColor { get; set; }
	public int BackGrColor { get; set; }
	public float Alpha { get; set; }
	public Vector3 Scale { get; set; }
	public string PlayerName { get; set; }
	public int Level { get; set; }
	public int Width { get; set; }
	public string FollowTarget { get; set; }
	public Vector3 Offset { get; set; }
	public int LineSpacing { get; set; }
	public int TotalHp { get; set; }
	public int CurrentHp { get; set; }
	public bool IsOpenTween { get; set; }
	public bool IsLocalPos { get; set; }
	public List<object> VisiblePlayers { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777EACC Offset: 0x777EACC VA: 0x777EACC
	public int get_MainColor() { }

	[CompilerGenerated]
	// RVA: 0x777EAD4 Offset: 0x777EAD4 VA: 0x777EAD4
	private void set_MainColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x777EADC Offset: 0x777EADC VA: 0x777EADC
	public int get_LoseHpColor() { }

	[CompilerGenerated]
	// RVA: 0x777EAE4 Offset: 0x777EAE4 VA: 0x777EAE4
	private void set_LoseHpColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x777EAEC Offset: 0x777EAEC VA: 0x777EAEC
	public int get_GainHpColor() { }

	[CompilerGenerated]
	// RVA: 0x777EAF4 Offset: 0x777EAF4 VA: 0x777EAF4
	private void set_GainHpColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x777EAFC Offset: 0x777EAFC VA: 0x777EAFC
	public int get_BackGrColor() { }

	[CompilerGenerated]
	// RVA: 0x777EB04 Offset: 0x777EB04 VA: 0x777EB04
	private void set_BackGrColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x777EB0C Offset: 0x777EB0C VA: 0x777EB0C
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x777EB14 Offset: 0x777EB14 VA: 0x777EB14
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x777EB1C Offset: 0x777EB1C VA: 0x777EB1C
	public Vector3 get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x777EB28 Offset: 0x777EB28 VA: 0x777EB28
	private void set_Scale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777EB34 Offset: 0x777EB34 VA: 0x777EB34
	public string get_PlayerName() { }

	[CompilerGenerated]
	// RVA: 0x777EB3C Offset: 0x777EB3C VA: 0x777EB3C
	private void set_PlayerName(string value) { }

	[CompilerGenerated]
	// RVA: 0x777EB44 Offset: 0x777EB44 VA: 0x777EB44
	public int get_Level() { }

	[CompilerGenerated]
	// RVA: 0x777EB4C Offset: 0x777EB4C VA: 0x777EB4C
	private void set_Level(int value) { }

	[CompilerGenerated]
	// RVA: 0x777EB54 Offset: 0x777EB54 VA: 0x777EB54
	public int get_Width() { }

	[CompilerGenerated]
	// RVA: 0x777EB5C Offset: 0x777EB5C VA: 0x777EB5C
	private void set_Width(int value) { }

	[CompilerGenerated]
	// RVA: 0x777EB64 Offset: 0x777EB64 VA: 0x777EB64
	public string get_FollowTarget() { }

	[CompilerGenerated]
	// RVA: 0x777EB6C Offset: 0x777EB6C VA: 0x777EB6C
	private void set_FollowTarget(string value) { }

	[CompilerGenerated]
	// RVA: 0x777EB74 Offset: 0x777EB74 VA: 0x777EB74
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x777EB80 Offset: 0x777EB80 VA: 0x777EB80
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x777EB8C Offset: 0x777EB8C VA: 0x777EB8C
	public int get_LineSpacing() { }

	[CompilerGenerated]
	// RVA: 0x777EB94 Offset: 0x777EB94 VA: 0x777EB94
	private void set_LineSpacing(int value) { }

	[CompilerGenerated]
	// RVA: 0x777EB9C Offset: 0x777EB9C VA: 0x777EB9C
	public int get_TotalHp() { }

	[CompilerGenerated]
	// RVA: 0x777EBA4 Offset: 0x777EBA4 VA: 0x777EBA4
	private void set_TotalHp(int value) { }

	[CompilerGenerated]
	// RVA: 0x777EBAC Offset: 0x777EBAC VA: 0x777EBAC
	public int get_CurrentHp() { }

	[CompilerGenerated]
	// RVA: 0x777EBB4 Offset: 0x777EBB4 VA: 0x777EBB4
	private void set_CurrentHp(int value) { }

	[CompilerGenerated]
	// RVA: 0x777EBBC Offset: 0x777EBBC VA: 0x777EBBC
	public bool get_IsOpenTween() { }

	[CompilerGenerated]
	// RVA: 0x777EBC4 Offset: 0x777EBC4 VA: 0x777EBC4
	private void set_IsOpenTween(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777EBCC Offset: 0x777EBCC VA: 0x777EBCC
	public bool get_IsLocalPos() { }

	[CompilerGenerated]
	// RVA: 0x777EBD4 Offset: 0x777EBD4 VA: 0x777EBD4
	private void set_IsLocalPos(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777EBDC Offset: 0x777EBDC VA: 0x777EBDC
	public List<object> get_VisiblePlayers() { }

	[CompilerGenerated]
	// RVA: 0x777EBE4 Offset: 0x777EBE4 VA: 0x777EBE4
	private void set_VisiblePlayers(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x777EBEC Offset: 0x777EBEC VA: 0x777EBEC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777EBF4 Offset: 0x777EBF4 VA: 0x777EBF4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777EC00 Offset: 0x777EC00 VA: 0x777EC00
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777EFEC Offset: 0x777EFEC VA: 0x777EFEC
	public void OnDestroy() { }

	// RVA: 0x777F1E4 Offset: 0x777F1E4 VA: 0x777F1E4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
