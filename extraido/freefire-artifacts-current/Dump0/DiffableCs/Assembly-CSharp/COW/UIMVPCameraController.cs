// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMVPCameraController : MonoBehaviour // TypeDefIndex: 17944
{

	// Fields
	[SerializeField]
	public Camera m_MVPCamera; // 0x20
	private bool m_ScreenshotEventRegistered; // 0x28
	private bool m_DisabledForScreenshot; // 0x29

	// Methods

	// RVA: 0x24FCC14 Offset: 0x24FCC14 VA: 0x24FCC14
	public void SetMVPCamera(Camera camera) { }

	// RVA: 0x24FCC7C Offset: 0x24FCC7C VA: 0x24FCC7C
	public void SetMvpCamera() { }

	// RVA: 0x24FD0B4 Offset: 0x24FD0B4 VA: 0x24FD0B4
	public void SetMvpCameraInLobbySocialArea(RenderTexture targetRT) { }

	// RVA: 0x24FD4A8 Offset: 0x24FD4A8 VA: 0x24FD4A8
	public void SetMvpVFXCameraInLobbySocialArea(RenderTexture targetRT) { }

	// RVA: 0x24FD2E4 Offset: 0x24FD2E4 VA: 0x24FD2E4
	private void RegisterScreenshotEvents() { }

	[IDTag(1)]
	// RVA: 0x24FD66C Offset: 0x24FD66C VA: 0x24FD66C
	private void OnScreenshotForMVPCamera(UiScreenshotContext ctx) { }

	[IDTag(0)]
	// RVA: 0x24FD6E0 Offset: 0x24FD6E0 VA: 0x24FD6E0
	private void OnScreenshotForMVPCamera(bool isStart) { }

	// RVA: 0x24FD87C Offset: 0x24FD87C VA: 0x24FD87C
	private void OnDestroy() { }

	// RVA: 0x24FCDEC Offset: 0x24FCDEC VA: 0x24FCDEC
	public void AddPostEffect() { }

	// RVA: 0x24FDA50 Offset: 0x24FDA50 VA: 0x24FDA50
	public void .ctor() { }
}
