using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200017E RID: 382
	public class ObbManager
	{
		// Token: 0x06000B63 RID: 2915 RVA: 0x00033988 File Offset: 0x00031B88
		public ObbManager(decimal expectedObbSize = 0)
		{
			this.ExpectedObbSize = expectedObbSize;
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00033998 File Offset: 0x00031B98
		// (set) Token: 0x06000B65 RID: 2917 RVA: 0x000339A0 File Offset: 0x00031BA0
		public string Error { get; private set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x000339AC File Offset: 0x00031BAC
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x000339B4 File Offset: 0x00031BB4
		public Action<string> ProgessCallback { get; set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x000339C0 File Offset: 0x00031BC0
		// (set) Token: 0x06000B69 RID: 2921 RVA: 0x000339C8 File Offset: 0x00031BC8
		public Action<string, decimal> SpaceCallback { get; set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x000339D4 File Offset: 0x00031BD4
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x000339DC File Offset: 0x00031BDC
		public bool IsMounted { get; private set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x000339E8 File Offset: 0x00031BE8
		private string BasePath
		{
			get
			{
				return Path.Combine(Application.persistentDataPath, "Content");
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000339FC File Offset: 0x00031BFC
		public Coroutine Check()
		{
			return Coroutines.Run(this.DoCheck());
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00033A0C File Offset: 0x00031C0C
		private IEnumerator DoCheck()
		{
			this.Error = string.Empty;
			this.IsMounted = false;
			this.Notify(Localizer.GetString("ID_SPARX_CONTENT_CHECKING"));
			yield return 1;
			if (!GooglePlayDownloader.RunningOnAndroid())
			{
				yield break;
			}
			string expPath = GooglePlayDownloader.GetExpansionFilePath();
			if (string.IsNullOrEmpty(expPath))
			{
				this.Error = "ID_SPARX_OBB_ERROR";
				yield break;
			}
			string mainPath = GooglePlayDownloader.GetMainOBBPath(expPath);
			Debug.Log(string.Concat(new string[] { "Ext Folder: '", expPath, "', Main Obb: '", mainPath, "'" }));
			if (string.IsNullOrEmpty(mainPath))
			{
				decimal size = FileSystem.GetAvailableSpaceInBytes(expPath);
				if (!(size > this.ExpectedObbSize))
				{
					Debug.LogError(string.Concat(new object[] { "ObbManager > Not Enough disk space: ", expPath, ", size: ", size, "/", this.ExpectedObbSize }));
					this.Error = "ID_SPARX_CONTENT_FAILED_EXTRACT";
					yield break;
				}
				Debug.Log(string.Concat(new object[] { "ObbManager > disk space availbity: ", expPath, ", size: ", size, "/", this.ExpectedObbSize }));
				Debug.Log("Fetching main OBB to " + mainPath);
				GooglePlayDownloader.FetchOBB();
				yield return new WaitForSeconds(3f);
			}
			mainPath = GooglePlayDownloader.GetMainOBBPath(expPath);
			Debug.Log("Main OBB Path: " + mainPath, new object[0]);
			if (string.IsNullOrEmpty(mainPath))
			{
				Debug.Log("Failed to download OBB");
				this.Error = "ID_SPARX_CONTENT_FAILED";
				yield break;
			}
			try
			{
				if (Directory.Exists(this.BasePath))
				{
					Directory.Delete(this.BasePath, true);
				}
			}
			catch
			{
			}
			this.IsMounted = true;
			Debug.Log("Main Path: " + mainPath);
			Loader.OverridePath("jar:file://" + mainPath + "!/");
			yield break;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00033A28 File Offset: 0x00031C28
		private void Notify(string txt)
		{
			if (this.ProgessCallback != null)
			{
				this.ProgessCallback(txt);
			}
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00033A44 File Offset: 0x00031C44
		private void NotifySpace(string path, decimal size)
		{
			if (this.SpaceCallback != null)
			{
				this.SpaceCallback(path, size);
			}
		}

		// Token: 0x040006A4 RID: 1700
		private decimal ExpectedObbSize;
	}
}
