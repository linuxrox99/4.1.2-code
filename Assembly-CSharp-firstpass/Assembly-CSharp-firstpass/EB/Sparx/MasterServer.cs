using System;

namespace EB.Sparx
{
	// Token: 0x020001B1 RID: 433
	public class MasterServer
	{
		// Token: 0x06000D3A RID: 3386 RVA: 0x00039354 File Offset: 0x00037554
		public MasterServer(object data)
		{
			this.EndPoint = Dot.String("endpoint", data, string.Empty);
			this.Token = Dot.String("token", data, string.Empty);
			this.Name = Dot.String("name", data, string.Empty);
			this.PingPort = Dot.Integer("pingPort", data, 0);
			this.Ping = 0;
			if (!string.IsNullOrEmpty(this.EndPoint))
			{
				this.Hostname = new Uri(this.EndPoint).Host;
			}
			this.Games = new MasterServerGame[0];
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x000393F4 File Offset: 0x000375F4
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x000393FC File Offset: 0x000375FC
		public string EndPoint { get; private set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x00039408 File Offset: 0x00037608
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x00039410 File Offset: 0x00037610
		public string Token { get; private set; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x0003941C File Offset: 0x0003761C
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x00039424 File Offset: 0x00037624
		public string Name { get; private set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00039430 File Offset: 0x00037630
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x00039438 File Offset: 0x00037638
		public string Hostname { get; private set; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x00039444 File Offset: 0x00037644
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x0003944C File Offset: 0x0003764C
		public int PingPort { get; set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x00039458 File Offset: 0x00037658
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00039460 File Offset: 0x00037660
		public int Ping { get; set; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x0003946C File Offset: 0x0003766C
		public bool Down
		{
			get
			{
				return this.Ping < 0;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00039478 File Offset: 0x00037678
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00039480 File Offset: 0x00037680
		public MasterServerGame[] Games { get; set; }

		// Token: 0x06000D4A RID: 3402 RVA: 0x0003948C File Offset: 0x0003768C
		public EndPoint CreateEndPoint()
		{
			return EndPointFactory.Create(this.EndPoint, new EndPointOptions
			{
				Key = Encoding.GetBytes(this.Token),
				Protocol = "io.sparx.master-client",
				ActivityTimeout = 30000
			});
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x000394D8 File Offset: 0x000376D8
		public override bool Equals(object obj)
		{
			if (obj is MasterServer)
			{
				MasterServer masterServer = (MasterServer)obj;
				if (masterServer.EndPoint == this.EndPoint)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00039510 File Offset: 0x00037710
		public int CompareTo(MasterServer other)
		{
			if (this.Down != other.Down)
			{
				return (!this.Down) ? (-1) : 1;
			}
			if (this.Ping != other.Ping)
			{
				return (this.Ping >= other.Ping) ? 1 : (-1);
			}
			return 0;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0003956C File Offset: 0x0003776C
		public override int GetHashCode()
		{
			return this.EndPoint.GetHashCode();
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0003957C File Offset: 0x0003777C
		public override string ToString()
		{
			return Debug.Format("[MasterServer: EndPoint={0}, Players={1}, Name={2}, Ping={3}]", new object[] { this.EndPoint, this.PlayerCount, this.Name, this.Ping });
		}

		// Token: 0x0400076F RID: 1903
		public int GameCount;

		// Token: 0x04000770 RID: 1904
		public int PlayerCount;
	}
}
