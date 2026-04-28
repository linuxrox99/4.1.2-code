using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200018C RID: 396
	public class RedeemerManager : SubSystem, Updatable
	{
		// Token: 0x06000BFD RID: 3069 RVA: 0x00034ED4 File Offset: 0x000330D4
		public void AddRedeemerTranslator(IRedeemerTranslator translator)
		{
			foreach (IRedeemerDisplayMapping redeemerDisplayMapping in translator.DisplayMappings)
			{
				if (redeemerDisplayMapping.IsValid)
				{
					RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
					if (!this.TypeTexterMappers.TryGetValue(redeemerDisplayMapping.Type, out redeemerTypeDisplayMapper))
					{
						redeemerTypeDisplayMapper = new RedeemerManager.RedeemerTypeDisplayMapper();
						this.TypeTexterMappers.Add(redeemerDisplayMapping.Type, redeemerTypeDisplayMapper);
					}
					if (redeemerTypeDisplayMapper != null)
					{
						if (redeemerDisplayMapping.UseForAllData)
						{
							redeemerTypeDisplayMapper.Global = redeemerDisplayMapping;
						}
						else
						{
							redeemerTypeDisplayMapper.DataMappings[redeemerDisplayMapping.Data] = redeemerDisplayMapping;
						}
					}
				}
			}
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00034FA0 File Offset: 0x000331A0
		public string GetTextureName(RedeemerItem item, bool large = false)
		{
			string text = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					text = redeemerDisplayMapping.GetTexture(item, large);
				}
			}
			return text;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0003500C File Offset: 0x0003320C
		public Color GetQuantityTextColour(RedeemerItem item)
		{
			Color color = Color.white;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					color = redeemerDisplayMapping.GetQuantityColour(item);
				}
			}
			return color;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00035074 File Offset: 0x00033274
		public Color GetBackgroundColour(RedeemerItem item)
		{
			Color color = Color.white;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					color = redeemerDisplayMapping.GetBackgroundColour(item);
				}
			}
			return color;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x000350DC File Offset: 0x000332DC
		public string GetLabel(RedeemerItem item)
		{
			string text = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					text = redeemerDisplayMapping.GetLabel(item);
				}
			}
			return text;
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00035144 File Offset: 0x00033344
		public string GetDescription(RedeemerItem item)
		{
			string text = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					text = redeemerDisplayMapping.GetDescription(item);
				}
			}
			return text;
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x000351AC File Offset: 0x000333AC
		public override void Initialize(Config config)
		{
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x000351B0 File Offset: 0x000333B0
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x000351B4 File Offset: 0x000333B4
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x000351C0 File Offset: 0x000333C0
		public void Update()
		{
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x000351C4 File Offset: 0x000333C4
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x040006DA RID: 1754
		private Dictionary<string, RedeemerManager.RedeemerTypeDisplayMapper> TypeTexterMappers = new Dictionary<string, RedeemerManager.RedeemerTypeDisplayMapper>();

		// Token: 0x0200018D RID: 397
		private class RedeemerTypeDisplayMapper
		{
			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x06000C09 RID: 3081 RVA: 0x000351DC File Offset: 0x000333DC
			public bool UseGlobal
			{
				get
				{
					return this.Global != null;
				}
			}

			// Token: 0x040006DB RID: 1755
			public Dictionary<string, IRedeemerDisplayMapping> DataMappings = new Dictionary<string, IRedeemerDisplayMapping>();

			// Token: 0x040006DC RID: 1756
			public IRedeemerDisplayMapping Global;
		}
	}
}
