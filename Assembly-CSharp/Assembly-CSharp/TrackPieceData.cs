using System;
using UnityEngine;

// Token: 0x0200024F RID: 591
public class TrackPieceData : MonoBehaviour
{
	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x0005E794 File Offset: 0x0005C994
	// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x0005E788 File Offset: 0x0005C988
	public string TrackID
	{
		get
		{
			return this._trackId;
		}
		set
		{
			this._trackId = value;
		}
	}

	// Token: 0x170002AA RID: 682
	// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0005E7A8 File Offset: 0x0005C9A8
	// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x0005E79C File Offset: 0x0005C99C
	public float Length
	{
		get
		{
			return this._length;
		}
		set
		{
			this._length = value;
		}
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0005E7BC File Offset: 0x0005C9BC
	// (set) Token: 0x06000FFA RID: 4090 RVA: 0x0005E7B0 File Offset: 0x0005C9B0
	public float AILength
	{
		get
		{
			return this._aiLength;
		}
		set
		{
			this._aiLength = value;
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x06000FFD RID: 4093 RVA: 0x0005E7D0 File Offset: 0x0005C9D0
	// (set) Token: 0x06000FFC RID: 4092 RVA: 0x0005E7C4 File Offset: 0x0005C9C4
	public float Radius
	{
		get
		{
			return this._radius;
		}
		set
		{
			this._radius = value;
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x06000FFF RID: 4095 RVA: 0x0005E7E4 File Offset: 0x0005C9E4
	// (set) Token: 0x06000FFE RID: 4094 RVA: 0x0005E7D8 File Offset: 0x0005C9D8
	public TrackPieceData.TRACK_PIECE_TYPE PieceType
	{
		get
		{
			return this._pieceType;
		}
		set
		{
			this._pieceType = value;
		}
	}

	// Token: 0x04000E91 RID: 3729
	public string _trackId;

	// Token: 0x04000E92 RID: 3730
	public float _length;

	// Token: 0x04000E93 RID: 3731
	public float _aiLength;

	// Token: 0x04000E94 RID: 3732
	public float _radius;

	// Token: 0x04000E95 RID: 3733
	public float _catchupTranslationMultiplier;

	// Token: 0x04000E96 RID: 3734
	public TrackPieceData.TRACK_PIECE_TYPE _pieceType;

	// Token: 0x02000250 RID: 592
	public enum TRACK_PIECE_TYPE
	{
		// Token: 0x04000E98 RID: 3736
		START,
		// Token: 0x04000E99 RID: 3737
		MID,
		// Token: 0x04000E9A RID: 3738
		MID_R90,
		// Token: 0x04000E9B RID: 3739
		MID_L90,
		// Token: 0x04000E9C RID: 3740
		END,
		// Token: 0x04000E9D RID: 3741
		TIRE_SPIKE,
		// Token: 0x04000E9E RID: 3742
		BOLLARD,
		// Token: 0x04000E9F RID: 3743
		MID_R180,
		// Token: 0x04000EA0 RID: 3744
		FLIP_CAR
	}
}
