// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAIChat : UIBaseModel // TypeDefIndex: 25289
{

	// Fields
	private Dictionary<HMGPJFPFGNN, float> m_DictIdToTeamDamage; // 0x20
	private Dictionary<uint, float> m_DictIdToBeDamaged; // 0x28
	private List<string> m_MyWeapon; // 0x30
	private List<string> m_MyActiveSkill; // 0x38
	private List<string> m_MyPassiveSkill; // 0x40
	private List<string> m_MyPetSkill; // 0x48
	private float m_BeKilledDistance; // 0x50
	private float m_KillingDistance; // 0x54
	private int m_MyKillCount; // 0x58
	private int m_MyDeathCount; // 0x5C
	private int m_MyAssistCount; // 0x60
	private HMGPJFPFGNN m_MyPlayerID; // 0x68
	private string m_PlayerKillMe; // 0x80
	private float m_HeadShotKillRate; // 0x88
	private uint m_IceWallResistDamage; // 0x8C
	private uint m_IceWallUse; // 0x90
	private uint m_RescueTimes; // 0x94
	private uint m_ReviveTeammateTimes; // 0x98
	private uint m_HpAdded; // 0x9C
	private float m_PlayerResistDamgeRate; // 0xA0
	private uint m_ThrowingKillNum; // 0xA4
	private float m_MovingDistance; // 0xA8
	private uint m_ActiveSkillDamage; // 0xAC
	private bool m_IsWeaponGetted; // 0xB0
	private Nullable<bool> isAIFloatingWindowCanShow; // 0xB1
	private Nullable<bool> m_IsUsingOsSpeechRecognition; // 0xB3
	public const int AI_CHAT_DEPTH_COMMON = 60;
	public const int AI_CHAT_DEPTH_COMMON_SPECIAL = 300;
	public const int AI_CHAT_DEPTH_UGC = 300;
	public const int AI_CHAT_DEPTH_UGC_SPECAIL = 2000;
	public const string REQUEST_CHANNEL = "CLIENT";
	public const string REQUEST_USAGE_GROUP_BR = "BR";
	public const string REQUEST_USAGE_GROUP_UGC = "UGC";
	public const string REQUEST_USAGE_GROUP_IN_GAME = "IN_GAME";
	private ulong m_AIChatCanUsageTimeStamp; // 0xB8
	private GIErrorDetail m_AIChatBannedInfo; // 0xC0
	private Dictionary<uint, List<AIAssistantSuggestedQuestionsTableDesc>> m_DictSceneIDToFastChatDataList; // 0xC8

	// Properties
	public bool IsWeaponGetted { get; set; }
	public float BeKilledDistance { get; set; }
	public float KillingDistance { get; set; }
	public int MyKillCount { get; set; }
	public int MyDeathCount { get; set; }
	public int MyAssistCount { get; set; }
	public HMGPJFPFGNN MyPlayerID { get; set; }
	public string PlayerKillMe { get; set; }
	public List<string> MyWeapon { get; }
	public List<string> MyActiveSkill { get; }
	public List<string> MyPassiveSkills { get; }
	public List<string> MyPetSkill { get; }
	public float HeadShotKillRate { get; set; }
	public uint IceWallResistDamage { get; set; }
	public uint IceWallUse { get; set; }
	public uint RescueTimes { get; set; }
	public uint ReviveTeammateTimes { get; set; }
	public uint HpAdded { get; set; }
	public float PlayerResistDamgeRate { get; set; }
	public uint ThrowingKillNum { get; set; }
	public float MovingDistance { get; set; }
	public uint ActiveSkillDamage { get; set; }
	public bool IsAIFloatingWindowCanShow { get; }
	public bool IsUsingOsSpeechRecognition { get; }
	public bool IsCustomRoomOpen { get; }
	public ulong AIChatCanUsageTimeStamp { get; set; }
	public GIErrorDetail AIChatBannedInfo { get; set; }

	// Methods

	// RVA: 0x4620360 Offset: 0x4620360 VA: 0x4620360
	public bool get_IsWeaponGetted() { }

	// RVA: 0x46203B8 Offset: 0x46203B8 VA: 0x46203B8
	public void set_IsWeaponGetted(bool value) { }

	// RVA: 0x4620418 Offset: 0x4620418 VA: 0x4620418
	public float get_BeKilledDistance() { }

	// RVA: 0x4620470 Offset: 0x4620470 VA: 0x4620470
	public void set_BeKilledDistance(float value) { }

	// RVA: 0x46204DC Offset: 0x46204DC VA: 0x46204DC
	public float get_KillingDistance() { }

	// RVA: 0x462053C Offset: 0x462053C VA: 0x462053C
	public void set_KillingDistance(float value) { }

	// RVA: 0x46205A8 Offset: 0x46205A8 VA: 0x46205A8
	public int get_MyKillCount() { }

	// RVA: 0x4620600 Offset: 0x4620600 VA: 0x4620600
	public void set_MyKillCount(int value) { }

	// RVA: 0x4620660 Offset: 0x4620660 VA: 0x4620660
	public int get_MyDeathCount() { }

	// RVA: 0x46206B8 Offset: 0x46206B8 VA: 0x46206B8
	public void set_MyDeathCount(int value) { }

	// RVA: 0x4620718 Offset: 0x4620718 VA: 0x4620718
	public int get_MyAssistCount() { }

	// RVA: 0x4620770 Offset: 0x4620770 VA: 0x4620770
	public void set_MyAssistCount(int value) { }

	// RVA: 0x46207D0 Offset: 0x46207D0 VA: 0x46207D0
	public HMGPJFPFGNN get_MyPlayerID() { }

	// RVA: 0x462083C Offset: 0x462083C VA: 0x462083C
	public void set_MyPlayerID(HMGPJFPFGNN value) { }

	// RVA: 0x46208C8 Offset: 0x46208C8 VA: 0x46208C8
	public string get_PlayerKillMe() { }

	// RVA: 0x4620928 Offset: 0x4620928 VA: 0x4620928
	public void set_PlayerKillMe(string value) { }

	// RVA: 0x4620990 Offset: 0x4620990 VA: 0x4620990
	public List<string> get_MyWeapon() { }

	// RVA: 0x46209E8 Offset: 0x46209E8 VA: 0x46209E8
	public List<string> get_MyActiveSkill() { }

	// RVA: 0x4620A40 Offset: 0x4620A40 VA: 0x4620A40
	public List<string> get_MyPassiveSkills() { }

	// RVA: 0x4620A98 Offset: 0x4620A98 VA: 0x4620A98
	public List<string> get_MyPetSkill() { }

	// RVA: 0x4620AF0 Offset: 0x4620AF0 VA: 0x4620AF0
	public float get_HeadShotKillRate() { }

	// RVA: 0x4620B50 Offset: 0x4620B50 VA: 0x4620B50
	public void set_HeadShotKillRate(float value) { }

	// RVA: 0x4620BBC Offset: 0x4620BBC VA: 0x4620BBC
	public uint get_IceWallResistDamage() { }

	// RVA: 0x4620C1C Offset: 0x4620C1C VA: 0x4620C1C
	public void set_IceWallResistDamage(uint value) { }

	// RVA: 0x4620C7C Offset: 0x4620C7C VA: 0x4620C7C
	public uint get_IceWallUse() { }

	// RVA: 0x4620CDC Offset: 0x4620CDC VA: 0x4620CDC
	public void set_IceWallUse(uint value) { }

	// RVA: 0x4620D3C Offset: 0x4620D3C VA: 0x4620D3C
	public uint get_RescueTimes() { }

	// RVA: 0x4620D9C Offset: 0x4620D9C VA: 0x4620D9C
	public void set_RescueTimes(uint value) { }

	// RVA: 0x4620DFC Offset: 0x4620DFC VA: 0x4620DFC
	public uint get_ReviveTeammateTimes() { }

	// RVA: 0x4620E5C Offset: 0x4620E5C VA: 0x4620E5C
	public void set_ReviveTeammateTimes(uint value) { }

	// RVA: 0x4620EBC Offset: 0x4620EBC VA: 0x4620EBC
	public uint get_HpAdded() { }

	// RVA: 0x4620F1C Offset: 0x4620F1C VA: 0x4620F1C
	public void set_HpAdded(uint value) { }

	// RVA: 0x4620F7C Offset: 0x4620F7C VA: 0x4620F7C
	public float get_PlayerResistDamgeRate() { }

	// RVA: 0x4620FDC Offset: 0x4620FDC VA: 0x4620FDC
	public void set_PlayerResistDamgeRate(float value) { }

	// RVA: 0x4621048 Offset: 0x4621048 VA: 0x4621048
	public uint get_ThrowingKillNum() { }

	// RVA: 0x46210A8 Offset: 0x46210A8 VA: 0x46210A8
	public void set_ThrowingKillNum(uint value) { }

	// RVA: 0x4621108 Offset: 0x4621108 VA: 0x4621108
	public float get_MovingDistance() { }

	// RVA: 0x4621168 Offset: 0x4621168 VA: 0x4621168
	public void set_MovingDistance(float value) { }

	// RVA: 0x46211D4 Offset: 0x46211D4 VA: 0x46211D4
	public uint get_ActiveSkillDamage() { }

	// RVA: 0x4621234 Offset: 0x4621234 VA: 0x4621234
	public void set_ActiveSkillDamage(uint value) { }

	// RVA: 0x4621294 Offset: 0x4621294 VA: 0x4621294
	public bool get_IsAIFloatingWindowCanShow() { }

	// RVA: 0x4621540 Offset: 0x4621540 VA: 0x4621540
	public bool get_IsUsingOsSpeechRecognition() { }

	// RVA: 0x46217EC Offset: 0x46217EC VA: 0x46217EC
	public bool get_IsCustomRoomOpen() { }

	// RVA: 0x4621880 Offset: 0x4621880 VA: 0x4621880
	public ulong get_AIChatCanUsageTimeStamp() { }

	// RVA: 0x46218D8 Offset: 0x46218D8 VA: 0x46218D8
	public void set_AIChatCanUsageTimeStamp(ulong value) { }

	// RVA: 0x4621938 Offset: 0x4621938 VA: 0x4621938
	public GIErrorDetail get_AIChatBannedInfo() { }

	// RVA: 0x4621990 Offset: 0x4621990 VA: 0x4621990
	public void set_AIChatBannedInfo(GIErrorDetail value) { }

	// RVA: 0x46219F8 Offset: 0x46219F8 VA: 0x46219F8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4621A58 Offset: 0x4621A58 VA: 0x4621A58 Slot: 4
	public override void Init() { }

	// RVA: 0x4621ABC Offset: 0x4621ABC VA: 0x4621ABC Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4621B2C Offset: 0x4621B2C VA: 0x4621B2C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4621C00 Offset: 0x4621C00 VA: 0x4621C00
	public void ClearData() { }

	// RVA: 0x4621E98 Offset: 0x4621E98 VA: 0x4621E98
	public bool CorrectMessageContent(string msg, out string result) { }

	// RVA: 0x46220AC Offset: 0x46220AC VA: 0x46220AC
	public object[] GetAIChatPromptData(EAIChatScene sceneType) { }

	// RVA: 0x462372C Offset: 0x462372C VA: 0x462372C
	public string GetAIChatPromptInput(EAIChatPromptInput inputType) { }

	// RVA: 0x4624330 Offset: 0x4624330 VA: 0x4624330
	public void OnUpdatePlayerTotalDamage(HMGPJFPFGNN id, uint newValue) { }

	[IDTag(0)]
	// RVA: 0x4624418 Offset: 0x4624418 VA: 0x4624418
	private List<AIAssistantSuggestedQuestionsTableDesc> GetFastChatDataListBySceneID(uint sceneID) { }

	// RVA: 0x4624510 Offset: 0x4624510 VA: 0x4624510
	public void ProcessAISuggestedQuestionsDesc(List<AIAssistantSuggestedQuestionsTableDesc> fastChatDataList) { }

	[IDTag(1)]
	// RVA: 0x4624888 Offset: 0x4624888 VA: 0x4624888
	public List<AIAssistantSuggestedQuestionsTableDesc> GetFastChatDataListBySceneID(uint sceneID, int num) { }

	// RVA: -1 Offset: -1
	private void Shuffle<T>(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DE9C8 Offset: 0x79DE9C8 VA: 0x79DE9C8
	|-UIModelAIChat.Shuffle<object>
	|
	|-RVA: 0x79DEB40 Offset: 0x79DEB40 VA: 0x79DEB40
	|-UIModelAIChat.Shuffle<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4624AB4 Offset: 0x4624AB4 VA: 0x4624AB4
	public bool IsAIChatEnable() { }

	// RVA: 0x4624BE4 Offset: 0x4624BE4 VA: 0x4624BE4
	public void .ctor() { }

	// RVA: 0x4624DD8 Offset: 0x4624DD8 VA: 0x4624DD8
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4624DE0 Offset: 0x4624DE0 VA: 0x4624DE0
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4624DE8 Offset: 0x4624DE8 VA: 0x4624DE8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
