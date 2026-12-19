// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSkeletonRepItem // TypeDefIndex: 14115
{

	// Fields
	public const int PROP_ID_HEAD = -276000;
	public const int PROP_ID_LEFTARM = -276001;
	public const int PROP_ID_LEFTHAND = -276002;
	public const int PROP_ID_RIGHTARM = -276003;
	public const int PROP_ID_RIGHTHAND = -276004;
	public const int PROP_ID_BODY = -276005;
	public const int PROP_ID_LEFTLEG = -276006;
	public const int PROP_ID_LEFTFOOT = -276007;
	public const int PROP_ID_RIGHTLEG = -276008;
	public const int PROP_ID_RIGHTFOOT = -276009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnHeadChangeEvent; // 0x18
	public Action<string> OnLeftArmChangeEvent; // 0x20
	public Action<string> OnLeftHandChangeEvent; // 0x28
	public Action<string> OnRightArmChangeEvent; // 0x30
	public Action<string> OnRightHandChangeEvent; // 0x38
	public Action<string> OnBodyChangeEvent; // 0x40
	public Action<string> OnLeftLegChangeEvent; // 0x48
	public Action<string> OnLeftFootChangeEvent; // 0x50
	public Action<string> OnRightLegChangeEvent; // 0x58
	public Action<string> OnRightFootChangeEvent; // 0x60
	[CompilerGenerated]
	private string <Head>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <LeftArm>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <LeftHand>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <RightArm>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <RightHand>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <Body>k__BackingField; // 0x90
	[CompilerGenerated]
	private string <LeftLeg>k__BackingField; // 0x98
	[CompilerGenerated]
	private string <LeftFoot>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <RightLeg>k__BackingField; // 0xA8
	[CompilerGenerated]
	private string <RightFoot>k__BackingField; // 0xB0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB8

	// Properties
	public string Head { get; set; }
	public string LeftArm { get; set; }
	public string LeftHand { get; set; }
	public string RightArm { get; set; }
	public string RightHand { get; set; }
	public string Body { get; set; }
	public string LeftLeg { get; set; }
	public string LeftFoot { get; set; }
	public string RightLeg { get; set; }
	public string RightFoot { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779E590 Offset: 0x779E590 VA: 0x779E590
	public string get_Head() { }

	[CompilerGenerated]
	// RVA: 0x779E598 Offset: 0x779E598 VA: 0x779E598
	private void set_Head(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E5A0 Offset: 0x779E5A0 VA: 0x779E5A0
	public string get_LeftArm() { }

	[CompilerGenerated]
	// RVA: 0x779E5A8 Offset: 0x779E5A8 VA: 0x779E5A8
	private void set_LeftArm(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E5B0 Offset: 0x779E5B0 VA: 0x779E5B0
	public string get_LeftHand() { }

	[CompilerGenerated]
	// RVA: 0x779E5B8 Offset: 0x779E5B8 VA: 0x779E5B8
	private void set_LeftHand(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E5C0 Offset: 0x779E5C0 VA: 0x779E5C0
	public string get_RightArm() { }

	[CompilerGenerated]
	// RVA: 0x779E5C8 Offset: 0x779E5C8 VA: 0x779E5C8
	private void set_RightArm(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E5D0 Offset: 0x779E5D0 VA: 0x779E5D0
	public string get_RightHand() { }

	[CompilerGenerated]
	// RVA: 0x779E5D8 Offset: 0x779E5D8 VA: 0x779E5D8
	private void set_RightHand(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E5E0 Offset: 0x779E5E0 VA: 0x779E5E0
	public string get_Body() { }

	[CompilerGenerated]
	// RVA: 0x779E5E8 Offset: 0x779E5E8 VA: 0x779E5E8
	private void set_Body(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E5F0 Offset: 0x779E5F0 VA: 0x779E5F0
	public string get_LeftLeg() { }

	[CompilerGenerated]
	// RVA: 0x779E5F8 Offset: 0x779E5F8 VA: 0x779E5F8
	private void set_LeftLeg(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E600 Offset: 0x779E600 VA: 0x779E600
	public string get_LeftFoot() { }

	[CompilerGenerated]
	// RVA: 0x779E608 Offset: 0x779E608 VA: 0x779E608
	private void set_LeftFoot(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E610 Offset: 0x779E610 VA: 0x779E610
	public string get_RightLeg() { }

	[CompilerGenerated]
	// RVA: 0x779E618 Offset: 0x779E618 VA: 0x779E618
	private void set_RightLeg(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E620 Offset: 0x779E620 VA: 0x779E620
	public string get_RightFoot() { }

	[CompilerGenerated]
	// RVA: 0x779E628 Offset: 0x779E628 VA: 0x779E628
	private void set_RightFoot(string value) { }

	[CompilerGenerated]
	// RVA: 0x779E630 Offset: 0x779E630 VA: 0x779E630
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779E638 Offset: 0x779E638 VA: 0x779E638
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779E640 Offset: 0x779E640 VA: 0x779E640
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779E99C Offset: 0x779E99C VA: 0x779E99C
	public void OnDestroy() { }

	// RVA: 0x779EB24 Offset: 0x779EB24 VA: 0x779EB24
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
