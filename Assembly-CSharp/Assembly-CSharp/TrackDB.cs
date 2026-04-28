using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200024D RID: 589
public class TrackDB
{
	// Token: 0x06000FEC RID: 4076 RVA: 0x0005E604 File Offset: 0x0005C804
	static TrackDB()
	{
		TrackDB.Initialize();
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x0005E618 File Offset: 0x0005C818
	public static void Initialize()
	{
		TrackDB.LoadMetaData();
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x0005E620 File Offset: 0x0005C820
	public static void LoadMetaData()
	{
		TextAsset textAsset = Assets.Load("Bundles/environments/trackdb", typeof(TextAsset)) as TextAsset;
		object obj = JSON.Parse(textAsset.text);
		List<TrackDB.TrackMetaData> list = null;
		if (Serialization.Deserialize<List<TrackDB.TrackMetaData>>(Dot.Array("tmt", obj, null), ref list))
		{
			foreach (TrackDB.TrackMetaData trackMetaData in list)
			{
				if (!trackMetaData.trackId.Equals(string.Empty))
				{
					TrackDB._trackMetaDataDicById[trackMetaData.trackId] = trackMetaData;
				}
			}
		}
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x0005E6E4 File Offset: 0x0005C8E4
	public static TrackDB.TrackMetaData GetTrackMetaData(string trackId)
	{
		TrackDB.TrackMetaData trackMetaData = null;
		if (TrackDB._trackMetaDataDicById.TryGetValue(trackId, out trackMetaData))
		{
			return trackMetaData;
		}
		return null;
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x0005E708 File Offset: 0x0005C908
	public static string GetTrackPrefabPath(string trackId)
	{
		TrackDB.TrackMetaData trackMetaData = TrackDB.GetTrackMetaData(trackId);
		if (trackMetaData != null)
		{
			return trackMetaData.trackPrefabPath;
		}
		return string.Empty;
	}

	// Token: 0x04000E8C RID: 3724
	public const string TRACK_METADATA_TAG = "tmt";

	// Token: 0x04000E8D RID: 3725
	private static Dictionary<string, TrackDB.TrackMetaData> _trackMetaDataDicById = new Dictionary<string, TrackDB.TrackMetaData>();

	// Token: 0x0200024E RID: 590
	[global::EB.Serializable]
	public class TrackMetaData
	{
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x0005E738 File Offset: 0x0005C938
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(this.trackId);
				}
				return this._hash;
			}
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0005E768 File Offset: 0x0005C968
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0005E770 File Offset: 0x0005C970
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000E8E RID: 3726
		[global::EB.Serializable(Tag = "ti")]
		public string trackId;

		// Token: 0x04000E8F RID: 3727
		[global::EB.Serializable(Tag = "tpp")]
		public string trackPrefabPath;

		// Token: 0x04000E90 RID: 3728
		private int _hash;
	}
}
