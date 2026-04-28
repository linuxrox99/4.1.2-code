using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200035D RID: 861
public class EBWorldPainterData : MonoBehaviour
{
	// Token: 0x06001A88 RID: 6792 RVA: 0x000B58A0 File Offset: 0x000B3AA0
	public EBWorldPainterData()
	{
		EBWorldPainterData.nextRegionID = 0;
		this.points = new List<EBWorldPainterData.Point>();
		this.regions = new List<EBWorldPainterData.Region>();
	}

	// Token: 0x06001A89 RID: 6793 RVA: 0x000B58D0 File Offset: 0x000B3AD0
	public void Clone(EBWorldPainterData toClone)
	{
		this.worldBounds = toClone.worldBounds;
		this.points = new List<EBWorldPainterData.Point>(toClone.points);
		this.regions = new List<EBWorldPainterData.Region>(toClone.regions);
	}

	// Token: 0x06001A8A RID: 6794 RVA: 0x000B590C File Offset: 0x000B3B0C
	public void Unpack()
	{
		EBWorldPainterData.nextRegionID = this.regions.Count;
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			for (int i = region.points.Count - 1; i >= 0; i--)
			{
				bool flag = false;
				foreach (EBWorldPainterData.Point point in this.points)
				{
					if (region.points[i].location == point.location)
					{
						region.points[i] = point;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Debug.LogWarning("Can't hook back up a region point!");
				}
			}
		}
	}

	// Token: 0x06001A8B RID: 6795 RVA: 0x000B5A34 File Offset: 0x000B3C34
	public EBWorldPainterData.Point ClosestPoint(EBWorldPainterData.Point p)
	{
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < this.points.Count; i++)
		{
			float num3 = Vector2.Distance(p.location, this.points[i].location);
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return this.points[num];
	}

