// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CustomTCPieceInfo // TypeDefIndex: 24709
{

	// Fields
	private UIModelBigEvent_CustomTC m_Model; // 0x10
	private uint normal_cdnid; // 0x18
	private uint open_cdnid; // 0x1C
	private string effect_fbx; // 0x20
	[CompilerGenerated]
	private uint <PieceId>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<AwardDesc> <Awards>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <Progress>k__BackingField; // 0x38
	[CompilerGenerated]
	private uint <Consume>k__BackingField; // 0x3C
	[CompilerGenerated]
	private uint <LockCdnId>k__BackingField; // 0x40

	// Properties
	public uint PieceId { get; set; }
	public List<AwardDesc> Awards { get; set; }
	public uint Progress { get; set; }
	public uint Consume { get; set; }
	public uint LockCdnId { get; set; }
	public bool IsCirculateBox { get; }
	public CustomTCPieceInfo.TCPieceState State { get; }

	// Methods

	// RVA: 0x44BA898 Offset: 0x44BA898 VA: 0x44BA898
	public void .ctor(CustomTCRewardDesc item) { }

	[CompilerGenerated]
	// RVA: 0x44BA900 Offset: 0x44BA900 VA: 0x44BA900
	private void set_PieceId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BA908 Offset: 0x44BA908 VA: 0x44BA908
	public uint get_PieceId() { }

	[CompilerGenerated]
	// RVA: 0x44BA910 Offset: 0x44BA910 VA: 0x44BA910
	private void set_Awards(List<AwardDesc> value) { }

	[CompilerGenerated]
	// RVA: 0x44BA918 Offset: 0x44BA918 VA: 0x44BA918
	public List<AwardDesc> get_Awards() { }

	[CompilerGenerated]
	// RVA: 0x44BA920 Offset: 0x44BA920 VA: 0x44BA920
	private void set_Progress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BA928 Offset: 0x44BA928 VA: 0x44BA928
	public uint get_Progress() { }

	[CompilerGenerated]
	// RVA: 0x44BA930 Offset: 0x44BA930 VA: 0x44BA930
	private void set_Consume(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BA938 Offset: 0x44BA938 VA: 0x44BA938
	public uint get_Consume() { }

	[CompilerGenerated]
	// RVA: 0x44BA940 Offset: 0x44BA940 VA: 0x44BA940
	private void set_LockCdnId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x44BA948 Offset: 0x44BA948 VA: 0x44BA948
	public uint get_LockCdnId() { }

	// RVA: 0x44BA950 Offset: 0x44BA950 VA: 0x44BA950
	public bool get_IsCirculateBox() { }

	// RVA: 0x44BA9B8 Offset: 0x44BA9B8 VA: 0x44BA9B8
	public CustomTCPieceInfo.TCPieceState get_State() { }

	// RVA: 0x44BAC4C Offset: 0x44BAC4C VA: 0x44BAC4C
	public uint GetCDNId() { }

	// RVA: 0x44BAA78 Offset: 0x44BAA78 VA: 0x44BAA78
	private bool IsUnclaimed() { }

	// RVA: 0x44BAD58 Offset: 0x44BAD58 VA: 0x44BAD58
	public void SetPieceInfo(CustomTCPieceDesc pieceDesc) { }

	// RVA: 0x44BAE28 Offset: 0x44BAE28 VA: 0x44BAE28
	public void SetProgress(uint progress) { }

	// RVA: 0x44BAE88 Offset: 0x44BAE88 VA: 0x44BAE88
	public ResourceID GetVFXResourceID() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TCPieceState // TypeDefIndex: 24708
{

	// Fields
	public int value__; // 0x0
	public const CustomTCPieceInfo.TCPieceState Locked = 0;
	public const CustomTCPieceInfo.TCPieceState InProgress = 1;
	public const CustomTCPieceInfo.TCPieceState CanClaim = 2;
	public const CustomTCPieceInfo.TCPieceState Opended = 3;
}
