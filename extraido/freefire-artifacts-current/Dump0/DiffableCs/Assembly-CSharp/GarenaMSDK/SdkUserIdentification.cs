// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public class SdkUserIdentification // TypeDefIndex: 39768
{

	// Fields
	private static SdkUserIdentification sInstance; // 0x0
	private Action<SdkUserIdentification.GoogleUserIdentificationInfo> _GoogleUserIdentificationCallback; // 0x10
	private Action<SdkUserIdentification.AppleUserIdentificationInfo> _AppleUserIdentificationCallback; // 0x18

	// Properties
	public static SdkUserIdentification Instance { get; }

	// Methods

	// RVA: 0x7790D1C Offset: 0x7790D1C VA: 0x7790D1C
	public static SdkUserIdentification get_Instance() { }

	// RVA: 0x7790E5C Offset: 0x7790E5C VA: 0x7790E5C
	private void .ctor() { }

	// RVA: 0x77910B8 Offset: 0x77910B8 VA: 0x77910B8
	public void RequestGoogleUserIdentification(string region, Action<SdkUserIdentification.GoogleUserIdentificationInfo> callback) { }

	// RVA: 0x77911B4 Offset: 0x77911B4 VA: 0x77911B4
	public void RequestAppleUserIdentification(string region, Action<SdkUserIdentification.AppleUserIdentificationInfo> callback) { }

	// RVA: 0x77912F0 Offset: 0x77912F0 VA: 0x77912F0
	public void SetAppleCustomAgeGates(int threshold1, int threshold2 = -1, int threshold3 = -1) { }

	// RVA: 0x77913F8 Offset: 0x77913F8 VA: 0x77913F8
	private void NotifyGoogleUserIdentification(SdkUserIdentification.GoogleUserIdentificationInfo info) { }

	// RVA: 0x7791524 Offset: 0x7791524 VA: 0x7791524
	private void NotifyAppleUserIdentification(SdkUserIdentification.AppleUserIdentificationInfo info) { }

	// RVA: 0x77912C8 Offset: 0x77912C8 VA: 0x77912C8
	private static extern void GarenaMSDK_RequestAppleUserIdentification(string region) { }

	// RVA: 0x77913F4 Offset: 0x77913F4 VA: 0x77913F4
	private static extern void GarenaMSDK_SetAppleCustomAgeGates(int threshold1, int threshold2, int threshold3) { }

	// RVA: 0x7791650 Offset: 0x7791650 VA: 0x7791650
	private static extern void _SetCallback_OnAppleUserIdentification(IntPtr funcPtr) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class VerificationInfo // TypeDefIndex: 39761
{

	// Fields
	public ErrorCode flag; // 0x10
	public VerificationStatus verificationStatus; // 0x14
	public string ageGroup; // 0x18
	public VerifySource verifySource; // 0x20
	public bool hasBoundGuardian; // 0x24

	// Methods

	// RVA: 0x7791654 Offset: 0x7791654 VA: 0x7791654
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class GoogleAgeRangeInfo // TypeDefIndex: 39762
{

	// Fields
	public GoogleAgeVerificationStatus verificationStatus; // 0x10
	public int ageLower; // 0x14
	public int ageUpper; // 0x18

	// Methods

	// RVA: 0x779165C Offset: 0x779165C VA: 0x779165C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class GoogleUserIdentificationInfo // TypeDefIndex: 39763
{

	// Fields
	public ErrorCode flag; // 0x10
	public string errorMsg; // 0x18
	public SdkUserIdentification.VerificationInfo userVerificationInfo; // 0x20
	public SdkUserIdentification.GoogleAgeRangeInfo thirdPartyAgeGroup; // 0x28

	// Methods

	// RVA: 0x7791664 Offset: 0x7791664 VA: 0x7791664
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class AppleUserIdentificationInfo // TypeDefIndex: 39764
{

	// Fields
	public ErrorCode flag; // 0x10
	public string errorMsg; // 0x18
	public SdkUserIdentification.VerificationInfo userVerificationInfo; // 0x20

	// Methods

	// RVA: 0x779166C Offset: 0x779166C VA: 0x779166C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_iOS // TypeDefIndex: 39767
{

	// Fields
	private static SdkUserIdentification.Impl_iOS.OnAppleUserIdentificationCallbackDelegate _OnAppleUserIdentificationDelegate; // 0x0

	// Methods

	// RVA: 0x7790E74 Offset: 0x7790E74 VA: 0x7790E74
	public static void SetupCallbacks() { }

	[MonoPInvokeCallback]
	// RVA: 0x77916C8 Offset: 0x77916C8 VA: 0x77916C8
	private static void _OnAppleUserIdentification(string retJson) { }

	// RVA: 0x7791A54 Offset: 0x7791A54 VA: 0x7791A54
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
private sealed class OnAppleUserIdentificationCallbackDelegate : MulticastDelegate // TypeDefIndex: 39765
{

	// Methods

	// RVA: 0x7791998 Offset: 0x7791998 VA: 0x7791998
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7791B10 Offset: 0x7791B10 VA: 0x7791B10 Slot: 13
	public virtual void Invoke(string retJson);

	// RVA: 0x7791B24 Offset: 0x7791B24 VA: 0x7791B24 Slot: 14
	public virtual IAsyncResult BeginInvoke(string retJson, AsyncCallback callback, object object);

	// RVA: 0x7791B74 Offset: 0x7791B74 VA: 0x7791B74 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 39766
{

	// Fields
	public SdkUserIdentification.AppleUserIdentificationInfo info; // 0x10

	// Methods

	// RVA: 0x7791A4C Offset: 0x7791A4C VA: 0x7791A4C
	public void .ctor() { }

	// RVA: 0x7791B80 Offset: 0x7791B80 VA: 0x7791B80
	internal void <_OnAppleUserIdentification>b__0() { }
}
