using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200023A RID: 570
	public class GameStartupInfo
	{
		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x000767E4 File Offset: 0x000749E4
		// (set) Token: 0x06002149 RID: 8521 RVA: 0x000767EC File Offset: 0x000749EC
		public GameStartupType StartupType { get; internal set; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x000767F5 File Offset: 0x000749F5
		// (set) Token: 0x0600214B RID: 8523 RVA: 0x000767FD File Offset: 0x000749FD
		public DedicatedServerType DedicatedServerType { get; internal set; }

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x00076806 File Offset: 0x00074A06
		// (set) Token: 0x0600214D RID: 8525 RVA: 0x0007680E File Offset: 0x00074A0E
		public bool PlayerHostedDedicatedServer { get; internal set; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x0600214E RID: 8526 RVA: 0x00076817 File Offset: 0x00074A17
		// (set) Token: 0x0600214F RID: 8527 RVA: 0x0007681F File Offset: 0x00074A1F
		public bool IsSinglePlatformServer { get; internal set; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002150 RID: 8528 RVA: 0x00076828 File Offset: 0x00074A28
		// (set) Token: 0x06002151 RID: 8529 RVA: 0x00076830 File Offset: 0x00074A30
		public string CustomServerHostIP { get; internal set; } = string.Empty;

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06002152 RID: 8530 RVA: 0x00076839 File Offset: 0x00074A39
		// (set) Token: 0x06002153 RID: 8531 RVA: 0x00076841 File Offset: 0x00074A41
		public int ServerPort { get; internal set; }

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06002154 RID: 8532 RVA: 0x0007684A File Offset: 0x00074A4A
		// (set) Token: 0x06002155 RID: 8533 RVA: 0x00076852 File Offset: 0x00074A52
		public string ServerRegion { get; internal set; }

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x0007685B File Offset: 0x00074A5B
		// (set) Token: 0x06002157 RID: 8535 RVA: 0x00076863 File Offset: 0x00074A63
		public sbyte ServerPriority { get; internal set; }

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x0007686C File Offset: 0x00074A6C
		// (set) Token: 0x06002159 RID: 8537 RVA: 0x00076874 File Offset: 0x00074A74
		public string ServerGameMode { get; internal set; }

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x0600215A RID: 8538 RVA: 0x0007687D File Offset: 0x00074A7D
		// (set) Token: 0x0600215B RID: 8539 RVA: 0x00076885 File Offset: 0x00074A85
		public string CustomGameServerConfigFile { get; internal set; }

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x0600215C RID: 8540 RVA: 0x0007688E File Offset: 0x00074A8E
		// (set) Token: 0x0600215D RID: 8541 RVA: 0x00076896 File Offset: 0x00074A96
		public string CustomGameServerNameOverride { get; internal set; }

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x0600215E RID: 8542 RVA: 0x0007689F File Offset: 0x00074A9F
		// (set) Token: 0x0600215F RID: 8543 RVA: 0x000768A7 File Offset: 0x00074AA7
		public string CustomGameServerPasswordOverride { get; internal set; }

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06002160 RID: 8544 RVA: 0x000768B0 File Offset: 0x00074AB0
		// (set) Token: 0x06002161 RID: 8545 RVA: 0x000768B8 File Offset: 0x00074AB8
		public string CustomGameServerAuthToken { get; internal set; }

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x000768C1 File Offset: 0x00074AC1
		// (set) Token: 0x06002163 RID: 8547 RVA: 0x000768C9 File Offset: 0x00074AC9
		public bool CustomGameServerAllowsOptionalModules { get; internal set; } = true;

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x000768D2 File Offset: 0x00074AD2
		// (set) Token: 0x06002165 RID: 8549 RVA: 0x000768DA File Offset: 0x00074ADA
		public string OverridenUserName { get; internal set; }

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x000768E3 File Offset: 0x00074AE3
		// (set) Token: 0x06002167 RID: 8551 RVA: 0x000768EB File Offset: 0x00074AEB
		public string PremadeGameType { get; internal set; }

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06002168 RID: 8552 RVA: 0x000768F4 File Offset: 0x00074AF4
		// (set) Token: 0x06002169 RID: 8553 RVA: 0x000768FC File Offset: 0x00074AFC
		public int Permission { get; internal set; }

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x0600216A RID: 8554 RVA: 0x00076905 File Offset: 0x00074B05
		// (set) Token: 0x0600216B RID: 8555 RVA: 0x0007690D File Offset: 0x00074B0D
		public string PlatformInterface { get; internal set; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x0600216C RID: 8556 RVA: 0x00076916 File Offset: 0x00074B16
		// (set) Token: 0x0600216D RID: 8557 RVA: 0x0007691E File Offset: 0x00074B1E
		public string EpicUserId { get; internal set; }

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x0600216E RID: 8558 RVA: 0x00076927 File Offset: 0x00074B27
		// (set) Token: 0x0600216F RID: 8559 RVA: 0x0007692F File Offset: 0x00074B2F
		public string EpicUserName { get; internal set; }

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06002170 RID: 8560 RVA: 0x00076938 File Offset: 0x00074B38
		// (set) Token: 0x06002171 RID: 8561 RVA: 0x00076940 File Offset: 0x00074B40
		public bool IsContinueGame { get; internal set; }

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06002172 RID: 8562 RVA: 0x00076949 File Offset: 0x00074B49
		// (set) Token: 0x06002173 RID: 8563 RVA: 0x00076951 File Offset: 0x00074B51
		public double ServerBandwidthLimitInMbps { get; internal set; }

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06002174 RID: 8564 RVA: 0x0007695A File Offset: 0x00074B5A
		// (set) Token: 0x06002175 RID: 8565 RVA: 0x00076962 File Offset: 0x00074B62
		public int ServerTickRate { get; internal set; }
	}
}
