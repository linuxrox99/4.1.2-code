using System;
using System.IO;
using UnityEngine;

namespace EB
{
	// Token: 0x0200006A RID: 106
	public static class FileSystem
	{
		// Token: 0x060003D1 RID: 977 RVA: 0x00012808 File Offset: 0x00010A08
		public static decimal GetAvailableSpaceInBytes(string PathOnDrive)
		{
			int num = 0;
			foreach (DriveInfo driveInfo in DriveInfo.GetDrives())
			{
				if (PathOnDrive.StartsWith(driveInfo.Name) && driveInfo.Name.Length >= num)
				{
					num = driveInfo.Name.Length;
					AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.os.StatFs", new object[] { driveInfo.Name });
					int num2 = androidJavaObject.Call<int>("getAvailableBlocks", new object[0]);
					int num3 = androidJavaObject.Call<int>("getBlockSize", new object[0]);
					return num2 * num3;
				}
			}
			return 0m;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000128C8 File Offset: 0x00010AC8
		public static decimal GetAvailableSpaceInBytes(DriveInfo drive)
		{
			return FileSystem.GetAvailableSpaceInBytes(drive.Name);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x000128D8 File Offset: 0x00010AD8
		public static DriveInfo[] GetDrives()
		{
			return DriveInfo.GetDrives();
		}
	}
}
