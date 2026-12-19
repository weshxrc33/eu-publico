// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelIceWallDisplay : UIBaseModel // TypeDefIndex: 26184
{

	// Fields
	public const string HDICEDISPLAYGUIDE = "HDICEWALLDISPLAYGUIDE_";
	public const string UILobbyIceDisplayGuideKey = "UILOBBYICEWALLDISPLAYGUIDEKEY_";
	public const string UILobbyIceAutoRotateGuideKey = "UILOBBYICEWALLAutoRotateGUIDEKEY_";
	[CompilerGenerated]
	private uint <SelectedIceWallSkinID>k__BackingField; // 0x1C
	[CompilerGenerated]
	private bool <GetDataAfterLogin>k__BackingField; // 0x20

	// Properties
	public uint SelectedIceWallSkinID { get; set; }
	public bool GetDataAfterLogin { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x495BAE0 Offset: 0x495BAE0 VA: 0x495BAE0
	public uint get_SelectedIceWallSkinID() { }

	[CompilerGenerated]
	// RVA: 0x495BAE8 Offset: 0x495BAE8 VA: 0x495BAE8
	private void set_SelectedIceWallSkinID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x495BAF0 Offset: 0x495BAF0 VA: 0x495BAF0
	public bool get_GetDataAfterLogin() { }

	[CompilerGenerated]
	// RVA: 0x495BAF8 Offset: 0x495BAF8 VA: 0x495BAF8
	private void set_GetDataAfterLogin(bool value) { }

	// RVA: 0x495BB00 Offset: 0x495BB00 VA: 0x495BB00 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x495BB60 Offset: 0x495BB60 VA: 0x495BB60 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x495BBDC Offset: 0x495BBDC VA: 0x495BBDC
	public void ProcessData(uint skinID) { }

	// RVA: 0x495BCB4 Offset: 0x495BCB4 VA: 0x495BCB4
	public void RequestSetIceSkinID(uint skinID, bool autorotate = false) { }

	// RVA: 0x495BF34 Offset: 0x495BF34 VA: 0x495BF34
	public void .ctor() { }

	// RVA: 0x495BF3C Offset: 0x495BF3C VA: 0x495BF3C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26183
{

	// Fields
	public static readonly UIModelIceWallDisplay.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x495BF44 Offset: 0x495BF44 VA: 0x495BF44
	private static void .cctor() { }

	// RVA: 0x495BFA8 Offset: 0x495BFA8 VA: 0x495BFA8
	public void .ctor() { }

	// RVA: 0x495BFB0 Offset: 0x495BFB0 VA: 0x495BFB0
	internal void <RequestSetIceSkinID>b__14_0(HttpErrorCode errorCode, object res) { }
}
