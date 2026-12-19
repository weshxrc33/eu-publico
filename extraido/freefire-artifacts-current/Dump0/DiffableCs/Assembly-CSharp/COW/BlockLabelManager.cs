// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BlockLabelManager : SingletonModule<BlockLabelManager> // TypeDefIndex: 24746
{

	// Fields
	private UIModelLogin m_ModelLogin; // 0x18
	private string m_SrcText; // 0x20
	private string m_TrimText; // 0x28
	private string m_Text; // 0x30
	private List<string> m_BlockPattern; // 0x38
	private string m_SpecialBlockPattern; // 0x40
	private Regex m_Regex; // 0x48
	private const uint m_LabelTypeNum = 3;
	private const uint m_PhoneNumCount = 8;
	private const string m_TipKey = "BR_ACCOUNT_DIRTY_NAME";
	private HashSet<int> m_PhoneNumSet; // 0x50
	private List<string> m_ChatWebWhiteListLocal; // 0x58

	// Methods

	// RVA: 0x44D4924 Offset: 0x44D4924 VA: 0x44D4924 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44D4F98 Offset: 0x44D4F98 VA: 0x44D4F98 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44D4BE0 Offset: 0x44D4BE0 VA: 0x44D4BE0
	private void ProcessChatWhitelist() { }

	[IDTag(1)]
	// RVA: 0x44D5098 Offset: 0x44D5098 VA: 0x44D5098
	public bool ContainBlockLabel(string text, bool showTip = false) { }

	// RVA: 0x44D56AC Offset: 0x44D56AC VA: 0x44D56AC
	public string GetRapaceText(string text) { }

	[IDTag(0)]
	// RVA: 0x44D54E8 Offset: 0x44D54E8 VA: 0x44D54E8
	private bool ContainBlockLabel(int labelType) { }

	// RVA: 0x44D5B38 Offset: 0x44D5B38 VA: 0x44D5B38
	private bool ContainBlockPhoneNum() { }

	// RVA: 0x44D5858 Offset: 0x44D5858 VA: 0x44D5858
	private void ReplaceBlockLabel(int labelType) { }

	// RVA: 0x44D5334 Offset: 0x44D5334 VA: 0x44D5334
	private bool ContainWhiteList(string msg) { }

	// RVA: 0x44D6038 Offset: 0x44D6038 VA: 0x44D6038
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x44D6168 Offset: 0x44D6168 VA: 0x44D6168
	private string <ReplaceBlockLabel>b__20_0(Match match) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ELabelType // TypeDefIndex: 24744
{

	// Fields
	public int value__; // 0x0
	public const BlockLabelManager.ELabelType Url = 0;
	public const BlockLabelManager.ELabelType Email = 1;
	public const BlockLabelManager.ELabelType PhoneNum = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24745
{

	// Fields
	public static readonly BlockLabelManager.<>c <>9; // 0x0
	public static MatchEvaluator <>9__20_1; // 0x8

	// Methods

	// RVA: 0x44D62B4 Offset: 0x44D62B4 VA: 0x44D62B4
	private static void .cctor() { }

	// RVA: 0x44D6318 Offset: 0x44D6318 VA: 0x44D6318
	public void .ctor() { }

	// RVA: 0x44D6320 Offset: 0x44D6320 VA: 0x44D6320
	internal string <ReplaceBlockLabel>b__20_1(Match match) { }
}
