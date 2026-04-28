using System;

namespace CrankcaseAudio
{
	// Token: 0x02000303 RID: 771
	public class Oscillation
	{
		// Token: 0x0600164E RID: 5710 RVA: 0x00069A24 File Offset: 0x00067C24
		public Oscillation()
		{
			this.Amp = 0f;
			this.Freq = 0f;
			this.Phase = 0f;
			this.ConstantOffset = 0f;
			this.elapsed = 0f;
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00069A64 File Offset: 0x00067C64
		public bool IsFinished()
		{
			return this.elapsed >= this.FadeDuration;
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00069A7C File Offset: 0x00067C7C
		public float Percentage()
		{
			float num = this.elapsed / this.FadeDuration;
			if (num > 1f)
			{
				num = 1f;
			}
			return num;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00069AAC File Offset: 0x00067CAC
		public float Update(float deltaTime)
		{
			this.elapsed += deltaTime;
			if (this.FadeDuration >= 0f && this.elapsed > this.FadeDuration)
			{
				this.elapsed = this.FadeDuration;
			}
			float num = 6.28318548f * this.Phase + this.elapsed * 2f * 3.14159274f * this.Freq;
			float num2 = this.Amp * (float)Math.Cos((double)num);
			if (this.FadeDuration >= 0f)
			{
				float num3 = 1f - this.Percentage();
				num2 *= num3;
			}
			return this.ConstantOffset + num2;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00069B54 File Offset: 0x00067D54
		public void Init(float _Amp, float _Freq, float _Duration = -1f, float _Phase = 0f, float _ConstantOffset = 0f)
		{
			this.Amp = _Amp;
			this.Freq = _Freq;
			this.Phase = _Phase;
			this.ConstantOffset = _ConstantOffset;
			this.FadeDuration = _Duration;
			this.elapsed = 0f;
		}

		// Token: 0x04000EC4 RID: 3780
		private float Amp;

		// Token: 0x04000EC5 RID: 3781
		private float Freq;

		// Token: 0x04000EC6 RID: 3782
		private float Phase;

		// Token: 0x04000EC7 RID: 3783
		private float ConstantOffset;

		// Token: 0x04000EC8 RID: 3784
		private float FadeDuration;

		// Token: 0x04000EC9 RID: 3785
		private float elapsed;
	}
}
