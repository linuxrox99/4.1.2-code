using System;

namespace EB.Sparx
{
	// Token: 0x020001B6 RID: 438
	public class FacebookUser
	{
		// Token: 0x06000D6E RID: 3438 RVA: 0x000398FC File Offset: 0x00037AFC
		public FacebookUser(string fbId)
		{
			this.FacebookId = fbId;
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0003990C File Offset: 0x00037B0C
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x00039914 File Offset: 0x00037B14
		public Id UserId { get; private set; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x00039920 File Offset: 0x00037B20
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x00039928 File Offset: 0x00037B28
		public string FacebookId { get; private set; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00039934 File Offset: 0x00037B34
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x0003993C File Offset: 0x00037B3C
		public string FirstName { get; private set; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x00039948 File Offset: 0x00037B48
		// (set) Token: 0x06000D76 RID: 3446 RVA: 0x00039950 File Offset: 0x00037B50
		public string LastName { get; private set; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x0003995C File Offset: 0x00037B5C
		// (set) Token: 0x06000D78 RID: 3448 RVA: 0x00039964 File Offset: 0x00037B64
		public string Email { get; private set; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x00039970 File Offset: 0x00037B70
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x00039978 File Offset: 0x00037B78
		public string Locale { get; private set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x00039984 File Offset: 0x00037B84
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0003998C File Offset: 0x00037B8C
		public bool IsAppUser { get; private set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00039998 File Offset: 0x00037B98
		// (set) Token: 0x06000D7E RID: 3454 RVA: 0x000399A0 File Offset: 0x00037BA0
		public string GameCenterId { get; private set; }

		// Token: 0x06000D7F RID: 3455 RVA: 0x000399AC File Offset: 0x00037BAC
		public void Update(object data)
		{
			this.UserId = new Id(Dot.Find("uid", data));
			this.FirstName = Dot.String("first_name", data, this.FirstName);
			this.LastName = Dot.String("last_name", data, this.LastName);
			this.IsAppUser = Dot.Bool("is_app_user", data, this.IsAppUser);
			this.Email = Dot.String("email", data, string.Empty);
			this.Locale = Dot.String("locale", data, string.Empty);
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00039A40 File Offset: 0x00037C40
		public string GetImageUrl(FacebookUser.ImageType type)
		{
			return "https://graph.facebook.com/" + this.FacebookId + "/picture?return_ssl_resources=1&type=" + type.ToString();
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00039A70 File Offset: 0x00037C70
		public static string GetImageUrlForUser(string fbId, FacebookUser.ImageType type)
		{
			return "https://graph.facebook.com/" + fbId + "/picture?return_ssl_resources=1&type=" + type.ToString();
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00039A90 File Offset: 0x00037C90
		public static string GetImageUrlForUser(string fbId, int width, int height)
		{
			return string.Concat(new string[]
			{
				"https://graph.facebook.com/",
				fbId,
				"/picture?return_ssl_resources=1&width=",
				width.ToString(),
				"&height=",
				height.ToString()
			});
		}

		// Token: 0x020001B7 RID: 439
		public enum ImageType
		{
			// Token: 0x0400078E RID: 1934
			square,
			// Token: 0x0400078F RID: 1935
			small,
			// Token: 0x04000790 RID: 1936
			normal,
			// Token: 0x04000791 RID: 1937
			large
		}
	}
}
