using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Network
{
	// Token: 0x020003C0 RID: 960
	public static class DebugNetworkEventStatistics
	{
		// Token: 0x140000A9 RID: 169
		// (add) Token: 0x060035EC RID: 13804 RVA: 0x000DE4A0 File Offset: 0x000DC6A0
		// (remove) Token: 0x060035ED RID: 13805 RVA: 0x000DE4D4 File Offset: 0x000DC6D4
		public static event Action<IEnumerable<DebugNetworkEventStatistics.TotalEventData>> OnEventDataUpdated;

		// Token: 0x140000AA RID: 170
		// (add) Token: 0x060035EE RID: 13806 RVA: 0x000DE508 File Offset: 0x000DC708
		// (remove) Token: 0x060035EF RID: 13807 RVA: 0x000DE53C File Offset: 0x000DC73C
		public static event Action<DebugNetworkEventStatistics.PerSecondEventData> OnPerSecondEventDataUpdated;

		// Token: 0x140000AB RID: 171
		// (add) Token: 0x060035F0 RID: 13808 RVA: 0x000DE570 File Offset: 0x000DC770
		// (remove) Token: 0x060035F1 RID: 13809 RVA: 0x000DE5A4 File Offset: 0x000DC7A4
		public static event Action<IEnumerable<float>> OnFPSEventUpdated;

		// Token: 0x140000AC RID: 172
		// (add) Token: 0x060035F2 RID: 13810 RVA: 0x000DE5D8 File Offset: 0x000DC7D8
		// (remove) Token: 0x060035F3 RID: 13811 RVA: 0x000DE60C File Offset: 0x000DC80C
		public static event Action OnOpenExternalMonitor;

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x060035F4 RID: 13812 RVA: 0x000DE63F File Offset: 0x000DC83F
		// (set) Token: 0x060035F5 RID: 13813 RVA: 0x000DE646 File Offset: 0x000DC846
		public static int SamplesPerSecond
		{
			get
			{
				return DebugNetworkEventStatistics._samplesPerSecond;
			}
			set
			{
				DebugNetworkEventStatistics._samplesPerSecond = value;
				DebugNetworkEventStatistics.MaxGraphPointCount = value * 5;
			}
		} = 10;

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x060035F6 RID: 13814 RVA: 0x000DE656 File Offset: 0x000DC856
		// (set) Token: 0x060035F7 RID: 13815 RVA: 0x000DE65D File Offset: 0x000DC85D
		public static bool IsActive { get; private set; }

		// Token: 0x060035F9 RID: 13817 RVA: 0x000DE730 File Offset: 0x000DC930
		internal static void StartEvent(string eventName, int eventType)
		{
			if (!DebugNetworkEventStatistics.IsActive)
			{
				return;
			}
			DebugNetworkEventStatistics._curEventType = eventType;
			if (!DebugNetworkEventStatistics._statistics.ContainsKey(DebugNetworkEventStatistics._curEventType))
			{
				DebugNetworkEventStatistics._statistics.Add(DebugNetworkEventStatistics._curEventType, new DebugNetworkEventStatistics.PerEventData
				{
					Name = eventName
				});
			}
			DebugNetworkEventStatistics._statistics[DebugNetworkEventStatistics._curEventType].Count++;
			DebugNetworkEventStatistics._totalData.TotalCount++;
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x000DE7A8 File Offset: 0x000DC9A8
		internal static void EndEvent()
		{
			if (!DebugNetworkEventStatistics.IsActive)
			{
				return;
			}
			DebugNetworkEventStatistics.PerEventData perEventData = DebugNetworkEventStatistics._statistics[DebugNetworkEventStatistics._curEventType];
			perEventData.DataSize = perEventData.TotalDataSize / perEventData.Count;
			DebugNetworkEventStatistics._curEventType = -1;
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x000DE7E6 File Offset: 0x000DC9E6
		internal static void AddDataToStatistic(int bitCount)
		{
			if (!DebugNetworkEventStatistics.IsActive)
			{
				return;
			}
			DebugNetworkEventStatistics._statistics[DebugNetworkEventStatistics._curEventType].TotalDataSize += bitCount;
			DebugNetworkEventStatistics._totalData.TotalDataSize += bitCount;
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x000DE81E File Offset: 0x000DCA1E
		public static void OpenExternalMonitor()
		{
			if (DebugNetworkEventStatistics.OnOpenExternalMonitor != null)
			{
				DebugNetworkEventStatistics.OnOpenExternalMonitor();
			}
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x000DE831 File Offset: 0x000DCA31
		public static void ControlActivate()
		{
			DebugNetworkEventStatistics.IsActive = true;
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x000DE839 File Offset: 0x000DCA39
		public static void ControlDeactivate()
		{
			DebugNetworkEventStatistics.IsActive = false;
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x000DE841 File Offset: 0x000DCA41
		public static void ControlJustDump()
		{
			DebugNetworkEventStatistics.DumpData();
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x000DE848 File Offset: 0x000DCA48
		public static void ControlDumpAll()
		{
			DebugNetworkEventStatistics.DumpData();
			DebugNetworkEventStatistics.DumpReplicationData();
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x000DE854 File Offset: 0x000DCA54
		public static void ControlClear()
		{
			DebugNetworkEventStatistics.Clear();
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x000DE85B File Offset: 0x000DCA5B
		public static void ClearNetGraphs()
		{
			DebugNetworkEventStatistics._eventSamples.Clear();
			DebugNetworkEventStatistics._lossSamples.Clear();
			DebugNetworkEventStatistics._prevEventData = new DebugNetworkEventStatistics.TotalEventData();
			DebugNetworkEventStatistics._currEventData = new DebugNetworkEventStatistics.TotalEventData();
			DebugNetworkEventStatistics._collectSampleCheck = 0f;
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x000DE88F File Offset: 0x000DCA8F
		public static void ClearFpsGraph()
		{
			DebugNetworkEventStatistics._fpsSamplesUntilNextSampling.Clear();
			DebugNetworkEventStatistics._fpsSamples.Clear();
			DebugNetworkEventStatistics._collectFpsSampleCheck = 0f;
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x000DE8AF File Offset: 0x000DCAAF
		public static void ControlClearAll()
		{
			DebugNetworkEventStatistics.Clear();
			DebugNetworkEventStatistics.ClearFpsGraph();
			DebugNetworkEventStatistics.ClearNetGraphs();
			DebugNetworkEventStatistics.ClearReplicationData();
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x000DE8C5 File Offset: 0x000DCAC5
		public static void ControlDumpReplicationData()
		{
			DebugNetworkEventStatistics.DumpReplicationData();
			DebugNetworkEventStatistics.ClearReplicationData();
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x000DE8D4 File Offset: 0x000DCAD4
		public static void EndTick(float dt)
		{
			if (DebugNetworkEventStatistics._useImgui && Input.DebugInput.IsHotKeyPressed("DebugNetworkEventStatisticsHotkeyToggleActive"))
			{
				DebugNetworkEventStatistics.ToggleActive();
				if (DebugNetworkEventStatistics.IsActive)
				{
					Imgui.NewFrame();
				}
			}
			if (!DebugNetworkEventStatistics.IsActive)
			{
				return;
			}
			DebugNetworkEventStatistics._totalData.TotalTime += dt;
			DebugNetworkEventStatistics._totalData.TotalFrameCount++;
			if (DebugNetworkEventStatistics._useImgui)
			{
				Imgui.BeginMainThreadScope();
				Imgui.Begin("Network panel");
				if (Imgui.Button("Disable Network Panel"))
				{
					DebugNetworkEventStatistics.ToggleActive();
				}
				Imgui.Separator();
				if (Imgui.Button("Show Upload Data (screen)"))
				{
					DebugNetworkEventStatistics._showUploadDataText = !DebugNetworkEventStatistics._showUploadDataText;
				}
				Imgui.Separator();
				if (Imgui.Button("Clear Data"))
				{
					DebugNetworkEventStatistics.Clear();
				}
				if (Imgui.Button("Dump Data (console)"))
				{
					DebugNetworkEventStatistics.DumpData();
				}
				Imgui.Separator();
				if (Imgui.Button("Clear Replication Data"))
				{
					DebugNetworkEventStatistics.ClearReplicationData();
				}
				if (Imgui.Button("Dump Replication Data (console)"))
				{
					DebugNetworkEventStatistics.DumpReplicationData();
				}
				if (Imgui.Button("Dump & Clear Replication Data (console)"))
				{
					DebugNetworkEventStatistics.DumpReplicationData();
					DebugNetworkEventStatistics.ClearReplicationData();
				}
				if (DebugNetworkEventStatistics._showUploadDataText)
				{
					Imgui.Separator();
					DebugNetworkEventStatistics.ShowUploadData();
				}
				Imgui.End();
			}
			if (!DebugNetworkEventStatistics.IsActive)
			{
				return;
			}
			DebugNetworkEventStatistics.CollectFpsSample(dt);
			DebugNetworkEventStatistics._collectSampleCheck += dt;
			if (DebugNetworkEventStatistics._collectSampleCheck >= 1f / (float)DebugNetworkEventStatistics.SamplesPerSecond)
			{
				DebugNetworkEventStatistics._currEventData = DebugNetworkEventStatistics.GetCurrentEventData();
				if (DebugNetworkEventStatistics._currEventData.HasData && DebugNetworkEventStatistics._prevEventData.HasData && DebugNetworkEventStatistics._currEventData != DebugNetworkEventStatistics._prevEventData)
				{
					DebugNetworkEventStatistics._lossSamples.Enqueue(GameNetwork.GetAveragePacketLossRatio());
					DebugNetworkEventStatistics._eventSamples.Enqueue(DebugNetworkEventStatistics._currEventData - DebugNetworkEventStatistics._prevEventData);
					DebugNetworkEventStatistics._prevEventData = DebugNetworkEventStatistics._currEventData;
					if (DebugNetworkEventStatistics._eventSamples.Count > DebugNetworkEventStatistics.MaxGraphPointCount)
					{
						DebugNetworkEventStatistics._eventSamples.Dequeue();
						DebugNetworkEventStatistics._lossSamples.Dequeue();
					}
					if (DebugNetworkEventStatistics._eventSamples.Count >= DebugNetworkEventStatistics.SamplesPerSecond)
					{
						List<DebugNetworkEventStatistics.TotalEventData> range = DebugNetworkEventStatistics._eventSamples.ToList<DebugNetworkEventStatistics.TotalEventData>().GetRange(DebugNetworkEventStatistics._eventSamples.Count - DebugNetworkEventStatistics.SamplesPerSecond, DebugNetworkEventStatistics.SamplesPerSecond);
						DebugNetworkEventStatistics.UploadPerSecondEventData = new DebugNetworkEventStatistics.PerSecondEventData(range.Sum((DebugNetworkEventStatistics.TotalEventData x) => x.TotalUpload), range.Sum((DebugNetworkEventStatistics.TotalEventData x) => x.TotalConstantsUpload), range.Sum((DebugNetworkEventStatistics.TotalEventData x) => x.TotalReliableUpload), range.Sum((DebugNetworkEventStatistics.TotalEventData x) => x.TotalReplicationUpload), range.Sum((DebugNetworkEventStatistics.TotalEventData x) => x.TotalUnreliableUpload), range.Sum((DebugNetworkEventStatistics.TotalEventData x) => x.TotalOtherUpload));
						if (DebugNetworkEventStatistics.OnPerSecondEventDataUpdated != null)
						{
							DebugNetworkEventStatistics.OnPerSecondEventDataUpdated(DebugNetworkEventStatistics.UploadPerSecondEventData);
						}
					}
					if (DebugNetworkEventStatistics.OnEventDataUpdated != null)
					{
						DebugNetworkEventStatistics.OnEventDataUpdated(DebugNetworkEventStatistics._eventSamples.ToList<DebugNetworkEventStatistics.TotalEventData>());
					}
					DebugNetworkEventStatistics._collectSampleCheck -= 1f / (float)DebugNetworkEventStatistics.SamplesPerSecond;
				}
			}
			if (DebugNetworkEventStatistics._useImgui)
			{
				Imgui.Begin("Network Graph panel");
				float[] array = (from x in DebugNetworkEventStatistics._eventSamples
				select (float)x.TotalUpload / 8192f).ToArray<float>();
				float num = (array.Length != 0) ? array.Max() : 0f;
				DebugNetworkEventStatistics._targetMaxGraphHeight = (DebugNetworkEventStatistics._useAbsoluteMaximum ? MathF.Max(num, DebugNetworkEventStatistics._targetMaxGraphHeight) : num);
				float amount = MBMath.ClampFloat(3f * dt, 0f, 1f);
				DebugNetworkEventStatistics._curMaxGraphHeight = MBMath.Lerp(DebugNetworkEventStatistics._curMaxGraphHeight, DebugNetworkEventStatistics._targetMaxGraphHeight, amount, 1E-05f);
				if (DebugNetworkEventStatistics.UploadPerSecondEventData != null)
				{
					Imgui.Text(string.Concat(new object[]
					{
						"Taking ",
						DebugNetworkEventStatistics.SamplesPerSecond,
						" samples per second. Total KiB per second:",
						(float)DebugNetworkEventStatistics.UploadPerSecondEventData.TotalUploadPerSecond / 8192f
					}));
				}
				float[] values = (from x in DebugNetworkEventStatistics._eventSamples
				select (float)x.TotalConstantsUpload / 8192f).ToArray<float>();
				Imgui.PlotLines("", values, DebugNetworkEventStatistics._eventSamples.Count, 0, "Constants upload (in KiB)", 0f, DebugNetworkEventStatistics._curMaxGraphHeight, 400f, 45f, 4);
				Imgui.SameLine(0f, 0f);
				Imgui.Text("Y-range: " + DebugNetworkEventStatistics._curMaxGraphHeight);
				float[] values2 = (from x in DebugNetworkEventStatistics._eventSamples
				select (float)x.TotalReliableUpload / 8192f).ToArray<float>();
				Imgui.PlotLines("", values2, DebugNetworkEventStatistics._eventSamples.Count, 0, "Reliable upload (in KiB)", 0f, DebugNetworkEventStatistics._curMaxGraphHeight, 400f, 45f, 4);
				Imgui.SameLine(0f, 0f);
				Imgui.Text("Y-range: " + DebugNetworkEventStatistics._curMaxGraphHeight);
				float[] values3 = (from x in DebugNetworkEventStatistics._eventSamples
				select (float)x.TotalReplicationUpload / 8192f).ToArray<float>();
				Imgui.PlotLines("", values3, DebugNetworkEventStatistics._eventSamples.Count, 0, "Replication upload (in KiB)", 0f, DebugNetworkEventStatistics._curMaxGraphHeight, 400f, 45f, 4);
				Imgui.SameLine(0f, 0f);
				Imgui.Text("Y-range: " + DebugNetworkEventStatistics._curMaxGraphHeight);
				float[] values4 = (from x in DebugNetworkEventStatistics._eventSamples
				select (float)x.TotalUnreliableUpload / 8192f).ToArray<float>();
				Imgui.PlotLines("", values4, DebugNetworkEventStatistics._eventSamples.Count, 0, "Unreliable upload (in KiB)", 0f, DebugNetworkEventStatistics._curMaxGraphHeight, 400f, 45f, 4);
				Imgui.SameLine(0f, 0f);
				Imgui.Text("Y-range: " + DebugNetworkEventStatistics._curMaxGraphHeight);
				float[] values5 = (from x in DebugNetworkEventStatistics._eventSamples
				select (float)x.TotalOtherUpload / 8192f).ToArray<float>();
				Imgui.PlotLines("", values5, DebugNetworkEventStatistics._eventSamples.Count, 0, "Other upload (in KiB)", 0f, DebugNetworkEventStatistics._curMaxGraphHeight, 400f, 45f, 4);
				Imgui.SameLine(0f, 0f);
				Imgui.Text("Y-range: " + DebugNetworkEventStatistics._curMaxGraphHeight);
				Imgui.Separator();
				float[] values6 = (from x in DebugNetworkEventStatistics._eventSamples
				select (float)x.TotalUpload / (float)x.TotalPackets / 8f).ToArray<float>();
				Imgui.PlotLines("", values6, DebugNetworkEventStatistics._eventSamples.Count, 0, "Data per package (in B)", 0f, 1400f, 400f, 45f, 4);
				Imgui.SameLine(0f, 0f);
				Imgui.Text("Y-range: " + 1400);
				Imgui.Separator();
				float num2 = (DebugNetworkEventStatistics._lossSamples.Count > 0) ? DebugNetworkEventStatistics._lossSamples.Max() : 0f;
				DebugNetworkEventStatistics._targetMaxLossGraphHeight = (DebugNetworkEventStatistics._useAbsoluteMaximum ? MathF.Max(num2, DebugNetworkEventStatistics._targetMaxLossGraphHeight) : num2);
				float amount2 = MBMath.ClampFloat(3f * dt, 0f, 1f);
				DebugNetworkEventStatistics._currMaxLossGraphHeight = MBMath.Lerp(DebugNetworkEventStatistics._currMaxLossGraphHeight, DebugNetworkEventStatistics._targetMaxLossGraphHeight, amount2, 1E-05f);
				Imgui.PlotLines("", DebugNetworkEventStatistics._lossSamples.ToArray(), DebugNetworkEventStatistics._lossSamples.Count, 0, "Averaged loss ratio", 0f, DebugNetworkEventStatistics._currMaxLossGraphHeight, 400f, 45f, 4);
				Imgui.SameLine(0f, 0f);
				Imgui.Text("Y-range: " + DebugNetworkEventStatistics._currMaxLossGraphHeight);
				Imgui.Checkbox("Use absolute Maximum", ref DebugNetworkEventStatistics._useAbsoluteMaximum);
				Imgui.End();
			}
			Imgui.EndMainThreadScope();
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x000DF140 File Offset: 0x000DD340
		private static void CollectFpsSample(float dt)
		{
			if (DebugNetworkEventStatistics.TrackFps)
			{
				float fps = Utilities.GetFps();
				if (!float.IsInfinity(fps) && !float.IsNegativeInfinity(fps) && !float.IsNaN(fps))
				{
					DebugNetworkEventStatistics._fpsSamplesUntilNextSampling.Add(fps);
				}
				DebugNetworkEventStatistics._collectFpsSampleCheck += dt;
				if (DebugNetworkEventStatistics._collectFpsSampleCheck >= 1f / (float)DebugNetworkEventStatistics.SamplesPerSecond)
				{
					if (DebugNetworkEventStatistics._fpsSamplesUntilNextSampling.Count > 0)
					{
						DebugNetworkEventStatistics._fpsSamples.Enqueue(DebugNetworkEventStatistics._fpsSamplesUntilNextSampling.Min());
						DebugNetworkEventStatistics._fpsSamplesUntilNextSampling.Clear();
						if (DebugNetworkEventStatistics._fpsSamples.Count > DebugNetworkEventStatistics.MaxGraphPointCount)
						{
							DebugNetworkEventStatistics._fpsSamples.Dequeue();
						}
						Action<IEnumerable<float>> onFPSEventUpdated = DebugNetworkEventStatistics.OnFPSEventUpdated;
						if (onFPSEventUpdated != null)
						{
							onFPSEventUpdated(DebugNetworkEventStatistics._fpsSamples.ToList<float>());
						}
					}
					DebugNetworkEventStatistics._collectFpsSampleCheck -= 1f / (float)DebugNetworkEventStatistics.SamplesPerSecond;
				}
			}
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x000DF217 File Offset: 0x000DD417
		private static void ToggleActive()
		{
			DebugNetworkEventStatistics.IsActive = !DebugNetworkEventStatistics.IsActive;
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x000DF226 File Offset: 0x000DD426
		private static void Clear()
		{
			DebugNetworkEventStatistics._totalData = new DebugNetworkEventStatistics.TotalData();
			DebugNetworkEventStatistics._statistics = new Dictionary<int, DebugNetworkEventStatistics.PerEventData>();
			GameNetwork.ResetDebugUploads();
			DebugNetworkEventStatistics._curEventType = -1;
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x000DF248 File Offset: 0x000DD448
		private static void DumpData()
		{
			MBStringBuilder mbstringBuilder = default(MBStringBuilder);
			mbstringBuilder.Initialize(16, "DumpData");
			mbstringBuilder.AppendLine();
			mbstringBuilder.AppendLine<string>("///GENERAL DATA///");
			mbstringBuilder.AppendLine<string>("Total elapsed time: " + DebugNetworkEventStatistics._totalData.TotalTime + " seconds.");
			mbstringBuilder.AppendLine<string>("Total frame count: " + DebugNetworkEventStatistics._totalData.TotalFrameCount);
			mbstringBuilder.AppendLine<string>("Total avg packet count: " + (int)(DebugNetworkEventStatistics._totalData.TotalTime / 60f));
			mbstringBuilder.AppendLine<string>("Total event data size: " + DebugNetworkEventStatistics._totalData.TotalDataSize + " bits.");
			mbstringBuilder.AppendLine<string>("Total event count: " + DebugNetworkEventStatistics._totalData.TotalCount);
			mbstringBuilder.AppendLine();
			mbstringBuilder.AppendLine<string>("///ALL DATA///");
			List<DebugNetworkEventStatistics.PerEventData> list = new List<DebugNetworkEventStatistics.PerEventData>();
			list.AddRange(DebugNetworkEventStatistics._statistics.Values);
			list.Sort();
			foreach (DebugNetworkEventStatistics.PerEventData perEventData in list)
			{
				mbstringBuilder.AppendLine<string>("Event name: " + perEventData.Name);
				mbstringBuilder.AppendLine<string>("\tEvent size (for one event): " + perEventData.DataSize + " bits.");
				mbstringBuilder.AppendLine<string>("\tTotal count: " + perEventData.Count);
				mbstringBuilder.AppendLine<string>(string.Concat(new object[]
				{
					"\tTotal size: ",
					perEventData.TotalDataSize,
					"bits | ~",
					perEventData.TotalDataSize / 8 + ((perEventData.TotalDataSize % 8 == 0) ? 0 : 1),
					" bytes."
				}));
				mbstringBuilder.AppendLine<string>("\tTotal count per frame: " + (float)perEventData.Count / (float)DebugNetworkEventStatistics._totalData.TotalFrameCount);
				mbstringBuilder.AppendLine<string>("\tTotal size per frame: " + (float)perEventData.TotalDataSize / (float)DebugNetworkEventStatistics._totalData.TotalFrameCount + " bits per frame.");
				mbstringBuilder.AppendLine();
			}
			DebugNetworkEventStatistics.GetFormattedDebugUploadDataOutput(ref mbstringBuilder);
			mbstringBuilder.AppendLine<string>("NetworkEventStaticticsLogLength: " + mbstringBuilder.Length + "\n");
			MBDebug.Print(mbstringBuilder.ToStringAndRelease(), 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x000DF504 File Offset: 0x000DD704
		private static void GetFormattedDebugUploadDataOutput(ref MBStringBuilder outStr)
		{
			GameNetwork.DebugNetworkPacketStatisticsStruct debugNetworkPacketStatisticsStruct = default(GameNetwork.DebugNetworkPacketStatisticsStruct);
			GameNetwork.DebugNetworkPositionCompressionStatisticsStruct debugNetworkPositionCompressionStatisticsStruct = default(GameNetwork.DebugNetworkPositionCompressionStatisticsStruct);
			GameNetwork.GetDebugUploadsInBits(ref debugNetworkPacketStatisticsStruct, ref debugNetworkPositionCompressionStatisticsStruct);
			outStr.AppendLine<string>("REAL NETWORK UPLOAD PERCENTS");
			if (debugNetworkPacketStatisticsStruct.TotalUpload == 0)
			{
				outStr.AppendLine<string>("Total Upload is ZERO");
				return;
			}
			int num = debugNetworkPacketStatisticsStruct.TotalUpload - (debugNetworkPacketStatisticsStruct.TotalConstantsUpload + debugNetworkPacketStatisticsStruct.TotalReliableEventUpload + debugNetworkPacketStatisticsStruct.TotalReplicationUpload + debugNetworkPacketStatisticsStruct.TotalUnreliableEventUpload);
			if (num == debugNetworkPacketStatisticsStruct.TotalUpload)
			{
				outStr.AppendLine<string>("USE_DEBUG_NETWORK_PACKET_PERCENTS not defined!");
			}
			else
			{
				outStr.AppendLine<string>("\tAverage Ping: " + debugNetworkPacketStatisticsStruct.AveragePingTime);
				outStr.AppendLine<string>("\tTime out period: " + debugNetworkPacketStatisticsStruct.TimeOutPeriod);
				outStr.AppendLine<string>("\tLost Percent: " + debugNetworkPacketStatisticsStruct.LostPercent);
				outStr.AppendLine<string>("\tlost_count: " + debugNetworkPacketStatisticsStruct.LostCount);
				outStr.AppendLine<string>("\ttotal_count_on_lost_check: " + debugNetworkPacketStatisticsStruct.TotalCountOnLostCheck);
				outStr.AppendLine<string>("\tround_trip_time: " + debugNetworkPacketStatisticsStruct.RoundTripTime);
				float num2 = (float)debugNetworkPacketStatisticsStruct.TotalUpload;
				float num3 = 1f / (float)debugNetworkPacketStatisticsStruct.TotalPackets;
				outStr.AppendLine<string>(string.Concat(new object[]
				{
					"\tConstants Upload: percent: ",
					(float)debugNetworkPacketStatisticsStruct.TotalConstantsUpload / num2 * 100f,
					"; size in bits: ",
					(float)debugNetworkPacketStatisticsStruct.TotalConstantsUpload * num3,
					";"
				}));
				outStr.AppendLine<string>(string.Concat(new object[]
				{
					"\tReliable Upload: percent: ",
					(float)debugNetworkPacketStatisticsStruct.TotalReliableEventUpload / num2 * 100f,
					"; size in bits: ",
					(float)debugNetworkPacketStatisticsStruct.TotalReliableEventUpload * num3,
					";"
				}));
				outStr.AppendLine<string>(string.Concat(new object[]
				{
					"\tReplication Upload: percent: ",
					(float)debugNetworkPacketStatisticsStruct.TotalReplicationUpload / num2 * 100f,
					"; size in bits: ",
					(float)debugNetworkPacketStatisticsStruct.TotalReplicationUpload * num3,
					";"
				}));
				outStr.AppendLine<string>(string.Concat(new object[]
				{
					"\tUnreliable Upload: percent: ",
					(float)debugNetworkPacketStatisticsStruct.TotalUnreliableEventUpload / num2 * 100f,
					"; size in bits: ",
					(float)debugNetworkPacketStatisticsStruct.TotalUnreliableEventUpload * num3,
					";"
				}));
				outStr.AppendLine<string>(string.Concat(new object[]
				{
					"\tOthers (headers, ack etc.) Upload: percent: ",
					(float)num / num2 * 100f,
					"; size in bits: ",
					(float)num * num3,
					";"
				}));
				int num4 = debugNetworkPositionCompressionStatisticsStruct.totalPositionCoarseBitCountX + debugNetworkPositionCompressionStatisticsStruct.totalPositionCoarseBitCountY + debugNetworkPositionCompressionStatisticsStruct.totalPositionCoarseBitCountZ;
				float num5 = 1f / (float)debugNetworkPacketStatisticsStruct.TotalCellPriorityChecks;
				outStr.AppendLine<string>(string.Concat(new object[]
				{
					"\n\tTotal PPS: ",
					(float)debugNetworkPacketStatisticsStruct.TotalPackets / DebugNetworkEventStatistics._totalData.TotalTime,
					"; bps: ",
					(float)debugNetworkPacketStatisticsStruct.TotalUpload / DebugNetworkEventStatistics._totalData.TotalTime,
					";"
				}));
			}
			outStr.AppendLine<string>(string.Concat(new object[]
			{
				"\n\tTotal packets: ",
				debugNetworkPacketStatisticsStruct.TotalPackets,
				"; bits per packet: ",
				(float)debugNetworkPacketStatisticsStruct.TotalUpload / (float)debugNetworkPacketStatisticsStruct.TotalPackets,
				";"
			}));
			outStr.AppendLine<string>("Total Upload: " + debugNetworkPacketStatisticsStruct.TotalUpload + " in bits");
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x000DF8D0 File Offset: 0x000DDAD0
		private static void ShowUploadData()
		{
			MBStringBuilder mbstringBuilder = default(MBStringBuilder);
			mbstringBuilder.Initialize(16, "ShowUploadData");
			DebugNetworkEventStatistics.GetFormattedDebugUploadDataOutput(ref mbstringBuilder);
			string[] array = mbstringBuilder.ToStringAndRelease().Split(new char[]
			{
				'\n'
			});
			for (int i = 0; i < array.Length; i++)
			{
				Imgui.Text(array[i]);
			}
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x000DF928 File Offset: 0x000DDB28
		private static DebugNetworkEventStatistics.TotalEventData GetCurrentEventData()
		{
			GameNetwork.DebugNetworkPacketStatisticsStruct debugNetworkPacketStatisticsStruct = default(GameNetwork.DebugNetworkPacketStatisticsStruct);
			GameNetwork.DebugNetworkPositionCompressionStatisticsStruct debugNetworkPositionCompressionStatisticsStruct = default(GameNetwork.DebugNetworkPositionCompressionStatisticsStruct);
			GameNetwork.GetDebugUploadsInBits(ref debugNetworkPacketStatisticsStruct, ref debugNetworkPositionCompressionStatisticsStruct);
			return new DebugNetworkEventStatistics.TotalEventData(debugNetworkPacketStatisticsStruct.TotalPackets, debugNetworkPacketStatisticsStruct.TotalUpload, debugNetworkPacketStatisticsStruct.TotalConstantsUpload, debugNetworkPacketStatisticsStruct.TotalReliableEventUpload, debugNetworkPacketStatisticsStruct.TotalReplicationUpload, debugNetworkPacketStatisticsStruct.TotalUnreliableEventUpload);
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x000DF977 File Offset: 0x000DDB77
		private static void DumpReplicationData()
		{
			GameNetwork.PrintReplicationTableStatistics();
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x000DF97E File Offset: 0x000DDB7E
		private static void ClearReplicationData()
		{
			GameNetwork.ClearReplicationTableStatistics();
		}

		// Token: 0x0400171F RID: 5919
		private static DebugNetworkEventStatistics.TotalData _totalData = new DebugNetworkEventStatistics.TotalData();

		// Token: 0x04001720 RID: 5920
		private static int _curEventType = -1;

		// Token: 0x04001721 RID: 5921
		private static Dictionary<int, DebugNetworkEventStatistics.PerEventData> _statistics = new Dictionary<int, DebugNetworkEventStatistics.PerEventData>();

		// Token: 0x04001722 RID: 5922
		private static int _samplesPerSecond;

		// Token: 0x04001723 RID: 5923
		public static int MaxGraphPointCount;

		// Token: 0x04001724 RID: 5924
		private static bool _showUploadDataText = false;

		// Token: 0x04001725 RID: 5925
		private static bool _useAbsoluteMaximum = false;

		// Token: 0x04001726 RID: 5926
		private static float _collectSampleCheck = 0f;

		// Token: 0x04001727 RID: 5927
		private static float _collectFpsSampleCheck = 0f;

		// Token: 0x04001728 RID: 5928
		private static float _curMaxGraphHeight = 0f;

		// Token: 0x04001729 RID: 5929
		private static float _targetMaxGraphHeight = 0f;

		// Token: 0x0400172A RID: 5930
		private static float _currMaxLossGraphHeight = 0f;

		// Token: 0x0400172B RID: 5931
		private static float _targetMaxLossGraphHeight = 0f;

		// Token: 0x0400172C RID: 5932
		private static DebugNetworkEventStatistics.PerSecondEventData UploadPerSecondEventData;

		// Token: 0x0400172D RID: 5933
		private static readonly Queue<DebugNetworkEventStatistics.TotalEventData> _eventSamples = new Queue<DebugNetworkEventStatistics.TotalEventData>();

		// Token: 0x0400172E RID: 5934
		private static readonly Queue<float> _lossSamples = new Queue<float>();

		// Token: 0x0400172F RID: 5935
		private static DebugNetworkEventStatistics.TotalEventData _prevEventData = new DebugNetworkEventStatistics.TotalEventData();

		// Token: 0x04001730 RID: 5936
		private static DebugNetworkEventStatistics.TotalEventData _currEventData = new DebugNetworkEventStatistics.TotalEventData();

		// Token: 0x04001731 RID: 5937
		private static readonly List<float> _fpsSamplesUntilNextSampling = new List<float>();

		// Token: 0x04001732 RID: 5938
		private static readonly Queue<float> _fpsSamples = new Queue<float>();

		// Token: 0x04001733 RID: 5939
		private static bool _useImgui = !GameNetwork.IsDedicatedServer;

		// Token: 0x04001734 RID: 5940
		public static bool TrackFps = false;

		// Token: 0x02000689 RID: 1673
		public class TotalEventData
		{
			// Token: 0x060041D3 RID: 16851 RVA: 0x000FE078 File Offset: 0x000FC278
			protected bool Equals(DebugNetworkEventStatistics.TotalEventData other)
			{
				return this.TotalPackets == other.TotalPackets && this.TotalUpload == other.TotalUpload && this.TotalConstantsUpload == other.TotalConstantsUpload && this.TotalReliableUpload == other.TotalReliableUpload && this.TotalReplicationUpload == other.TotalReplicationUpload && this.TotalUnreliableUpload == other.TotalUnreliableUpload && this.TotalOtherUpload == other.TotalOtherUpload;
			}

			// Token: 0x060041D4 RID: 16852 RVA: 0x000FE0E9 File Offset: 0x000FC2E9
			public override bool Equals(object obj)
			{
				return obj != null && (this == obj || (obj.GetType() == base.GetType() && this.Equals((DebugNetworkEventStatistics.TotalEventData)obj)));
			}

			// Token: 0x060041D5 RID: 16853 RVA: 0x000FE118 File Offset: 0x000FC318
			public override int GetHashCode()
			{
				return (((((this.TotalPackets * 397 ^ this.TotalUpload) * 397 ^ this.TotalConstantsUpload) * 397 ^ this.TotalReliableUpload) * 397 ^ this.TotalReplicationUpload) * 397 ^ this.TotalUnreliableUpload) * 397 ^ this.TotalOtherUpload;
			}

			// Token: 0x060041D6 RID: 16854 RVA: 0x000FE179 File Offset: 0x000FC379
			public TotalEventData()
			{
			}

			// Token: 0x060041D7 RID: 16855 RVA: 0x000FE184 File Offset: 0x000FC384
			public TotalEventData(int totalPackets, int totalUpload, int totalConstants, int totalReliable, int totalReplication, int totalUnreliable)
			{
				this.TotalPackets = totalPackets;
				this.TotalUpload = totalUpload;
				this.TotalConstantsUpload = totalConstants;
				this.TotalReliableUpload = totalReliable;
				this.TotalReplicationUpload = totalReplication;
				this.TotalUnreliableUpload = totalUnreliable;
				this.TotalOtherUpload = totalUpload - (totalConstants + totalReliable + totalReplication + totalUnreliable);
			}

			// Token: 0x17000B0C RID: 2828
			// (get) Token: 0x060041D8 RID: 16856 RVA: 0x000FE1D6 File Offset: 0x000FC3D6
			public bool HasData
			{
				get
				{
					return this.TotalUpload > 0;
				}
			}

			// Token: 0x060041D9 RID: 16857 RVA: 0x000FE1E4 File Offset: 0x000FC3E4
			public static DebugNetworkEventStatistics.TotalEventData operator -(DebugNetworkEventStatistics.TotalEventData d1, DebugNetworkEventStatistics.TotalEventData d2)
			{
				return new DebugNetworkEventStatistics.TotalEventData(d1.TotalPackets - d2.TotalPackets, d1.TotalUpload - d2.TotalUpload, d1.TotalConstantsUpload - d2.TotalConstantsUpload, d1.TotalReliableUpload - d2.TotalReliableUpload, d1.TotalReplicationUpload - d2.TotalReplicationUpload, d1.TotalUnreliableUpload - d2.TotalUnreliableUpload);
			}

			// Token: 0x060041DA RID: 16858 RVA: 0x000FE244 File Offset: 0x000FC444
			public static bool operator ==(DebugNetworkEventStatistics.TotalEventData d1, DebugNetworkEventStatistics.TotalEventData d2)
			{
				return d1.TotalPackets == d2.TotalPackets && d1.TotalUpload == d2.TotalUpload && d1.TotalConstantsUpload == d2.TotalConstantsUpload && d1.TotalReliableUpload == d2.TotalReliableUpload && d1.TotalReplicationUpload == d2.TotalReplicationUpload && d1.TotalUnreliableUpload == d2.TotalUnreliableUpload;
			}

			// Token: 0x060041DB RID: 16859 RVA: 0x000FE2A7 File Offset: 0x000FC4A7
			public static bool operator !=(DebugNetworkEventStatistics.TotalEventData d1, DebugNetworkEventStatistics.TotalEventData d2)
			{
				return !(d1 == d2);
			}

			// Token: 0x040022BF RID: 8895
			public readonly int TotalPackets;

			// Token: 0x040022C0 RID: 8896
			public readonly int TotalUpload;

			// Token: 0x040022C1 RID: 8897
			public readonly int TotalConstantsUpload;

			// Token: 0x040022C2 RID: 8898
			public readonly int TotalReliableUpload;

			// Token: 0x040022C3 RID: 8899
			public readonly int TotalReplicationUpload;

			// Token: 0x040022C4 RID: 8900
			public readonly int TotalUnreliableUpload;

			// Token: 0x040022C5 RID: 8901
			public readonly int TotalOtherUpload;
		}

		// Token: 0x0200068A RID: 1674
		private class PerEventData : IComparable<DebugNetworkEventStatistics.PerEventData>
		{
			// Token: 0x060041DC RID: 16860 RVA: 0x000FE2B3 File Offset: 0x000FC4B3
			public int CompareTo(DebugNetworkEventStatistics.PerEventData other)
			{
				return other.TotalDataSize - this.TotalDataSize;
			}

			// Token: 0x040022C6 RID: 8902
			public string Name;

			// Token: 0x040022C7 RID: 8903
			public int DataSize;

			// Token: 0x040022C8 RID: 8904
			public int TotalDataSize;

			// Token: 0x040022C9 RID: 8905
			public int Count;
		}

		// Token: 0x0200068B RID: 1675
		public class PerSecondEventData
		{
			// Token: 0x060041DE RID: 16862 RVA: 0x000FE2CA File Offset: 0x000FC4CA
			public PerSecondEventData(int totalUploadPerSecond, int constantsUploadPerSecond, int reliableUploadPerSecond, int replicationUploadPerSecond, int unreliableUploadPerSecond, int otherUploadPerSecond)
			{
				this.TotalUploadPerSecond = totalUploadPerSecond;
				this.ConstantsUploadPerSecond = constantsUploadPerSecond;
				this.ReliableUploadPerSecond = reliableUploadPerSecond;
				this.ReplicationUploadPerSecond = replicationUploadPerSecond;
				this.UnreliableUploadPerSecond = unreliableUploadPerSecond;
				this.OtherUploadPerSecond = otherUploadPerSecond;
			}

			// Token: 0x040022CA RID: 8906
			public readonly int TotalUploadPerSecond;

			// Token: 0x040022CB RID: 8907
			public readonly int ConstantsUploadPerSecond;

			// Token: 0x040022CC RID: 8908
			public readonly int ReliableUploadPerSecond;

			// Token: 0x040022CD RID: 8909
			public readonly int ReplicationUploadPerSecond;

			// Token: 0x040022CE RID: 8910
			public readonly int UnreliableUploadPerSecond;

			// Token: 0x040022CF RID: 8911
			public readonly int OtherUploadPerSecond;
		}

		// Token: 0x0200068C RID: 1676
		private class TotalData
		{
			// Token: 0x040022D0 RID: 8912
			public float TotalTime;

			// Token: 0x040022D1 RID: 8913
			public int TotalFrameCount;

			// Token: 0x040022D2 RID: 8914
			public int TotalCount;

			// Token: 0x040022D3 RID: 8915
			public int TotalDataSize;
		}
	}
}
