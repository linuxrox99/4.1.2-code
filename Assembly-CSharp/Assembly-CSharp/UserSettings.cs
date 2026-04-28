using System;
using System.Collections;
using EB;

// Token: 0x0200020E RID: 526
public class UserSettings
{
	// Token: 0x06000DC7 RID: 3527 RVA: 0x000511D8 File Offset: 0x0004F3D8
	public UserSettings()
	{
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x000511E8 File Offset: 0x0004F3E8
	public UserSettings(string data)
		: this(JSON.Parse(data) as Hashtable)
	{
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x000511FC File Offset: 0x0004F3FC
	public UserSettings(Hashtable obj)
	{
		this._difficulty = (UserSettings.DIFFICULTY)Dot.Integer("usd", obj, 0);
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x06000DCB RID: 3531 RVA: 0x0005122C File Offset: 0x0004F42C
	// (set) Token: 0x06000DCA RID: 3530 RVA: 0x00051220 File Offset: 0x0004F420
	public UserSettings.DIFFICULTY Difficulty
	{
		get
		{
			return this._difficulty;
		}
		set
		{
			this._difficulty = value;
		}
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x00051234 File Offset: 0x0004F434
	public Hashtable ToHashtable()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["usd"] = (int)this._difficulty;
		return hashtable;
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x00051260 File Offset: 0x0004F460
	public string ToJson()
	{
		return JSON.Stringify(this.ToHashtable());
	}

	// Token: 0x04000C53 RID: 3155
	private const string DIFFICULTY_TAG = "usd";

	// Token: 0x04000C54 RID: 3156
	private UserSettings.DIFFICULTY _difficulty = UserSettings.DIFFICULTY.MEDIUM;

	// Token: 0x0200020F RID: 527
	public enum DIFFICULTY
	{
		// Token: 0x04000C56 RID: 3158
		NOVICE,
		// Token: 0x04000C57 RID: 3159
		EASY,
		// Token: 0x04000C58 RID: 3160
		MEDIUM,
		// Token: 0x04000C59 RID: 3161
		HARD,
		// Token: 0x04000C5A RID: 3162
		EXPERT
	}
}