	// Token: 0x06001A8C RID: 6796 RVA: 0x000B5A9C File Offset: 0x000B3C9C
	public EBWorldPainterData.Point[] ClosestLine(EBWorldPainterData.Point p)
	{
		Vector2 location = p.location;
		float num = float.MaxValue;
		EBWorldPainterData.Point point = null;
		EBWorldPainterData.Point point2 = null;
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			for (int i = 0; i < region.points.Count; i++)
			{
				EBWorldPainterData.Point point3 = region.points[i];
				EBWorldPainterData.Point point4 = region.points[(i + 1) % region.points.Count];
				Vector2 location2 = point3.location;
				Vector2 location3 = point4.location;
				float num2 = Mathf.Abs((location3.x - location2.x) * (location2.y - location.y) - (location2.x - location.x) * (location3.y - location2.y)) / Mathf.Sqrt((location3.x - location2.x) * (location3.x - location2.x) + (location3.y - location2.y) * (location3.y - location2.y));
				float num3 = Vector2.Distance(location2, location) + Vector2.Distance(location3, location);
				if (num2 * num3 < num)
				{
					point = point3;
					point2 = point4;
					num = num2 * num3;
				}
			}
		}
		return new EBWorldPainterData.Point[] { point, point2 };
	}

	// Token: 0x06001A8D RID: 6797 RVA: 0x000B5C34 File Offset: 0x000B3E34
	public Bounds WorldBounds()
	{
		return this.worldBounds;
	}

	// Token: 0x06001A8E RID: 6798 RVA: 0x000B5C3C File Offset: 0x000B3E3C
	public void SetWorldBounds(Bounds wb)
	{
		this.worldBounds = wb;
		if (this.regions.Count == 0)
		{
			EBWorldPainterData.Region region = new EBWorldPainterData.Region();
			Vector2 vector = new Vector2(this.worldBounds.min.x, this.worldBounds.min.z);
			Vector2 vector2 = new Vector2(this.worldBounds.min.x, this.worldBounds.max.z);
			Vector2 vector3 = new Vector2(this.worldBounds.max.x, this.worldBounds.max.z);
			Vector2 vector4 = new Vector2(this.worldBounds.max.x, this.worldBounds.min.z);
			this.points.Add(new EBWorldPainterData.Point(vector));
			this.points.Add(new EBWorldPainterData.Point(vector2));
			this.points.Add(new EBWorldPainterData.Point(vector3));
			this.points.Add(new EBWorldPainterData.Point(vector4));
			region.points.Add(this.points[0]);
			region.points.Add(this.points[1]);
			region.points.Add(this.points[2]);
			region.points.Add(this.points[3]);
			this.regions.Add(region);
		}
	}

	// Token: 0x06001A8F RID: 6799 RVA: 0x000B5DD0 File Offset: 0x000B3FD0
	public void SetWorldBounds(MeshRenderer[] renderers)
	{
		Bounds bounds = default(Bounds);
		if (renderers.Length == 0)
		{
			return;
		}
		bounds = renderers[0].bounds;
		for (int i = 1; i < renderers.Length; i++)
		{
			bounds.Encapsulate(renderers[i].bounds);
		}
		this.SetWorldBounds(bounds);
	}

	// Token: 0x06001A90 RID: 6800 RVA: 0x000B5E24 File Offset: 0x000B4024
	public void SetRegionBounds(MeshRenderer[] renderers)
	{
		Dictionary<EBWorldPainterData.Region, bool> dictionary = new Dictionary<EBWorldPainterData.Region, bool>();
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			dictionary[region] = false;
		}
		foreach (MeshRenderer renderer in renderers)
		{
			EBWorldPainterData.Point point = new EBWorldPainterData.Point(renderer.bounds.center.x, renderer.bounds.center.z);
			EBWorldPainterData.Region[] array = this.RegionsPointIsInside(point);
			if (array.Length == 0)
			{
				array = new EBWorldPainterData.Region[] { this.ClosestRegionToPoint(point) };
			}
			EBWorldPainterData.Region region2 = array[0];
			if (!dictionary[region2])
			{
				region2.bounds = renderer.bounds;
				dictionary[region2] = true;
			}
			else
			{
				region2.bounds.Encapsulate(renderer.bounds);
			}
		}
	}

	// Token: 0x06001A91 RID: 6801 RVA: 0x000B5F50 File Offset: 0x000B4150
	public bool InsertPoint(EBWorldPainterData.Point pointToAdd, EBWorldPainterData.Point pBefore, EBWorldPainterData.Point pAfter)
	{
		this.points.Add(pointToAdd);
		bool flag = false;
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			flag |= region.InsertPoint(pointToAdd, pBefore, pAfter);
		}
		return flag;
	}

	// Token: 0x06001A92 RID: 6802 RVA: 0x000B5FCC File Offset: 0x000B41CC
	public bool RemovePoint(EBWorldPainterData.Point p)
	{
		if (!this.points.Contains(p))
		{
			return false;
		}
		int num = 0;
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			if (region.ContainsPoint(p) && region.points.Count > 3)
			{
				num++;
			}
		}
		if (num != 1)
		{
			return false;
		}
		this.points.Remove(p);
		foreach (EBWorldPainterData.Region region2 in this.regions)
		{
			if (region2.ContainsPoint(p))
			{
				region2.points.Remove(p);
				break;
			}
		}
		return true;
	}

	// Token: 0x06001A93 RID: 6803 RVA: 0x000B60E8 File Offset: 0x000B42E8
	public bool SplitRegionAcrossPoints(EBWorldPainterData.Region region, EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
	{
		EBWorldPainterData.Region region2 = region.SplitAcrossPoints(p1, p2);
		if (region2 == null)
		{
			return false;
		}
		region2.SetSeesRegion(region, true);
		region2.visibleRegionIDs.AddRange(region.visibleRegionIDs);
		region.SetSeesRegion(region2, true);
		this.regions.Add(region2);
		return true;
	}

	// Token: 0x06001A94 RID: 6804 RVA: 0x000B6134 File Offset: 0x000B4334
	public bool RemoveLine(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
	{
		EBWorldPainterData.Region[] array = this.RegionsContainingLine(p1, p2);
		if (array.Length != 2)
		{
			return false;
		}
		EBWorldPainterData.Region region = array[0];
		EBWorldPainterData.Region region2 = array[1];
		EBWorldPainterData.Point point = ((region.PointBefore(p1) != p2) ? region.PointBefore(p1) : region.PointAfter(p1));
		EBWorldPainterData.Point point2 = ((region.PointBefore(p2) != p1) ? region.PointBefore(p2) : region.PointAfter(p2));
		EBWorldPainterData.Point point3 = ((region2.PointBefore(p1) != p2) ? region2.PointBefore(p1) : region2.PointAfter(p1));
		EBWorldPainterData.Point point4 = ((region2.PointBefore(p2) != p1) ? region2.PointBefore(p2) : region2.PointAfter(p2));
		if (point == point3 || point == point4 || point2 == point3 || point2 == point4)
		{
			return false;
		}
		region.MakeStartEnd(p1, p2);
		region2.MakeStartEnd(p1, p2);
		if (region.points[0] == region2.points[0])
		{
			region2.points.Reverse();
		}
		region.points.RemoveAt(0);
		region2.points.RemoveAt(0);
		EBWorldPainterData.Region region3 = new EBWorldPainterData.Region();
		region3.points = new List<EBWorldPainterData.Point>(region.points);
		region3.points.AddRange(region2.points);
		region3.visibleRegionIDs.AddRange(region.visibleRegionIDs);
		foreach (int num in region2.visibleRegionIDs)
		{
			if (!region3.visibleRegionIDs.Contains(num))
			{
				region3.visibleRegionIDs.Add(num);
			}
		}
		this.regions.Remove(region);
		this.regions.Remove(region2);
		foreach (EBWorldPainterData.Region region4 in this.regions)
		{
			bool flag = false;
			if (region4.SeesRegion(region))
			{
				region4.SetSeesRegion(region, false);
				flag = true;
			}
			if (region4.SeesRegion(region2))
			{
				region4.SetSeesRegion(region2, false);
				flag = true;
			}
			if (flag)
			{
				region4.SetSeesRegion(region3, true);
			}
		}
		this.regions.Add(region3);
		return true;
	}

	// Token: 0x06001A95 RID: 6805 RVA: 0x000B63CC File Offset: 0x000B45CC
	public EBWorldPainterData.Region[] RegionsContainingPoints(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
	{
		List<EBWorldPainterData.Region> list = new List<EBWorldPainterData.Region>();
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			if (region.ContainsPoint(p1) && region.ContainsPoint(p2))
			{
				list.Add(region);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06001A96 RID: 6806 RVA: 0x000B6458 File Offset: 0x000B4658
	public EBWorldPainterData.Region[] RegionsContainingLine(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
	{
		List<EBWorldPainterData.Region> list = new List<EBWorldPainterData.Region>();
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			if (region.ContainsLine(p1, p2))
			{
				list.Add(region);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06001A97 RID: 6807 RVA: 0x000B64D8 File Offset: 0x000B46D8
	public EBWorldPainterData.Region[] RegionsPointIsInside(EBWorldPainterData.Point p1)
	{
		EBWorldPainterData.Point point = new EBWorldPainterData.Point(-100000f, -100000f);
		List<EBWorldPainterData.Region> list = new List<EBWorldPainterData.Region>();
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			int num = 0;
			for (int i = 0; i < region.points.Count; i++)
			{
				EBWorldPainterData.Point point2 = region.points[i];
				EBWorldPainterData.Point point3 = region.points[(i + 1) % region.points.Count];
				if (EBWorldPainterData.LinesCross(p1, point, point2, point3))
				{
					num++;
				}
			}
			if (num % 2 == 1)
			{
				list.Add(region);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06001A98 RID: 6808 RVA: 0x000B65CC File Offset: 0x000B47CC
	public EBWorldPainterData.Region ClosestRegionToPoint(EBWorldPainterData.Point p)
	{
		float num = float.MaxValue;
		EBWorldPainterData.Region region = null;
		foreach (EBWorldPainterData.Region region2 in this.regions)
		{
			EBWorldPainterData.Point point = region2.Center();
			float num2 = Vector2.Distance(p.location, point.location);
			if (num2 < num)
			{
				region = region2;
				num = num2;
			}
		}
		return region;
	}

	// Token: 0x06001A99 RID: 6809 RVA: 0x000B6660 File Offset: 0x000B4860
	private static float Determinant(float a, float b, float c, float d)
	{
		return a * d - b * c;
	}

	// Token: 0x06001A9A RID: 6810 RVA: 0x000B666C File Offset: 0x000B486C
	private static float Cross(Vector2 a, Vector2 b)
	{
		return a.x * b.y - a.y * b.x;
	}

	// Token: 0x06001A9B RID: 6811 RVA: 0x000B6690 File Offset: 0x000B4890
	private static bool LinesCross(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2, EBWorldPainterData.Point p3, EBWorldPainterData.Point p4)
	{
		Vector2 location = p1.location;
		Vector2 vector = p2.location - p1.location;
		Vector2 location2 = p3.location;
		Vector2 vector2 = p4.location - p3.location;
		float num = EBWorldPainterData.Cross(vector, vector2);
		if (num == 0f)
		{
			return false;
		}
		float num2 = EBWorldPainterData.Cross(location2 - location, vector2) / num;
		float num3 = EBWorldPainterData.Cross(location2 - location, vector) / num;
		return num2 <= 1f && num2 >= 0f && num3 <= 1f && num3 >= 0f;
	}

	// Token: 0x04001B5B RID: 7003
	public Bounds worldBounds;

	// Token: 0x04001B5C RID: 7004
	public List<EBWorldPainterData.Point> points;

	// Token: 0x04001B5D RID: 7005
	public List<EBWorldPainterData.Region> regions;

	// Token: 0x04001B5E RID: 7006
	private static int nextRegionID;

	// Token: 0x0200035E RID: 862
	public enum eLIGHTMAP_SIZE
	{
		// Token: 0x04001B60 RID: 7008
		_0,
		// Token: 0x04001B61 RID: 7009
		_32 = 32,
		// Token: 0x04001B62 RID: 7010
		_64 = 64,
		// Token: 0x04001B63 RID: 7011
		_128 = 128,
		// Token: 0x04001B64 RID: 7012
		_256 = 256,
		// Token: 0x04001B65 RID: 7013
		_512 = 512,
		// Token: 0x04001B66 RID: 7014
		_1024 = 1024,
		// Token: 0x04001B67 RID: 7015
		_2048 = 2048
	}

	// Token: 0x0200035F RID: 863
	public enum eRENDER_SETTING
	{
		// Token: 0x04001B69 RID: 7017
		_0,
		// Token: 0x04001B6A RID: 7018
		_1,
		// Token: 0x04001B6B RID: 7019
		_2,
		// Token: 0x04001B6C RID: 7020
		_3
	}

	// Token: 0x02000360 RID: 864
	[Serializable]
	public class Point
	{
		// Token: 0x06001A9C RID: 6812 RVA: 0x000B6740 File Offset: 0x000B4940
		public Point()
		{
			this.location = Vector2.zero;
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x000B6754 File Offset: 0x000B4954
		public Point(Vector2 l)
		{
			this.location = l;
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x000B6764 File Offset: 0x000B4964
		public Point(float x, float y)
		{
			this.location = new Vector2(x, y);
		}

		// Token: 0x04001B6D RID: 7021
		public Vector2 location;
	}

	// Token: 0x02000361 RID: 865
	[Serializable]
	public class Region
	{
		// Token: 0x06001A9F RID: 6815 RVA: 0x000B677C File Offset: 0x000B497C
		public Region()
		{
			this.id = EBWorldPainterData.nextRegionID++;
			this.points = new List<EBWorldPainterData.Point>();
			this.visibleRegionIDs = new List<int>();
			this.bounds = default(Bounds);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x000B67C8 File Offset: 0x000B49C8
		public bool ContainsPoint(EBWorldPainterData.Point p)
		{
			return this.points.Contains(p);
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x000B67D8 File Offset: 0x000B49D8
		public bool ContainsLine(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
		{
			for (int i = 0; i < this.points.Count; i++)
			{
				if ((this.points[i] == p1 && this.points[(i + 1) % this.points.Count] == p2) || (this.points[i] == p2 && this.points[(i + 1) % this.points.Count] == p1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x000B6868 File Offset: 0x000B4A68
		public EBWorldPainterData.Point PointBefore(EBWorldPainterData.Point p)
		{
			if (!this.ContainsPoint(p))
			{
				return null;
			}
			if (this.points.IndexOf(p) == 0)
			{
				return this.points[this.points.Count - 1];
			}
			return this.points[this.points.IndexOf(p) - 1];
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x000B68C8 File Offset: 0x000B4AC8
		public EBWorldPainterData.Point PointAfter(EBWorldPainterData.Point p)
		{
			if (!this.ContainsPoint(p))
			{
				return null;
			}
			return this.points[(this.points.IndexOf(p) + 1) % this.points.Count];
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x000B6908 File Offset: 0x000B4B08
		public bool MakeStartEnd(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
		{
			if (!this.ContainsLine(p1, p2))
			{
				return false;
			}
			int num = this.points.Count - 1;
			while ((this.points[0] != p1 || this.points[num] != p2) && (this.points[0] != p2 || this.points[num] != p1))
			{
				this.points.Add(this.points[0]);
				this.points.RemoveAt(0);
			}
			return true;
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x000B69A4 File Offset: 0x000B4BA4
		public bool InsertPoint(EBWorldPainterData.Point p, EBWorldPainterData.Point pBefore, EBWorldPainterData.Point pAfter)
		{
			if (this.points.IndexOf(p) != -1)
			{
				return false;
			}
			for (int i = 0; i < this.points.Count; i++)
			{
				if ((this.points[i] == pBefore && this.points[(i + 1) % this.points.Count] == pAfter) || (this.points[i] == pAfter && this.points[(i + 1) % this.points.Count] == pBefore))
				{
					this.points.Insert(i + 1, p);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000B6A58 File Offset: 0x000B4C58
		public EBWorldPainterData.Region SplitAcrossPoints(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
		{
			if (p1 == p2)
			{
				return null;
			}
			bool flag = false;
			bool flag2 = false;
			foreach (EBWorldPainterData.Point point in this.points)
			{
				if (point == p1)
				{
					flag = true;
				}
				if (point == p2)
				{
					flag2 = true;
				}
				if (flag && flag2)
				{
					break;
				}
			}
			if (!flag || !flag2)
			{
				return null;
			}
			if (this.points.IndexOf(p1) > this.points.IndexOf(p2))
			{
				EBWorldPainterData.Point point2 = p1;
				p1 = p2;
				p2 = point2;
			}
			EBWorldPainterData.Region region = new EBWorldPainterData.Region();
			region.points.Add(p2);
			bool flag3 = false;
			for (int i = this.points.Count - 1; i >= 0; i--)
			{
				if (!flag3)
				{
					if (this.points[i] == p2)
					{
						flag3 = true;
					}
				}
				else
				{
					if (this.points[i] == p1)
					{
						break;
					}
					region.points.Add(this.points[i]);
					this.points.RemoveAt(i);
				}
			}
			region.points.Add(p1);
			return region;
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000B6BC4 File Offset: 0x000B4DC4
		public bool SeesRegion(EBWorldPainterData.Region region)
		{
			return this.visibleRegionIDs.Contains(region.id);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x000B6BD8 File Offset: 0x000B4DD8
		public void SetSeesRegion(EBWorldPainterData.Region region, bool sees)
		{
			if (sees && !this.visibleRegionIDs.Contains(region.id))
			{
				this.visibleRegionIDs.Add(region.id);
			}
			else if (!sees && this.visibleRegionIDs.Contains(region.id))
			{
				this.visibleRegionIDs.Remove(region.id);
			}
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x000B6C48 File Offset: 0x000B4E48
		public void ToggleSeesRegion(EBWorldPainterData.Region region)
		{
			if (!this.visibleRegionIDs.Contains(region.id))
			{
				this.visibleRegionIDs.Add(region.id);
			}
			else
			{
				this.visibleRegionIDs.Remove(region.id);
			}
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x000B6C94 File Offset: 0x000B4E94
		public EBWorldPainterData.Point Center()
		{
			Vector2 vector = Vector2.zero;
			for (int i = 0; i < this.points.Count; i++)
			{
				vector += this.points[i].location;
			}
			Vector2 vector2 = vector / (float)this.points.Count;
			return new EBWorldPainterData.Point(vector2);
		}

		// Token: 0x04001B6E RID: 7022
		public int id;

		// Token: 0x04001B6F RID: 7023
		public List<EBWorldPainterData.Point> points;

		// Token: 0x04001B70 RID: 7024
		public List<int> visibleRegionIDs;

		// Token: 0x04001B71 RID: 7025
		public Bounds bounds;
	}
}
