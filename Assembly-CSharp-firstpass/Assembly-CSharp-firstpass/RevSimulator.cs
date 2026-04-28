using System;
using Rev;
using UnityEngine;

// Token: 0x020002DD RID: 733
public class RevSimulator : MonoBehaviour
{
	// Token: 0x17000394 RID: 916
	// (set) Token: 0x060015DD RID: 5597 RVA: 0x00065E54 File Offset: 0x00064054
	public float Throttle
	{
		set
		{
			this.SetParam(DspParam.THROTTLE, Mathf.Clamp01(value));
		}
	}

	// Token: 0x17000395 RID: 917
	// (set) Token: 0x060015DE RID: 5598 RVA: 0x00065E64 File Offset: 0x00064064
	public float Brake
	{
		set
		{
			this.SetParam(DspParam.BRAKE, Mathf.Clamp01(value));
		}
	}

	// Token: 0x17000396 RID: 918
	// (set) Token: 0x060015DF RID: 5599 RVA: 0x00065E74 File Offset: 0x00064074
	public float Volume
	{
		set
		{
			this.SetParam(DspParam.VOLUME, Mathf.Clamp01(value));
		}
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x00065E84 File Offset: 0x00064084
	private void Start()
	{
		AudioSettings.outputSampleRate = 24000;
		if (this.ModFile != null)
		{
			this._dsp = Dsp.Create(DspType.SIMULATOR, this.ModFile.bytes);
			this.Volume = 1f;
			this.Throttle = 0f;
			this.Brake = 0f;
			this._dsp.Play();
		}
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x00065EF0 File Offset: 0x000640F0
	private void OnRead(float[] data)
	{
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x00065EF4 File Offset: 0x000640F4
	private void OnAudioFilterRead(float[] data, int channels)
	{
		int num = data.Length / channels;
		if (this._dsp != null)
		{
			this._dsp.Render(this._buffer, num);
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				data[num2++] = this._buffer[i];
				data[num2++] = this._buffer[i];
			}
		}
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x00065F58 File Offset: 0x00064158
	private void OnDestroy()
	{
		if (this._dsp != null)
		{
			this._dsp.Dispose();
			this._dsp = null;
		}
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x00065F78 File Offset: 0x00064178
	private void Update()
	{
		if (this._dsp != null)
		{
			this._dsp.Update(Time.deltaTime);
		}
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x00065F98 File Offset: 0x00064198
	private void SetParam(DspParam p, float value)
	{
		if (this._dsp != null)
		{
			this._dsp.SetParam(p, value);
		}
	}

	// Token: 0x04000DFC RID: 3580
	private Dsp _dsp;

	// Token: 0x04000DFD RID: 3581
	public TextAsset ModFile;

	// Token: 0x04000DFE RID: 3582
	private float[] _buffer = new float[22528];
}
