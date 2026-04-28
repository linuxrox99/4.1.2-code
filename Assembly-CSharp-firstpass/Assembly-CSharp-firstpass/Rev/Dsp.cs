using System;
using System.Runtime.InteropServices;
using EB;
using UnityEngine;

namespace Rev
{
	// Token: 0x020002DA RID: 730
	public class Dsp : IDisposable
	{
		// Token: 0x060015AD RID: 5549 RVA: 0x000653EC File Offset: 0x000635EC
		private Dsp(IntPtr handle, IntPtr dataPtr)
		{
			global::EB.Debug.Log("H/W Audio sample rate: " + AudioSettings.outputSampleRate, new object[0]);
			this._raw = handle;
			this._data = dataPtr;
		}

		// Token: 0x060015AF RID: 5551
		[DllImport("rev")]
		private static extern IntPtr REV_Create(int type, IntPtr userData);

		// Token: 0x060015B0 RID: 5552
		[DllImport("rev")]
		private static extern void REV_Destroy(IntPtr raw);

		// Token: 0x060015B1 RID: 5553
		[DllImport("rev")]
		private static extern void REV_Play(IntPtr raw);

		// Token: 0x060015B2 RID: 5554
		[DllImport("rev")]
		private static extern void REV_Stop(IntPtr raw);

		// Token: 0x060015B3 RID: 5555
		[DllImport("rev")]
		private static extern void REV_SetParam(IntPtr raw, int index, float value);

		// Token: 0x060015B4 RID: 5556
		[DllImport("rev")]
		private static extern float REV_GetParam(IntPtr raw, int index);

		// Token: 0x060015B5 RID: 5557
		[DllImport("rev")]
		private static extern void REV_Update(IntPtr raw, float dT);

		// Token: 0x060015B6 RID: 5558
		[DllImport("rev")]
		private static extern void REV_Render(IntPtr raw, float[] buffer, int length);

		// Token: 0x060015B7 RID: 5559 RVA: 0x00065428 File Offset: 0x00063628
		public void Dispose()
		{
			this.Stop();
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Destroy(this._raw);
			}
			if (this._data != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this._data);
			}
			Dsp._refCount--;
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x00065488 File Offset: 0x00063688
		public void Play()
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Play(this._raw);
			}
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x000654B8 File Offset: 0x000636B8
		public void Stop()
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Stop(this._raw);
			}
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x000654E8 File Offset: 0x000636E8
		public void SetParam(DspParam index, float value)
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_SetParam(this._raw, (int)index, value);
			}
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00065518 File Offset: 0x00063718
		public float GetParam(DspParam index)
		{
			if (this._raw != IntPtr.Zero)
			{
				return Dsp.REV_GetParam(this._raw, (int)index);
			}
			return 0f;
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00065544 File Offset: 0x00063744
		public void Update(float dt)
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Update(this._raw, dt);
			}
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x00065568 File Offset: 0x00063768
		public void Render(float[] buffer, int length)
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Render(this._raw, buffer, length);
			}
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00065598 File Offset: 0x00063798
		public static Dsp Create(DspType type, byte[] data)
		{
			Dsp._refCount++;
			IntPtr intPtr = Marshal.AllocHGlobal(data.Length + 16);
			ulong num = (ulong)intPtr.ToInt64();
			ulong num2 = num % 16UL;
			if (num2 != 0UL)
			{
				num += 16UL - num2;
			}
			IntPtr intPtr2 = new IntPtr((long)num);
			Marshal.Copy(data, 0, intPtr2, data.Length);
			IntPtr intPtr3 = IntPtr.Zero;
			try
			{
				intPtr3 = Dsp.REV_Create((int)type, intPtr2);
			}
			catch (Exception ex)
			{
				global::EB.Debug.LogWarning("Failed to load Rev plugin: " + ex.ToString(), new object[0]);
			}
			return new Dsp(intPtr3, intPtr);
		}

		// Token: 0x04000DE2 RID: 3554
		private const string DLL_NAME = "rev";

		// Token: 0x04000DE3 RID: 3555
		private static int _refCount;

		// Token: 0x04000DE4 RID: 3556
		private IntPtr _raw;

		// Token: 0x04000DE5 RID: 3557
		private IntPtr _data;
	}
}
