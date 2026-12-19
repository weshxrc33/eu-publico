// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCDebuggerOpen_ConnectGS : MonoBehaviour // TypeDefIndex: 14236
{

	// Fields
	public static ulong LastServiceRoomID; // 0x0
	public static bool DirectCntGSMode; // 0x8
	public static bool OnlyRejoin; // 0x9

	// Methods

	// RVA: 0x77CA238 Offset: 0x77CA238 VA: 0x77CA238
	public static UIUGCDebuggerOpen_ConnectGS BeginConnect(string httpIPPort, string mapCDNUrl, long matchid, uint teamid, UGCDebugStartReq req, KLNCPLBIKCL settings, uint activeSkill, int petID, int petSkillID) { }

	// RVA: 0x77CAB38 Offset: 0x77CAB38 VA: 0x77CAB38
	public static void FetchAllMatchInfo(string serverIPPort, Action<List<long>> callback) { }

	[IteratorStateMachine]
	// RVA: 0x77CAC7C Offset: 0x77CAC7C VA: 0x77CAC7C
	private IEnumerator WrapFetchAllMatchInfo(string serverIPPort, List<long> matchIDs, Action<List<long>> callback) { }

	// RVA: 0x77CAD88 Offset: 0x77CAD88 VA: 0x77CAD88
	public static bool LoadGame(string serverAdd, ulong serviceRoomID, string secret, string udpHeadSecret, uint mapid, uint gamemode, uint groupmode, uint resourcelevel, bool isRejoin) { }

	// RVA: 0x77CB0D0 Offset: 0x77CB0D0 VA: 0x77CB0D0
	public static bool LoadOfflineGame(string url, uint mapid, uint gamemode, EditorConnectionMode editorConnectionMode = 0, string workshopCode = "", string originalWorkshopCode = "") { }

	[IteratorStateMachine]
	// RVA: 0x77CA7D4 Offset: 0x77CA7D4 VA: 0x77CA7D4
	public IEnumerator StartReqest(UIUGCDebuggerOpen_ConnectGS.RunGameAction runGameAction, string serverIPPort, ulong accountID, uint mapid, string nickName, uint gamemode, bool isGotoPositionAfterStart, Vector3 gotoPosition, uint[] botCountByTeam, byte[] ugcLevelData, long matchid = 0, string mapCDNUrl = "", List<string> breakpoints, uint groupMode = 0, uint teamIndex = 0, bool isStrictMode = false, uint clientCount = 1, string workshopCode = "", uint activeSkill = 0, int petID = 0, int petSkillID = 0, List<uint> tokensID, List<uint> tokesnNum, List<uint> tokensValidID, uint resourceAllowLevel = 0, uint gemsCount = 0, int isPremium = 0, string localDatabase, string localDatabasePath = "", string iapDebugLocalPath = "", string giftCodeDebugConfigPath = "") { }

	[IteratorStateMachine]
	// RVA: 0x77CB6E0 Offset: 0x77CB6E0 VA: 0x77CB6E0
	public IEnumerator FetchAllMatchInfoCoroutine(string serverIPPort, List<long> matchIDs) { }

	// RVA: 0x77CB7E0 Offset: 0x77CB7E0 VA: 0x77CB7E0
	public static string ConvertPropValue2String(object value) { }

	// RVA: 0x77CC030 Offset: 0x77CC030 VA: 0x77CC030
	public static void SendToGetEntityData(string entityID) { }

	// RVA: 0x77CC30C Offset: 0x77CC30C VA: 0x77CC30C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HTTP_CreateRoomResp // TypeDefIndex: 14231
{

	// Fields
	public int RetCode; // 0x10
	public ulong ServiceRoomID; // 0x18
	public string ServerAddr; // 0x20
	public string ErrorString; // 0x28
	public string[] GiftCodeDebugErrors; // 0x30
	public string Secret; // 0x38
	public string UDPHeadSecret; // 0x40
	public uint MapID; // 0x48
	public uint GameMode; // 0x4C
	public uint GroupMode; // 0x50
	public string GameDataUrl; // 0x58
	public uint ResourceLevel; // 0x60
	public bool IsRejoin; // 0x64

	// Methods

	// RVA: 0x77CC314 Offset: 0x77CC314 VA: 0x77CC314
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class RunGameAction : MulticastDelegate // TypeDefIndex: 14232
{

	// Methods

	// RVA: 0x77CA718 Offset: 0x77CA718 VA: 0x77CA718
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x77CC544 Offset: 0x77CC544 VA: 0x77CC544 Slot: 13
	public virtual bool Invoke(string serverAdd, ulong serviceRoomID, string secret, string udpHeadSecret, uint mapid, uint gamemode, uint groupmode, uint resourceLevel, bool isRejoin);

	// RVA: 0x77CC56C Offset: 0x77CC56C VA: 0x77CC56C Slot: 14
	public virtual IAsyncResult BeginInvoke(string serverAdd, ulong serviceRoomID, string secret, string udpHeadSecret, uint mapid, uint gamemode, uint groupmode, uint resourceLevel, bool isRejoin, AsyncCallback callback, object object);

	// RVA: 0x77CC6D0 Offset: 0x77CC6D0 VA: 0x77CC6D0 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FetchAllMatchInfoCoroutine>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14233
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string serverIPPort; // 0x20
	public List<long> matchIDs; // 0x28
	private UnityWebRequest <www>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x77CB7B4 Offset: 0x77CB7B4 VA: 0x77CB7B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x77CC6FC Offset: 0x77CC6FC VA: 0x77CC6FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x77CC700 Offset: 0x77CC700 VA: 0x77CC700 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x77CCAEC Offset: 0x77CCAEC VA: 0x77CCAEC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x77CCAF4 Offset: 0x77CCAF4 VA: 0x77CCAF4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x77CCB34 Offset: 0x77CCB34 VA: 0x77CCB34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartReqest>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14234
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string serverIPPort; // 0x20
	public byte[] ugcLevelData; // 0x28
	public ulong accountID; // 0x30
	public uint mapid; // 0x38
	public string nickName; // 0x40
	public uint gamemode; // 0x48
	public uint groupMode; // 0x4C
	public uint teamIndex; // 0x50
	public bool isGotoPositionAfterStart; // 0x54
	public Vector3 gotoPosition; // 0x58
	public uint clientCount; // 0x64
	public uint resourceAllowLevel; // 0x68
	public string localDatabase; // 0x70
	public uint[] botCountByTeam; // 0x78
	public long matchid; // 0x80
	public string mapCDNUrl; // 0x88
	public bool isStrictMode; // 0x90
	public string workshopCode; // 0x98
	public uint activeSkill; // 0xA0
	public int petID; // 0xA4
	public int petSkillID; // 0xA8
	public string localDatabasePath; // 0xB0
	public string iapDebugLocalPath; // 0xB8
	public string giftCodeDebugConfigPath; // 0xC0
	public List<string> breakpoints; // 0xC8
	public List<uint> tokensID; // 0xD0
	public List<uint> tokesnNum; // 0xD8
	public List<uint> tokensValidID; // 0xE0
	public uint gemsCount; // 0xE8
	public int isPremium; // 0xEC
	public UIUGCDebuggerOpen_ConnectGS.RunGameAction runGameAction; // 0xF0
	private Uri <url>5__2; // 0xF8
	private UnityWebRequest <www>5__3; // 0x100

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x77CB6B4 Offset: 0x77CB6B4 VA: 0x77CB6B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x77CCB3C Offset: 0x77CCB3C VA: 0x77CCB3C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x77CCB40 Offset: 0x77CCB40 VA: 0x77CCB40 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x77CDDC0 Offset: 0x77CDDC0 VA: 0x77CDDC0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x77CDDC8 Offset: 0x77CDDC8 VA: 0x77CDDC8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x77CDE08 Offset: 0x77CDE08 VA: 0x77CDE08 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WrapFetchAllMatchInfo>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14235
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCDebuggerOpen_ConnectGS <>4__this; // 0x20
	public string serverIPPort; // 0x28
	public List<long> matchIDs; // 0x30
	public Action<List<long>> callback; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x77CDE10 Offset: 0x77CDE10 VA: 0x77CDE10
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x77CDE3C Offset: 0x77CDE3C VA: 0x77CDE3C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x77CDE40 Offset: 0x77CDE40 VA: 0x77CDE40 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x77CDEE8 Offset: 0x77CDEE8 VA: 0x77CDEE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x77CDEF0 Offset: 0x77CDEF0 VA: 0x77CDEF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x77CDF30 Offset: 0x77CDF30 VA: 0x77CDF30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
