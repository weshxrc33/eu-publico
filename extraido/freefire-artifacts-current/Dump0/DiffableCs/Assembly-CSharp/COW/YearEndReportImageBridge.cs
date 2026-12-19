// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class YearEndReportImageBridge : WebView.ILocalResProvider // TypeDefIndex: 32050
{

	// Fields
	public const string LocalResCommand = "GetPlayerReportCharacter";
	private const int MaxAvatarCount = 20;
	private const int MaxImageSide = 2048;
	private const int MaxImagePixels = 4194304;
	private const float RequestTimeoutSeconds = 20;
	private const string GeneratedLocalResPathsKey = "YearEndReportLocalResPngPaths";
	private static readonly YearEndReportImageBridge _LocalResProvider; // 0x0

	// Methods

	// RVA: 0x54BD5CC Offset: 0x54BD5CC VA: 0x54BD5CC
	public static void RegisterLocalResProvider() { }

	// RVA: 0x54BDD10 Offset: 0x54BDD10 VA: 0x54BDD10
	public static void UnregisterLocalResProvider() { }

	// RVA: 0x54BDDCC Offset: 0x54BDDCC VA: 0x54BDDCC
	public static void RequestAvatars(string param, int webViewId, string promiseId, Action<int, string, string> complete) { }

	// RVA: 0x54BE0EC Offset: 0x54BE0EC VA: 0x54BE0EC Slot: 4
	public bool ProvideLocalRes(string command, string targetDirectory, string mimeType, string parameters, Action<WebView.ILocalResProvider.Result> complete) { }

	[IteratorStateMachine]
	// RVA: 0x54BDFE8 Offset: 0x54BDFE8 VA: 0x54BDFE8
	private static IEnumerator RequestAvatarsCoroutine(YearEndReportImageBridge.AvatarRequest request, int webViewId, string promiseId, Action<int, string, string> complete) { }

	[IteratorStateMachine]
	// RVA: 0x54BE88C Offset: 0x54BE88C VA: 0x54BE88C
	private static IEnumerator RequestCharacterCoroutine(YearEndReportImageBridge.CharacterRequest request, ulong playerId, string filePath, Action<YearEndReportImageBridge.ImageResult> complete) { }

	// RVA: 0x54BD768 Offset: 0x54BD768 VA: 0x54BD768
	private static void DeprecateObsoleteLocalRes() { }

	// RVA: 0x54BEC70 Offset: 0x54BEC70 VA: 0x54BEC70
	private static void PersistGeneratedLocalResPath(string filePath) { }

	// RVA: 0x54BE9E8 Offset: 0x54BE9E8 VA: 0x54BE9E8
	private static List<string> GetPersistedLocalResPaths() { }

	// RVA: 0x54BEB64 Offset: 0x54BEB64 VA: 0x54BEB64
	private static void SavePersistedLocalResPaths(List<string> paths) { }

	// RVA: 0x54BF0CC Offset: 0x54BF0CC VA: 0x54BF0CC
	private static StringComparison GetPathComparison() { }

	[IteratorStateMachine]
	// RVA: 0x54BF118 Offset: 0x54BF118 VA: 0x54BF118
	private static IEnumerator RequestProfile(ulong playerId, Action<AccountPersonalShowInfo> complete) { }

	// RVA: 0x54BF20C Offset: 0x54BF20C VA: 0x54BF20C
	private static string GetAvatarUrl(uint headPic) { }

	[IDTag(0)]
	// RVA: 0x54BF44C Offset: 0x54BF44C VA: 0x54BF44C
	private static string GetPlatformAvatarUrl(BaseProfileInfo profile) { }

	[IDTag(1)]
	// RVA: 0x54BF548 Offset: 0x54BF548 VA: 0x54BF548
	private static string GetPlatformAvatarUrl(AccountInfoBasic info) { }

	// RVA: 0x54BF6BC Offset: 0x54BF6BC VA: 0x54BF6BC
	private static YearEndReportImageBridge.ImageResult EncodeTexture(ulong playerId, Texture source, int x, int y, int width, int height) { }

	[IteratorStateMachine]
	// RVA: 0x54BFF5C Offset: 0x54BFF5C VA: 0x54BFF5C
	private static IEnumerator RenderCharacter(AccountPersonalShowInfo profile, int width, int height, bool showWeapon, Action<YearEndReportImageBridge.ImageResult> complete) { }

	// RVA: 0x54C0088 Offset: 0x54C0088 VA: 0x54C0088
	private static uint GetShowWeaponSkinId(AccountInfoBasic basicInfo) { }

	// RVA: -1 Offset: -1
	private static bool TryParse<T>(string json, out T result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F8BA0 Offset: 0x79F8BA0 VA: 0x79F8BA0
	|-YearEndReportImageBridge.TryParse<object>
	*/

	// RVA: 0x54BE814 Offset: 0x54BE814 VA: 0x54BE814
	private static bool IsValidSize(int width, int height) { }

	// RVA: 0x54BFDB0 Offset: 0x54BFDB0 VA: 0x54BFDB0
	private static YearEndReportImageBridge.ImageResult Failed(ulong playerId, string errorCode) { }

	// RVA: 0x54C0190 Offset: 0x54C0190 VA: 0x54C0190
	private static YearEndReportImageBridge.AvatarResult FailedAvatar(ulong playerId, string errorCode) { }

	// RVA: 0x54C0264 Offset: 0x54C0264 VA: 0x54C0264
	public void .ctor() { }

	// RVA: 0x54C026C Offset: 0x54C026C VA: 0x54C026C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class AvatarRequest // TypeDefIndex: 32036
{

	// Fields
	public string requestId; // 0x10
	public ulong[] playerIds; // 0x18

	// Methods

	// RVA: 0x54C02D0 Offset: 0x54C02D0 VA: 0x54C02D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class CharacterRequest // TypeDefIndex: 32037
{

	// Fields
	public int width; // 0x10
	public int height; // 0x14
	public bool showWeapon; // 0x18

	// Methods

	// RVA: 0x54C02D8 Offset: 0x54C02D8 VA: 0x54C02D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class ImageResult // TypeDefIndex: 32038
{

	// Fields
	public ulong playerId; // 0x10
	public bool ok; // 0x18
	public string mimeType; // 0x20
	public string filePath; // 0x28
	public string errorCode; // 0x30
	public byte[] imageBytes; // 0x38

	// Methods

	// RVA: 0x54BFE7C Offset: 0x54BFE7C VA: 0x54BFE7C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class AvatarResult // TypeDefIndex: 32039
{

	// Fields
	public ulong playerId; // 0x10
	public bool ok; // 0x18
	public string url; // 0x20
	public string errorCode; // 0x28

	// Methods

	// RVA: 0x54C025C Offset: 0x54C025C VA: 0x54C025C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class AvatarResponse // TypeDefIndex: 32040
{

	// Fields
	public string requestId; // 0x10
	public bool ok; // 0x18
	public YearEndReportImageBridge.AvatarResult[] avatars; // 0x20
	public string errorCode; // 0x28

	// Methods

	// RVA: 0x54BDFE0 Offset: 0x54BDFE0 VA: 0x54BDFE0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 32041
{

	// Fields
	public Action<WebView.ILocalResProvider.Result> complete; // 0x10
	public string mimeType; // 0x18

	// Methods

	// RVA: 0x54BE80C Offset: 0x54BE80C VA: 0x54BE80C
	public void .ctor() { }

	// RVA: 0x54C02E0 Offset: 0x54C02E0 VA: 0x54C02E0
	internal void <ProvideLocalRes>b__0(YearEndReportImageBridge.ImageResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 32042
{

	// Fields
	public List<AccountInfoBasic> accountInfos; // 0x10
	public bool finished; // 0x18

	// Methods

	// RVA: 0x54C0404 Offset: 0x54C0404 VA: 0x54C0404
	public void .ctor() { }

	// RVA: 0x54C040C Offset: 0x54C040C VA: 0x54C040C
	internal void <RequestAvatarsCoroutine>b__0(List<AccountInfoBasic> infos) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 32043
{

	// Fields
	public YearEndReportImageBridge.ImageResult result; // 0x10
	public string filePath; // 0x18

	// Methods

	// RVA: 0x54C043C Offset: 0x54C043C VA: 0x54C043C
	public void .ctor() { }

	// RVA: 0x54C0444 Offset: 0x54C0444 VA: 0x54C0444
	internal void <RequestCharacterCoroutine>b__1(YearEndReportImageBridge.ImageResult value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_1 // TypeDefIndex: 32044
{

	// Fields
	public AccountPersonalShowInfo profile; // 0x10
	public byte[] imageBytes; // 0x18
	public YearEndReportImageBridge.<>c__DisplayClass17_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x54C044C Offset: 0x54C044C VA: 0x54C044C
	public void .ctor() { }

	// RVA: 0x54C0454 Offset: 0x54C0454 VA: 0x54C0454
	internal void <RequestCharacterCoroutine>b__0(AccountPersonalShowInfo value) { }

	// RVA: 0x54C045C Offset: 0x54C045C VA: 0x54C045C
	internal void <RequestCharacterCoroutine>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 32045
{

	// Fields
	public bool finished; // 0x10
	public ulong playerId; // 0x18

	// Methods

	// RVA: 0x54C04E8 Offset: 0x54C04E8 VA: 0x54C04E8
	public void .ctor() { }

	// RVA: 0x54C04F0 Offset: 0x54C04F0 VA: 0x54C04F0
	internal void <RequestProfile>b__0(ulong value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RenderCharacter>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32046
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action<YearEndReportImageBridge.ImageResult> complete; // 0x20
	public AccountPersonalShowInfo profile; // 0x28
	public int width; // 0x30
	public int height; // 0x34
	public bool showWeapon; // 0x38
	private GameObject <shareObject>5__2; // 0x40
	private UIMaleAvatar <avatar>5__3; // 0x48
	private RenderTexture <targetTexture>5__4; // 0x50
	private UIMatchResultShare3D <share3D>5__5; // 0x58
	private int <avatarLayer>5__6; // 0x60
	private float <elapsed>5__7; // 0x64

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x54C005C Offset: 0x54C005C VA: 0x54C005C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x54C0504 Offset: 0x54C0504 VA: 0x54C0504 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x54C0530 Offset: 0x54C0530 VA: 0x54C0530 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x54C1C38 Offset: 0x54C1C38 VA: 0x54C1C38
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x54C1E34 Offset: 0x54C1E34 VA: 0x54C1E34 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x54C1E3C Offset: 0x54C1E3C VA: 0x54C1E3C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x54C1E7C Offset: 0x54C1E7C VA: 0x54C1E7C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RequestAvatarsCoroutine>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32047
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public YearEndReportImageBridge.AvatarRequest request; // 0x20
	private YearEndReportImageBridge.<>c__DisplayClass16_0 <>8__1; // 0x28
	public Action<int, string, string> complete; // 0x30
	public int webViewId; // 0x38
	public string promiseId; // 0x40
	private List<YearEndReportImageBridge.AvatarResult> <results>5__2; // 0x48
	private List<ulong> <orderedIds>5__3; // 0x50
	private ulong <localPlayerId>5__4; // 0x58
	private float <elapsed>5__5; // 0x60

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x54BE990 Offset: 0x54BE990 VA: 0x54BE990
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x54C1E84 Offset: 0x54C1E84 VA: 0x54C1E84 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x54C1E88 Offset: 0x54C1E88 VA: 0x54C1E88 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x54C29AC Offset: 0x54C29AC VA: 0x54C29AC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x54C29B4 Offset: 0x54C29B4 VA: 0x54C29B4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x54C29F4 Offset: 0x54C29F4 VA: 0x54C29F4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RequestCharacterCoroutine>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32048
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string filePath; // 0x20
	public ulong playerId; // 0x28
	private YearEndReportImageBridge.<>c__DisplayClass17_1 <>8__1; // 0x30
	public YearEndReportImageBridge.CharacterRequest request; // 0x38
	public Action<YearEndReportImageBridge.ImageResult> complete; // 0x40
	private YearEndReportImageBridge.<>c__DisplayClass17_0 <>8__2; // 0x48
	private bool <callbackInvoked>5__2; // 0x50
	private Task <saveTask>5__3; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x54BE9BC Offset: 0x54BE9BC VA: 0x54BE9BC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x54C29FC Offset: 0x54C29FC VA: 0x54C29FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x54C2A28 Offset: 0x54C2A28 VA: 0x54C2A28 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x54C32E8 Offset: 0x54C32E8 VA: 0x54C32E8
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x54C33E4 Offset: 0x54C33E4 VA: 0x54C33E4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x54C33EC Offset: 0x54C33EC VA: 0x54C33EC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x54C342C Offset: 0x54C342C VA: 0x54C342C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RequestProfile>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32049
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ulong playerId; // 0x20
	private YearEndReportImageBridge.<>c__DisplayClass23_0 <>8__1; // 0x28
	public Action<AccountPersonalShowInfo> complete; // 0x30
	private UIModelProfile <model>5__2; // 0x38
	private float <elapsed>5__3; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x54BF1E0 Offset: 0x54BF1E0 VA: 0x54BF1E0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x54C3434 Offset: 0x54C3434 VA: 0x54C3434 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x54C3438 Offset: 0x54C3438 VA: 0x54C3438 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x54C3650 Offset: 0x54C3650 VA: 0x54C3650 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x54C3658 Offset: 0x54C3658 VA: 0x54C3658 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x54C3698 Offset: 0x54C3698 VA: 0x54C3698 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
