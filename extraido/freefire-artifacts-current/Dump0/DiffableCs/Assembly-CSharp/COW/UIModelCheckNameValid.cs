// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIModelCheckNameValid : UIBaseModel // TypeDefIndex: 16206
{

	// Fields
	public const uint PropID_DirtyWordCheck = 2;
	public const uint PropID_DirtyWordCheckOtherError = 4;
	public const uint PropID_DirtyPlayerEditDesc = 8;
	public const string NameIsNullOrEmptyKey = "T_41_SY_RENAME_EMPTY";
	public const string NameIsEqualKey = "T_41_SY_RENAME_REPEAT";
	public const string NameLengthIsNotValidKey = "T_41_SY_RENAME_LENGTH";
	public const string NameIsBlockKey = "T_41_SY_RENAME_EMAIL";
	public const string NameIsDigitKey = "T_41_SY_RENAME_NUM";
	public const string NameIsDirtyWordKey = "T_41_SY_RENAME_ILLEGAL";
	public const string NameContainsForbiddenCharacterKey = "BR_NAME_INVALID_CHAR";
	private CSVAsyncDataMap<string, NameForbiddenCharacterData> m_ForbiddenCharacterConfig; // 0x20

	// Methods

	// RVA: 0x1C86C64 Offset: 0x1C86C64 VA: 0x1C86C64 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x1C86CBC Offset: 0x1C86CBC VA: 0x1C86CBC Slot: 4
	public override void Init() { }

	// RVA: 0x1C86EAC Offset: 0x1C86EAC VA: 0x1C86EAC Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x1C86F14 Offset: 0x1C86F14 VA: 0x1C86F14 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x1C86F7C Offset: 0x1C86F7C VA: 0x1C86F7C Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x1C833C8 Offset: 0x1C833C8 VA: 0x1C833C8
	public bool CheckNameIsEqual(string curName, string newName) { }

	// RVA: 0x1C83448 Offset: 0x1C83448 VA: 0x1C83448
	public bool CheckNameLengthIsNotValid(string newName, int minValue = 1, int maxValue = 251724292) { }

	// RVA: 0x1C85A88 Offset: 0x1C85A88 VA: 0x1C85A88
	public bool CheckNameIsBlockLabel(string newName) { }

	// RVA: 0x1C84814 Offset: 0x1C84814 VA: 0x1C84814
	public bool CheckNameIsDigit(string newName) { }

	// RVA: 0x1C8702C Offset: 0x1C8702C VA: 0x1C8702C
	public void CheckContentIsDirtyWord(string content, uint propID) { }

	// RVA: 0x1C87290 Offset: 0x1C87290 VA: 0x1C87290
	public void CheckNameIsDirtyWord(string newName) { }

	// RVA: 0x1C872F8 Offset: 0x1C872F8 VA: 0x1C872F8
	public void CheckPlayerEditDescriptionIsDirtyWord(string newName) { }

	// RVA: 0x1C834D4 Offset: 0x1C834D4 VA: 0x1C834D4
	public bool CheckNameContainsForbiddenCharacter(string newName) { }

	// RVA: 0x1C873A0 Offset: 0x1C873A0 VA: 0x1C873A0
	public void .ctor() { }

	// RVA: 0x1C873A8 Offset: 0x1C873A8 VA: 0x1C873A8
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x1C873B0 Offset: 0x1C873B0 VA: 0x1C873B0
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x1C873B8 Offset: 0x1C873B8 VA: 0x1C873B8
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x1C873C0 Offset: 0x1C873C0 VA: 0x1C873C0
	public void <>iFixBaseProxy_OnCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16204
{

	// Fields
	public static readonly UIModelCheckNameValid.<>c <>9; // 0x0
	public static Func<NameForbiddenCharacterData, string> <>9__12_0; // 0x8

	// Methods

	// RVA: 0x1C873C8 Offset: 0x1C873C8 VA: 0x1C873C8
	private static void .cctor() { }

	// RVA: 0x1C8742C Offset: 0x1C8742C VA: 0x1C8742C
	public void .ctor() { }

	// RVA: 0x1C87434 Offset: 0x1C87434 VA: 0x1C87434
	internal string <Init>b__12_0(NameForbiddenCharacterData value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 16205
{

	// Fields
	public UIModelCheckNameValid <>4__this; // 0x10
	public uint propID; // 0x18

	// Methods

	// RVA: 0x1C87288 Offset: 0x1C87288 VA: 0x1C87288
	public void .ctor() { }

	// RVA: 0x1C8744C Offset: 0x1C8744C VA: 0x1C8744C
	internal void <CheckContentIsDirtyWord>b__0(HttpErrorCode errorCode, object res) { }
}
