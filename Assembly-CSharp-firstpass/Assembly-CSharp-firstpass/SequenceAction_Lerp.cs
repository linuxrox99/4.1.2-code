using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E6 RID: 230
[MenuItem(Path = "Actions/Lerp")]
public class SequenceAction_Lerp : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600070C RID: 1804 RVA: 0x00024330 File Offset: 0x00022530
	[Entry]
	public void Start()
	{
		this._t = 0f;
		this.Duration = Mathf.Max(this.Duration, 0.01f);
		this.Activate();
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x00024368 File Offset: 0x00022568
	public override bool Update()
	{
		this._t += global::UnityEngine.Time.deltaTime;
		float num = Mathf.Clamp01(this._t / this.Duration);
		this.Lerp(num);
		if (num > 0.99f)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x000243BC File Offset: 0x000225BC
	private void Lerp(float t)
	{
		GameObject gameObject = (GameObject)this.From.Value;
		GameObject gameObject2 = (GameObject)this.To.Value;
		GameObject gameObject3 = (GameObject)this.Target.Value;
		if (gameObject3 != null && gameObject != null && gameObject2 != null)
		{
			gameObject3.transform.position = Vector3.Lerp(gameObject.transform.position, gameObject2.transform.position, t);
			gameObject3.transform.rotation = Quaternion.Slerp(gameObject.transform.rotation, gameObject2.transform.rotation, t);
		}
		if (this.useScale)
		{
			if (gameObject3 != null && gameObject != null)
			{
				gameObject3.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, new Vector3(this.scaleTarget, this.scaleTarget, this.scaleTarget), t);
			}
			else
			{
				global::EB.Debug.Log("SequenceAction_Lerp - scale cannot be used - target or from missing", new object[0]);
			}
		}
	}

	// Token: 0x04000444 RID: 1092
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable From = Variable.Null;

	// Token: 0x04000445 RID: 1093
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable To = Variable.Null;

	// Token: 0x04000446 RID: 1094
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000447 RID: 1095
	[Property]
	public float Duration = 1f;

	// Token: 0x04000448 RID: 1096
	[Property]
	public bool useScale;

	// Token: 0x04000449 RID: 1097
	[Property]
	public float scaleTarget = 1f;

	// Token: 0x0400044A RID: 1098
	private float _t;

	// Token: 0x0400044B RID: 1099
	[Trigger]
	public Trigger Finished = new Trigger();
}
