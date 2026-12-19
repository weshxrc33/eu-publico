// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class OpenUrl // TypeDefIndex: 27593
{

	// Fields
	private const string PLACEHOLDER_FORMAT = "<{0}>";
	private static readonly Dictionary<string, OpenUrl.ReplaceDelegate> Replacements; // 0x0
	private static readonly AES.AESOption aesOption; // 0x8

	// Methods

	// RVA: 0x4E6BB34 Offset: 0x4E6BB34 VA: 0x4E6BB34
	public static string GetEncryptedToken() { }

	// RVA: 0x4E6BC50 Offset: 0x4E6BC50 VA: 0x4E6BC50
	public static string Get(string key) { }

	// RVA: 0x4E6BD98 Offset: 0x4E6BD98 VA: 0x4E6BD98
	public static void Open(string url) { }

	// RVA: 0x4E6C634 Offset: 0x4E6C634 VA: 0x4E6C634
	private static string FilterUrlQuery(string url) { }

	// RVA: 0x4E6D038 Offset: 0x4E6D038 VA: 0x4E6D038
	private static IEnumerable<string> GetWhitelistDomainsForReplacement(string replacement) { }

	// RVA: 0x4E6BF24 Offset: 0x4E6BF24 VA: 0x4E6BF24
	public static string Modify(string url) { }

	// RVA: 0x4E6D13C Offset: 0x4E6D13C VA: 0x4E6D13C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ReplaceDelegate : MulticastDelegate // TypeDefIndex: 27591
{

	// Methods

	// RVA: 0x4E6D860 Offset: 0x4E6D860 VA: 0x4E6D860
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x4E6DA00 Offset: 0x4E6DA00 VA: 0x4E6DA00 Slot: 13
	public virtual string Invoke(string url);

	// RVA: 0x4E6DA14 Offset: 0x4E6DA14 VA: 0x4E6DA14 Slot: 14
	public virtual IAsyncResult BeginInvoke(string url, AsyncCallback callback, object object);

	// RVA: 0x4E6DA64 Offset: 0x4E6DA64 VA: 0x4E6DA64 Slot: 15
	public virtual string EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27592
{

	// Fields
	public static readonly OpenUrl.<>c <>9; // 0x0

	// Methods

	// RVA: 0x4E6DA70 Offset: 0x4E6DA70 VA: 0x4E6DA70
	private static void .cctor() { }

	// RVA: 0x4E6DAD4 Offset: 0x4E6DAD4 VA: 0x4E6DAD4
	public void .ctor() { }

	// RVA: 0x4E6DADC Offset: 0x4E6DADC VA: 0x4E6DADC
	internal string <.cctor>b__10_0(string url) { }

	// RVA: 0x4E6DB58 Offset: 0x4E6DB58 VA: 0x4E6DB58
	internal string <.cctor>b__10_1(string url) { }

	// RVA: 0x4E6DBC0 Offset: 0x4E6DBC0 VA: 0x4E6DBC0
	internal string <.cctor>b__10_2(string url) { }

	// RVA: 0x4E6DC3C Offset: 0x4E6DC3C VA: 0x4E6DC3C
	internal string <.cctor>b__10_3(string url) { }

	// RVA: 0x4E6DD10 Offset: 0x4E6DD10 VA: 0x4E6DD10
	internal string <.cctor>b__10_4(string url) { }

	// RVA: 0x4E6DD80 Offset: 0x4E6DD80 VA: 0x4E6DD80
	internal string <.cctor>b__10_5(string url) { }

	// RVA: 0x4E6DDF0 Offset: 0x4E6DDF0 VA: 0x4E6DDF0
	internal string <.cctor>b__10_6(string url) { }
}
