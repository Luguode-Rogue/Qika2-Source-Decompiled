using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002A3 RID: 675
	public struct MissionTime : IComparable<MissionTime>
	{
		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x0600257D RID: 9597 RVA: 0x00088F8B File Offset: 0x0008718B
		public long NumberOfTicks
		{
			get
			{
				return this._numberOfTicks;
			}
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x00088F93 File Offset: 0x00087193
		public MissionTime(long numberOfTicks)
		{
			this._numberOfTicks = numberOfTicks;
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x0600257F RID: 9599 RVA: 0x00088F9C File Offset: 0x0008719C
		private static long CurrentNumberOfTicks
		{
			get
			{
				return Mission.Current.MissionTimeTracker.NumberOfTicks;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06002580 RID: 9600 RVA: 0x00088FAD File Offset: 0x000871AD
		public static MissionTime DeltaTime
		{
			get
			{
				return new MissionTime(Mission.Current.MissionTimeTracker.DeltaTimeInTicks);
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06002581 RID: 9601 RVA: 0x00088FC3 File Offset: 0x000871C3
		private static long DeltaTimeInTicks
		{
			get
			{
				return Mission.Current.MissionTimeTracker.DeltaTimeInTicks;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06002582 RID: 9602 RVA: 0x00088FD4 File Offset: 0x000871D4
		public static MissionTime Now
		{
			get
			{
				return new MissionTime(Mission.Current.MissionTimeTracker.NumberOfTicks);
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002583 RID: 9603 RVA: 0x00088FEA File Offset: 0x000871EA
		public bool IsFuture
		{
			get
			{
				return MissionTime.CurrentNumberOfTicks < this._numberOfTicks;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002584 RID: 9604 RVA: 0x00088FF9 File Offset: 0x000871F9
		public bool IsPast
		{
			get
			{
				return MissionTime.CurrentNumberOfTicks > this._numberOfTicks;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002585 RID: 9605 RVA: 0x00089008 File Offset: 0x00087208
		public bool IsNow
		{
			get
			{
				return MissionTime.CurrentNumberOfTicks == this._numberOfTicks;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002586 RID: 9606 RVA: 0x00089017 File Offset: 0x00087217
		public float ElapsedHours
		{
			get
			{
				return (float)(MissionTime.CurrentNumberOfTicks - this._numberOfTicks) / 3.6E+10f;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002587 RID: 9607 RVA: 0x0008902C File Offset: 0x0008722C
		public float ElapsedSeconds
		{
			get
			{
				return (float)(MissionTime.CurrentNumberOfTicks - this._numberOfTicks) * 1E-07f;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06002588 RID: 9608 RVA: 0x00089041 File Offset: 0x00087241
		public float ElapsedMilliseconds
		{
			get
			{
				return (float)(MissionTime.CurrentNumberOfTicks - this._numberOfTicks) / 10000f;
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x00089056 File Offset: 0x00087256
		public double ToHours
		{
			get
			{
				return (double)this._numberOfTicks / 36000000000.0;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x00089069 File Offset: 0x00087269
		public double ToMinutes
		{
			get
			{
				return (double)this._numberOfTicks / 600000000.0;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600258B RID: 9611 RVA: 0x0008907C File Offset: 0x0008727C
		public double ToSeconds
		{
			get
			{
				return (double)this._numberOfTicks * 1.0000000116860974E-07;
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600258C RID: 9612 RVA: 0x0008908F File Offset: 0x0008728F
		public double ToMilliseconds
		{
			get
			{
				return (double)this._numberOfTicks / 10000.0;
			}
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x000890A2 File Offset: 0x000872A2
		public static MissionTime MillisecondsFromNow(float valueInMilliseconds)
		{
			return new MissionTime((long)(valueInMilliseconds * 10000f + (float)MissionTime.CurrentNumberOfTicks));
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x000890B8 File Offset: 0x000872B8
		public static MissionTime SecondsFromNow(float valueInSeconds)
		{
			return new MissionTime((long)(valueInSeconds * 10000000f + (float)MissionTime.CurrentNumberOfTicks));
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x000890CE File Offset: 0x000872CE
		public bool Equals(MissionTime other)
		{
			return this._numberOfTicks == other._numberOfTicks;
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x000890DE File Offset: 0x000872DE
		public override bool Equals(object obj)
		{
			return obj != null && obj is MissionTime && this.Equals((MissionTime)obj);
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x000890FC File Offset: 0x000872FC
		public override int GetHashCode()
		{
			return this._numberOfTicks.GetHashCode();
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x00089117 File Offset: 0x00087317
		public int CompareTo(MissionTime other)
		{
			if (this._numberOfTicks == other._numberOfTicks)
			{
				return 0;
			}
			if (this._numberOfTicks > other._numberOfTicks)
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x0008913A File Offset: 0x0008733A
		public static bool operator <(MissionTime x, MissionTime y)
		{
			return x._numberOfTicks < y._numberOfTicks;
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x0008914A File Offset: 0x0008734A
		public static bool operator >(MissionTime x, MissionTime y)
		{
			return x._numberOfTicks > y._numberOfTicks;
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x0008915A File Offset: 0x0008735A
		public static bool operator ==(MissionTime x, MissionTime y)
		{
			return x._numberOfTicks == y._numberOfTicks;
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x0008916A File Offset: 0x0008736A
		public static bool operator !=(MissionTime x, MissionTime y)
		{
			return !(x == y);
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x00089176 File Offset: 0x00087376
		public static bool operator <=(MissionTime x, MissionTime y)
		{
			return x._numberOfTicks <= y._numberOfTicks;
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x00089189 File Offset: 0x00087389
		public static bool operator >=(MissionTime x, MissionTime y)
		{
			return x._numberOfTicks >= y._numberOfTicks;
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x0008919C File Offset: 0x0008739C
		public static MissionTime Milliseconds(float valueInMilliseconds)
		{
			return new MissionTime((long)(valueInMilliseconds * 10000f));
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x000891AB File Offset: 0x000873AB
		public static MissionTime Seconds(float valueInSeconds)
		{
			return new MissionTime((long)(valueInSeconds * 10000000f));
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x000891BA File Offset: 0x000873BA
		public static MissionTime Minutes(float valueInMinutes)
		{
			return new MissionTime((long)(valueInMinutes * 600000000f));
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x000891C9 File Offset: 0x000873C9
		public static MissionTime Hours(float valueInHours)
		{
			return new MissionTime((long)(valueInHours * 3.6E+10f));
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x000891D8 File Offset: 0x000873D8
		public static MissionTime Zero
		{
			get
			{
				return new MissionTime(0L);
			}
		}

		// Token: 0x0600259E RID: 9630 RVA: 0x000891E1 File Offset: 0x000873E1
		public static MissionTime operator +(MissionTime g1, MissionTime g2)
		{
			return new MissionTime(g1._numberOfTicks + g2._numberOfTicks);
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x000891F5 File Offset: 0x000873F5
		public static MissionTime operator -(MissionTime g1, MissionTime g2)
		{
			return new MissionTime(g1._numberOfTicks - g2._numberOfTicks);
		}

		// Token: 0x04000E82 RID: 3714
		public const long TimeTicksPerMilliSecond = 10000L;

		// Token: 0x04000E83 RID: 3715
		public const long TimeTicksPerSecond = 10000000L;

		// Token: 0x04000E84 RID: 3716
		public const long TimeTicksPerMinute = 600000000L;

		// Token: 0x04000E85 RID: 3717
		public const long TimeTicksPerHour = 36000000000L;

		// Token: 0x04000E86 RID: 3718
		public const float InvTimeTicksPerSecond = 1E-07f;

		// Token: 0x04000E87 RID: 3719
		private readonly long _numberOfTicks;
	}
}
