// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINIP26SYSPhotoCapture : MonoBehaviour // TypeDefIndex: 15176
{

	// Fields
	private static Queue<UINIP26SYSPhotoCapture.CaptureRequest> m_CaptureQueue; // 0x0
	private static bool m_IsCapturing; // 0x8
	private static UINIP26SYSPhotoCapture m_CurrentCapture; // 0x10
	private static UINIP26SYSPhotoCapture.CaptureRequest m_CurrentRequest; // 0x18
	private static UINIP26SYSAvatarScreenShotManager m_ScreenShotManager; // 0x20

	// Methods

	// RVA: 0x189DA90 Offset: 0x189DA90 VA: 0x189DA90
	public static void ResetForLogout() { }

	// RVA: 0x189DEA4 Offset: 0x189DEA4 VA: 0x189DEA4
	public static void StartCapture(UINIP26SYSAvatarData avatarData, Action<Texture2D> screenShotAction) { }

	// RVA: 0x189E5E8 Offset: 0x189E5E8 VA: 0x189E5E8
	private void OnDestroy() { }

	// RVA: 0x189DB20 Offset: 0x189DB20 VA: 0x189DB20
	private static void AbortAllCaptures() { }

	// RVA: 0x189E298 Offset: 0x189E298 VA: 0x189E298
	private static void ProcessNextCapture() { }

	// RVA: 0x189E80C Offset: 0x189E80C VA: 0x189E80C
	private static void OnCaptureFinished(UINIP26SYSPhotoCapture.CaptureRequest request, GameObject captureObj, Texture2D texture) { }

	// RVA: 0x189E164 Offset: 0x189E164 VA: 0x189E164
	private static void NotifyRequest(UINIP26SYSPhotoCapture.CaptureRequest request, Texture2D texture) { }

	// RVA: 0x189E720 Offset: 0x189E720 VA: 0x189E720
	private static void DestroyScreenShotManager() { }

	// RVA: 0x189EABC Offset: 0x189EABC VA: 0x189EABC
	public void .ctor() { }

	// RVA: 0x189EAC4 Offset: 0x189EAC4 VA: 0x189EAC4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CaptureRequest // TypeDefIndex: 15174
{

	// Fields
	public UINIP26SYSAvatarData avatarData; // 0x10
	public Action<Texture2D> screenShotAction; // 0x18
	public ulong accountId; // 0x20

	// Methods

	// RVA: 0x189E15C Offset: 0x189E15C VA: 0x189E15C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 15175
{

	// Fields
	public UINIP26SYSPhotoCapture.CaptureRequest request; // 0x10
	public GameObject captureObj; // 0x18

	// Methods

	// RVA: 0x189E804 Offset: 0x189E804 VA: 0x189E804
	public void .ctor() { }

	// RVA: 0x189EB84 Offset: 0x189EB84 VA: 0x189EB84
	internal void <ProcessNextCapture>b__0(Texture2D oTexture) { }
}
