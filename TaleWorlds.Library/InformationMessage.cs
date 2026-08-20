using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200003C RID: 60
	public class InformationMessage
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060001ED RID: 493 RVA: 0x000076E2 File Offset: 0x000058E2
		// (set) Token: 0x060001EE RID: 494 RVA: 0x000076EA File Offset: 0x000058EA
		public string Information { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060001EF RID: 495 RVA: 0x000076F3 File Offset: 0x000058F3
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x000076FB File Offset: 0x000058FB
		public string Detail { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00007704 File Offset: 0x00005904
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000770C File Offset: 0x0000590C
		public Color Color { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00007715 File Offset: 0x00005915
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000771D File Offset: 0x0000591D
		public string SoundEventPath { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00007726 File Offset: 0x00005926
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000772E File Offset: 0x0000592E
		public string Category { get; set; }

		// Token: 0x060001F7 RID: 503 RVA: 0x00007737 File Offset: 0x00005937
		public InformationMessage(string information)
		{
			this.Information = information;
			this.Color = Color.White;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00007751 File Offset: 0x00005951
		public InformationMessage(string information, Color color)
		{
			this.Information = information;
			this.Color = color;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00007767 File Offset: 0x00005967
		public InformationMessage(string information, Color color, string category)
		{
			this.Information = information;
			this.Color = color;
			this.Category = category;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00007784 File Offset: 0x00005984
		public InformationMessage(string information, string soundEventPath)
		{
			this.Information = information;
			this.SoundEventPath = soundEventPath;
			this.Color = Color.White;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000077A5 File Offset: 0x000059A5
		public InformationMessage()
		{
			this.Information = "";
		}
	}
}
