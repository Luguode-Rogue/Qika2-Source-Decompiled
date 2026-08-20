using System;

namespace NavalDLC.Missions.ShipInput
{
	// Token: 0x02000089 RID: 137
	public static class ShipInputExtensions
	{
		// Token: 0x060009C0 RID: 2496 RVA: 0x00045786 File Offset: 0x00043986
		public static RowerLateralInput OppositeDirection(this RowerLateralInput input)
		{
			if (input == RowerLateralInput.Left)
			{
				return RowerLateralInput.Right;
			}
			if (input == RowerLateralInput.Right)
			{
				return RowerLateralInput.Left;
			}
			return input;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00045795 File Offset: 0x00043995
		public static float RudderLateralInputOppositeDirection(float input)
		{
			return -input;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00045799 File Offset: 0x00043999
		public static float ToRudderInput(this RowerLateralInput input)
		{
			switch (input)
			{
			case RowerLateralInput.Right:
				return 1f;
			case RowerLateralInput.Left:
				return -1f;
			case RowerLateralInput.Stop:
				return 0f;
			}
			return 0f;
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000457CC File Offset: 0x000439CC
		public static SailInput Lower(this SailInput input, bool hasHybridSails = false)
		{
			int num = Math.Min((int)(input + 1), 2);
			if (num == 1 && !hasHybridSails)
			{
				num = Math.Min(num + 1, 2);
			}
			return (SailInput)num;
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x000457F8 File Offset: 0x000439F8
		public static SailInput Raise(this SailInput input, bool hasHybridSails = false)
		{
			int num = Math.Max(input - SailInput.SquareSailsRaised, 0);
			if (num == 1 && !hasHybridSails)
			{
				num = Math.Max(num - 1, 0);
			}
			return (SailInput)num;
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00045824 File Offset: 0x00043A24
		public static SailInput Min(this SailInput input, bool hasHybridSails = false)
		{
			for (;;)
			{
				SailInput sailInput = input.Lower(hasHybridSails);
				if (sailInput == input)
				{
					break;
				}
				input = sailInput;
			}
			return input;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00045844 File Offset: 0x00043A44
		public static SailInput Max(this SailInput input, bool hasHybridSails = false)
		{
			for (;;)
			{
				SailInput sailInput = input.Raise(hasHybridSails);
				if (sailInput == input)
				{
					break;
				}
				input = sailInput;
			}
			return input;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00045863 File Offset: 0x00043A63
		public static bool IsMin(this SailInput input)
		{
			return input == input.Lower(false);
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0004586F File Offset: 0x00043A6F
		public static bool IsMax(this SailInput input)
		{
			return input == input.Raise(false);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0004587C File Offset: 0x00043A7C
		public static string ToShortText(this RowerLongitudinalInput input)
		{
			if (input != RowerLongitudinalInput.None)
			{
				return input.ToString()[0].ToString() ?? "";
			}
			return "-";
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x000458B8 File Offset: 0x00043AB8
		public static string ToShortText(this RowerLateralInput input)
		{
			if (input != RowerLateralInput.None)
			{
				return input.ToString()[0].ToString() ?? "";
			}
			return "-";
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000458F2 File Offset: 0x00043AF2
		public static string RudderLateralInputToShortText(float input)
		{
			return input.ToString();
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x000458FC File Offset: 0x00043AFC
		public static string ToShortText(this SailInput input)
		{
			return input.ToString()[0].ToString() ?? "";
		}
	}
}
