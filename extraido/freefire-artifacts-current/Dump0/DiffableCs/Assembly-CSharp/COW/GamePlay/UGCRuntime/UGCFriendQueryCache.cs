// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCFriendQueryCache // TypeDefIndex: 38447
{

	// Fields
	internal const int MaxOutfitAccounts = 6;
	private const float HttpTimeout = 10;
	private const float QueryTimeout = 30;
	private readonly UGCRuntime m_Runtime; // 0x10
	private readonly ulong m_Owner; // 0x18
	private readonly UIModelFriends m_Friends; // 0x20
	private readonly uint m_Session; // 0x28
	private readonly Dictionary<ulong, UGCFriendQueryCache.Snapshot> m_Cache; // 0x30
	private readonly Dictionary<ulong, UGCFriendQueryCache.Request> m_OutfitPending; // 0x38
	private readonly Dictionary<ulong, UGCFriendQueryCache.Request> m_InfoPending; // 0x40
	private readonly List<UGCFriendQueryCache.OutfitBatch> m_Batches; // 0x48
	private readonly List<UGCFriendQueryCache.BatchRequest> m_OutfitCalls; // 0x50
	private bool m_OutfitUsed; // 0x58
	private UGCFriendQueryCache.FriendRefresh m_Refresh; // 0x60
	private IEnumerator m_Pump; // 0x68
	private bool m_Alive; // 0x70
	private const FDBLGEFGMIB NotFriend = 18;

	// Properties
	private bool Available { get; }

	// Methods

	// RVA: 0x6FE0F30 Offset: 0x6FE0F30 VA: 0x6FE0F30
	public void .ctor(UGCRuntime runtime) { }

	// RVA: 0x6FE11A8 Offset: 0x6FE11A8 VA: 0x6FE11A8
	private bool get_Available() { }

	// RVA: 0x6FE147C Offset: 0x6FE147C VA: 0x6FE147C
	private Nullable<bool> Relation(ulong id) { }

	// RVA: 0x6FE162C Offset: 0x6FE162C VA: 0x6FE162C
	private FriendAccountInfo CompleteInfo(ulong id) { }

	// RVA: 0x6FE17AC Offset: 0x6FE17AC VA: 0x6FE17AC
	public UGCFriendQueryCache.Request Begin(ulong id, bool outfit) { }

	// RVA: 0x6FE1F28 Offset: 0x6FE1F28 VA: 0x6FE1F28
	private static FDBLGEFGMIB ParseAccounts(IList values, List<ulong> accounts) { }

	// RVA: 0x6FE2404 Offset: 0x6FE2404 VA: 0x6FE2404
	public UGCFriendQueryCache.BatchRequest BeginBatch(IList values) { }

	// RVA: 0x6FE344C Offset: 0x6FE344C VA: 0x6FE344C
	private bool TryUseOutfitCall(bool allCached) { }

	// RVA: 0x6FE35AC Offset: 0x6FE35AC VA: 0x6FE35AC
	private bool IsCached(ulong id) { }

	// RVA: 0x6FE2878 Offset: 0x6FE2878 VA: 0x6FE2878
	private void AdvanceOutfitCalls() { }

	// RVA: 0x6FE3B60 Offset: 0x6FE3B60 VA: 0x6FE3B60
	private void CompleteOutfitCall(UGCFriendQueryCache.BatchRequest call) { }

	// RVA: 0x6FE3EF8 Offset: 0x6FE3EF8 VA: 0x6FE3EF8
	private FDBLGEFGMIB BuildOutfitMaps(UGCFriendQueryCache.BatchRequest call, out SimpleMap clothes, out SimpleMap avatars) { }

	// RVA: 0x6FE42D8 Offset: 0x6FE42D8 VA: 0x6FE42D8
	public static EUGCFuncState InvokeBatch(IList values, string status, string clothMap, string avatarMap, StackContext stack) { }

	// RVA: 0x6FE1B98 Offset: 0x6FE1B98 VA: 0x6FE1B98
	private UGCFriendQueryCache.Request Finish(UGCFriendQueryCache.Request request, FDBLGEFGMIB status) { }

	// RVA: 0x6FE1CC8 Offset: 0x6FE1CC8 VA: 0x6FE1CC8
	private void FillInfo(UGCFriendQueryCache.Request request, FriendAccountInfo info) { }

	[IteratorStateMachine]
	// RVA: 0x6FE1E78 Offset: 0x6FE1E78 VA: 0x6FE1E78
	private IEnumerator Pump() { }

	// RVA: 0x6FE4930 Offset: 0x6FE4930 VA: 0x6FE4930
	private void AdvanceQueries(Dictionary<ulong, UGCFriendQueryCache.Request> pending) { }

	// RVA: 0x6FE36B8 Offset: 0x6FE36B8 VA: 0x6FE36B8
	private UGCFriendQueryCache.FriendRefresh RequestFriends() { }

	// RVA: 0x6FE4D4C Offset: 0x6FE4D4C VA: 0x6FE4D4C
	private static void CompleteSource(UGCFriendQueryCache.FriendRefresh refresh, UGCFriendQueryCache.FriendSource source, HttpErrorCode error, object response) { }

	// RVA: 0x6FE4EB8 Offset: 0x6FE4EB8 VA: 0x6FE4EB8
	private void ParseFriends() { }

	// RVA: 0x6FE5288 Offset: 0x6FE5288 VA: 0x6FE5288
	private void SendBatches() { }

	// RVA: 0x6FE5BC0 Offset: 0x6FE5BC0 VA: 0x6FE5BC0
	private void ProcessBatches() { }

	// RVA: 0x6FE2EDC Offset: 0x6FE2EDC VA: 0x6FE2EDC
	private void CancelPending() { }

	// RVA: 0x6FE1300 Offset: 0x6FE1300 VA: 0x6FE1300
	public void Destroy() { }

	// RVA: 0x6FE6410 Offset: 0x6FE6410 VA: 0x6FE6410
	private FDBLGEFGMIB DeliveryStatus(UGCFriendQueryCache.Request request) { }

	// RVA: 0x6FE650C Offset: 0x6FE650C VA: 0x6FE650C
	public static EUGCFuncState Invoke(string uuid, string status, string data, string extra, bool outfit, StackContext stack, string nickname) { }

	// RVA: 0x6FE4770 Offset: 0x6FE4770 VA: 0x6FE4770
	private static void SetIntOutput(StackContext stack, string name, int value) { }

	// RVA: 0x6FE4834 Offset: 0x6FE4834 VA: 0x6FE4834
	private static void SetObjectOutput(StackContext stack, string name, object value) { }

	// RVA: 0x6FE69CC Offset: 0x6FE69CC VA: 0x6FE69CC
	private static TimestampLocString DefaultTime(long timestamp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class Snapshot // TypeDefIndex: 38436
{

	// Fields
	public List<int> Clothes; // 0x10
	public int AvatarID; // 0x18
	public bool HasInfo; // 0x1C
	public int Affinity; // 0x20
	public long LastLoginAt; // 0x28
	public string Nickname; // 0x30

	// Methods

	// RVA: 0x6FE48FC Offset: 0x6FE48FC VA: 0x6FE48FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class Request // TypeDefIndex: 38437
{

	// Fields
	public readonly ulong AccountID; // 0x10
	public readonly bool Outfit; // 0x18
	[CompilerGenerated]
	private bool <Done>k__BackingField; // 0x19
	[CompilerGenerated]
	private FDBLGEFGMIB <Status>k__BackingField; // 0x1C
	internal List<int> Clothes; // 0x20
	internal int AvatarID; // 0x28
	internal int Affinity; // 0x2C
	internal long LastLoginAt; // 0x30
	internal string Nickname; // 0x38
	internal float Deadline; // 0x40
	internal bool Sent; // 0x44
	internal UGCFriendQueryCache.FriendRefresh Refresh; // 0x48

	// Properties
	public bool Done { get; set; }
	public FDBLGEFGMIB Status { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FE6A78 Offset: 0x6FE6A78 VA: 0x6FE6A78
	public bool get_Done() { }

	[CompilerGenerated]
	// RVA: 0x6FE6A80 Offset: 0x6FE6A80 VA: 0x6FE6A80
	internal void set_Done(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FE6A88 Offset: 0x6FE6A88 VA: 0x6FE6A88
	public FDBLGEFGMIB get_Status() { }

	[CompilerGenerated]
	// RVA: 0x6FE6A90 Offset: 0x6FE6A90 VA: 0x6FE6A90
	internal void set_Status(FDBLGEFGMIB value) { }

	// RVA: 0x6FE1B40 Offset: 0x6FE1B40 VA: 0x6FE1B40
	internal void .ctor(ulong accountID, bool outfit) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class FriendSource // TypeDefIndex: 38438
{

	// Fields
	public bool Done; // 0x10
	public AccountFriendRes Response; // 0x18

	// Methods

	// RVA: 0x6FE6A98 Offset: 0x6FE6A98 VA: 0x6FE6A98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal sealed class FriendRefresh // TypeDefIndex: 38439
{

	// Fields
	public uint Version; // 0x10
	public ulong IntimacyVersion; // 0x18
	public float Deadline; // 0x20
	public readonly UGCFriendQueryCache.FriendSource Game; // 0x28
	public readonly UGCFriendQueryCache.FriendSource Platform; // 0x30
	public readonly Dictionary<ulong, FriendAccountInfo> Friends; // 0x38
	public bool Parsed; // 0x40
	public bool Closed; // 0x41

	// Methods

	// RVA: 0x6FE4C5C Offset: 0x6FE4C5C VA: 0x6FE4C5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class OutfitBatch // TypeDefIndex: 38440
{

	// Fields
	public readonly List<UGCFriendQueryCache.Request> Requests; // 0x10
	public float Deadline; // 0x18
	public bool Done; // 0x1C
	public bool Closed; // 0x1D
	public CSBatchGetProfileRes Response; // 0x20
	public HttpErrorCode Error; // 0x28

	// Methods

	// RVA: 0x6FE5B34 Offset: 0x6FE5B34 VA: 0x6FE5B34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BatchRequest // TypeDefIndex: 38441
{

	// Fields
	internal readonly List<ulong> Accounts; // 0x10
	internal readonly List<UGCFriendQueryCache.Request> Requests; // 0x18
	internal UGCFriendQueryCache.FriendRefresh Refresh; // 0x20
	internal float Deadline; // 0x28
	internal bool Started; // 0x2C
	internal bool HasNonFriend; // 0x2D
	[CompilerGenerated]
	private bool <Done>k__BackingField; // 0x2E
	[CompilerGenerated]
	private FDBLGEFGMIB <Status>k__BackingField; // 0x30

	// Properties
	public bool Done { get; set; }
	public FDBLGEFGMIB Status { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FE6AA0 Offset: 0x6FE6AA0 VA: 0x6FE6AA0
	public bool get_Done() { }

	[CompilerGenerated]
	// RVA: 0x6FE6AA8 Offset: 0x6FE6AA8 VA: 0x6FE6AA8
	internal void set_Done(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FE6AB0 Offset: 0x6FE6AB0 VA: 0x6FE6AB0
	public FDBLGEFGMIB get_Status() { }

	[CompilerGenerated]
	// RVA: 0x6FE6AB8 Offset: 0x6FE6AB8 VA: 0x6FE6AB8
	internal void set_Status(FDBLGEFGMIB value) { }

	// RVA: 0x6FE2798 Offset: 0x6FE2798 VA: 0x6FE2798
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 38442
{

	// Fields
	public UGCFriendQueryCache cache; // 0x10
	public UGCFriendQueryCache.BatchRequest call; // 0x18
	public StackContext stack; // 0x20
	public string status; // 0x28
	public string clothMap; // 0x30
	public string avatarMap; // 0x38
	public uint generation; // 0x40
	public UGCRuntime runtime; // 0x48
	public Action deliver; // 0x50

	// Methods

	// RVA: 0x6FE4768 Offset: 0x6FE4768 VA: 0x6FE4768
	public void .ctor() { }

	// RVA: 0x6FE6AC0 Offset: 0x6FE6AC0 VA: 0x6FE6AC0
	internal void <InvokeBatch>b__0() { }

	// RVA: 0x6FE6C58 Offset: 0x6FE6C58 VA: 0x6FE6C58
	internal bool <InvokeBatch>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 38443
{

	// Fields
	public UGCFriendQueryCache.FriendRefresh refresh; // 0x10

	// Methods

	// RVA: 0x6FE4C54 Offset: 0x6FE4C54 VA: 0x6FE4C54
	public void .ctor() { }

	// RVA: 0x6FE6CF4 Offset: 0x6FE6CF4 VA: 0x6FE6CF4
	internal void <RequestFriends>b__0(HttpErrorCode error, object response) { }

	// RVA: 0x6FE6D18 Offset: 0x6FE6D18 VA: 0x6FE6D18
	internal void <RequestFriends>b__1(HttpErrorCode error, object response) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 38444
{

	// Fields
	public UGCFriendQueryCache.OutfitBatch batch; // 0x10

	// Methods

	// RVA: 0x6FE5B2C Offset: 0x6FE5B2C VA: 0x6FE5B2C
	public void .ctor() { }

	// RVA: 0x6FE6D3C Offset: 0x6FE6D3C VA: 0x6FE6D3C
	internal void <SendBatches>b__0(HttpErrorCode error, object response) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 38445
{

	// Fields
	public UGCFriendQueryCache cache; // 0x10
	public UGCFriendQueryCache.Request request; // 0x18
	public StackContext stack; // 0x20
	public string status; // 0x28
	public bool outfit; // 0x30
	public string data; // 0x38
	public string extra; // 0x40
	public string nickname; // 0x48
	public uint generation; // 0x50
	public UGCRuntime runtime; // 0x58
	public Action deliver; // 0x60

	// Methods

	// RVA: 0x6FE69C4 Offset: 0x6FE69C4 VA: 0x6FE69C4
	public void .ctor() { }

	// RVA: 0x6FE6E34 Offset: 0x6FE6E34 VA: 0x6FE6E34
	internal void <Invoke>b__0() { }

	// RVA: 0x6FE7064 Offset: 0x6FE7064 VA: 0x6FE7064
	internal bool <Invoke>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Pump>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38446
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCFriendQueryCache <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6FE4904 Offset: 0x6FE4904 VA: 0x6FE4904
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6FE7100 Offset: 0x6FE7100 VA: 0x6FE7100 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6FE7104 Offset: 0x6FE7104 VA: 0x6FE7104 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6FE73C8 Offset: 0x6FE73C8 VA: 0x6FE73C8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6FE73D0 Offset: 0x6FE73D0 VA: 0x6FE73D0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6FE7410 Offset: 0x6FE7410 VA: 0x6FE7410 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
