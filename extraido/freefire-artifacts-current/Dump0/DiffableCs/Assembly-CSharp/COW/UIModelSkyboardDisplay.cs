// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelSkyboardDisplay : UIBaseModel // TypeDefIndex: 27167
{

	// Fields
	public const string HDSKYBOARDDISPLAYGUIDE = "HDSKYBOARDDISPLAYGUIDE_";
	public const string UILobbySkyboardDisplayGuideKey = "UILOBBYSKYBOARDDISPLAYGUIDEKEY_";
	public const string UILobbySkyboardAutoRotateGuideKey = "UILOBBYSKYBOARDAUTOROTATEGUIDEKEY_";
	[CompilerGenerated]
	private uint <SelectedSkyboardSkinID>k__BackingField; // 0x1C
	[CompilerGenerated]
	private bool <GetDataAfterLogin>k__BackingField; // 0x20

	// Properties
	public uint SelectedSkyboardSkinID { get; set; }
	public bool GetDataAfterLogin { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4D16C94 Offset: 0x4D16C94 VA: 0x4D16C94
	public uint get_SelectedSkyboardSkinID() { }

	[CompilerGenerated]
	// RVA: 0x4D16C9C Offset: 0x4D16C9C VA: 0x4D16C9C
	private void set_SelectedSkyboardSkinID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4D16CA4 Offset: 0x4D16CA4 VA: 0x4D16CA4
	public bool get_GetDataAfterLogin() { }

	[CompilerGenerated]
	// RVA: 0x4D16CAC Offset: 0x4D16CAC VA: 0x4D16CAC
	private void set_GetDataAfterLogin(bool value) { }

	// RVA: 0x4D16CB4 Offset: 0x4D16CB4 VA: 0x4D16CB4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D16D14 Offset: 0x4D16D14 VA: 0x4D16D14 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D16D90 Offset: 0x4D16D90 VA: 0x4D16D90
	public void ProcessData(uint SkinID) { }

	// RVA: 0x4D16E68 Offset: 0x4D16E68 VA: 0x4D16E68
	public void RequestSetSkyboardSkinID(uint skinID, bool autoRotate = false) { }

	// RVA: 0x4D170F0 Offset: 0x4D170F0 VA: 0x4D170F0
	public void .ctor() { }

	// RVA: 0x4D170F8 Offset: 0x4D170F8 VA: 0x4D170F8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27166
{

	// Fields
	public static readonly UIModelSkyboardDisplay.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x4D17100 Offset: 0x4D17100 VA: 0x4D17100
	private static void .cctor() { }

	// RVA: 0x4D17164 Offset: 0x4D17164 VA: 0x4D17164
	public void .ctor() { }

	// RVA: 0x4D1716C Offset: 0x4D1716C VA: 0x4D1716C
	internal void <RequestSetSkyboardSkinID>b__14_0(HttpErrorCode errorCode, object res) { }
}
