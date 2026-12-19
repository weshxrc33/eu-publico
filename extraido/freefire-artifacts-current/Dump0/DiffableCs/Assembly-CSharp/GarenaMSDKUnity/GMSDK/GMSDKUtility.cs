// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDKUnity.GMSDK
internal static class GMSDKUtility // TypeDefIndex: 39557
{

	// Fields
	private const string PASSWORD_CHARACTERS = "0123456789abcdefghijklmnopqrstuvwxyz!@#$%^&*()";

	// Methods

	// RVA: 0x7332A68 Offset: 0x7332A68 VA: 0x7332A68
	public static string GeneratePassword(int length = 64) { }

	// RVA: 0x7332C88 Offset: 0x7332C88 VA: 0x7332C88
	public static string Digest_SHA256(string template) { }

	// RVA: 0x7332F60 Offset: 0x7332F60 VA: 0x7332F60
	public static string MakeUrlParameters(Dictionary<string, string> data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39556
{

	// Fields
	public static readonly GMSDKUtility.<>c <>9; // 0x0
	public static Func<byte, string> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x73332AC Offset: 0x73332AC VA: 0x73332AC
	private static void .cctor() { }

	// RVA: 0x7333310 Offset: 0x7333310 VA: 0x7333310
	public void .ctor() { }

	// RVA: 0x7333318 Offset: 0x7333318 VA: 0x7333318
	internal string <Digest_SHA256>b__2_0(byte item) { }
}
