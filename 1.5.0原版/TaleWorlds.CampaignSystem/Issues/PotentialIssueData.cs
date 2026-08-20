using System;

namespace TaleWorlds.CampaignSystem.Issues
{
	// Token: 0x02000395 RID: 917
	public struct PotentialIssueData
	{
		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x0600362F RID: 13871 RVA: 0x000DE2F8 File Offset: 0x000DC4F8
		public PotentialIssueData.StartIssueDelegate OnStartIssue { get; }

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06003630 RID: 13872 RVA: 0x000DE300 File Offset: 0x000DC500
		public string IssueId { get; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06003631 RID: 13873 RVA: 0x000DE308 File Offset: 0x000DC508
		public Type IssueType { get; }

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06003632 RID: 13874 RVA: 0x000DE310 File Offset: 0x000DC510
		public IssueBase.IssueFrequency Frequency { get; }

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06003633 RID: 13875 RVA: 0x000DE318 File Offset: 0x000DC518
		public object RelatedObject { get; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06003634 RID: 13876 RVA: 0x000DE320 File Offset: 0x000DC520
		public bool IsValid
		{
			get
			{
				return this.OnStartIssue != null;
			}
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x000DE32B File Offset: 0x000DC52B
		public PotentialIssueData(PotentialIssueData.StartIssueDelegate onStartIssue, Type issueType, IssueBase.IssueFrequency frequency, object relatedObject = null)
		{
			this.OnStartIssue = onStartIssue;
			this.IssueId = issueType.Name;
			this.IssueType = issueType;
			this.Frequency = frequency;
			this.RelatedObject = relatedObject;
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x000DE356 File Offset: 0x000DC556
		public PotentialIssueData(Type issueType, IssueBase.IssueFrequency frequency)
		{
			this.OnStartIssue = null;
			this.IssueId = issueType.Name;
			this.IssueType = issueType;
			this.Frequency = frequency;
			this.RelatedObject = null;
		}

		// Token: 0x0200079C RID: 1948
		// (Invoke) Token: 0x06006414 RID: 25620
		public delegate IssueBase StartIssueDelegate(in PotentialIssueData pid, Hero issueOwner);
	}
}
