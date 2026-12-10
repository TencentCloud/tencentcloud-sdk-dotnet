/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Oceanus.V20190422.Models
{
    using System.Collections.Generic;

    public class JobV1 : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>作业ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>可用区</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>用户AppId</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// <p>用户UIN</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>创建者UIN</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatorUin")]
        public string CreatorUin{ get; set; }

        /// <summary>
        /// <p>作业名字</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>作业类型，1：sql作业，2：Jar作业</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobType")]
        public long? JobType{ get; set; }

        /// <summary>
        /// <p>作业状态，1：未初始化，2：未发布，3：操作中，4：运行中，5：停止，6：暂停，-1：故障</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>作业创建时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>作业启动时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>作业停止时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StopTime")]
        public string StopTime{ get; set; }

        /// <summary>
        /// <p>作业更新时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>作业累计运行时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalRunMillis")]
        public long? TotalRunMillis{ get; set; }

        /// <summary>
        /// <p>备注信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>操作错误提示信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastOpResult")]
        public string LastOpResult{ get; set; }

        /// <summary>
        /// <p>集群名字</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// <p>最新配置版本号，包括已经删除的版本</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestJobConfigVersion")]
        public long? LatestJobConfigVersion{ get; set; }

        /// <summary>
        /// <p>最新的版本号，不包括已经删除的版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestValidJobConfigVersion")]
        public long? LatestValidJobConfigVersion{ get; set; }

        /// <summary>
        /// <p>已发布的配置版本</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishedJobConfigVersion")]
        public long? PublishedJobConfigVersion{ get; set; }

        /// <summary>
        /// <p>运行的CU数量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningCuNum")]
        public long? RunningCuNum{ get; set; }

        /// <summary>
        /// <p>作业内存规格</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CuMem")]
        public long? CuMem{ get; set; }

        /// <summary>
        /// <p>作业状态描述</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDesc")]
        public string StatusDesc{ get; set; }

        /// <summary>
        /// <p>运行状态时表示单次运行时间</p><p>单位：毫秒</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentRunMillis")]
        public long? CurrentRunMillis{ get; set; }

        /// <summary>
        /// <p>作业所在的集群ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>作业管理WEB UI 入口</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebUIUrl")]
        public string WebUIUrl{ get; set; }

        /// <summary>
        /// <p>作业所在集群类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulerType")]
        public long? SchedulerType{ get; set; }

        /// <summary>
        /// <p>作业所在集群状态</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterStatus")]
        public long? ClusterStatus{ get; set; }

        /// <summary>
        /// <p>细粒度下的运行的CU数量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningCu")]
        public float? RunningCu{ get; set; }

        /// <summary>
        /// <p>作业运行的 Flink 版本</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlinkVersion")]
        public string FlinkVersion{ get; set; }

        /// <summary>
        /// <p>工作空间 SerialId</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceId")]
        public string WorkSpaceId{ get; set; }

        /// <summary>
        /// <p>工作空间名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkSpaceName")]
        public string WorkSpaceName{ get; set; }

        /// <summary>
        /// <p>作业标签</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>作业异常事件信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventInfo")]
        public JobEventInfo EventInfo{ get; set; }

        /// <summary>
        /// <p>描述信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>0:代表没开启调优任务，1:开启智能调优，2:代表定时调优</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScalingType")]
        public long? ScalingType{ get; set; }

        /// <summary>
        /// <p>使用CPU数目</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningCpu")]
        public float? RunningCpu{ get; set; }

        /// <summary>
        /// <p>使用内存数量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningMem")]
        public float? RunningMem{ get; set; }

        /// <summary>
        /// <p>是否开了默认告警</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenJobDefaultAlarm")]
        public long? OpenJobDefaultAlarm{ get; set; }

        /// <summary>
        /// <p>操作中描述</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProgressDesc")]
        public string ProgressDesc{ get; set; }

        /// <summary>
        /// <p>停止持续告警</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContinueAlarm")]
        public long? ContinueAlarm{ get; set; }

        /// <summary>
        /// <p>作业重启次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestartCount")]
        public long? RestartCount{ get; set; }

        /// <summary>
        /// <p>期望是开启默认告警</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpectJobDefaultAlarmStatus")]
        public long? ExpectJobDefaultAlarmStatus{ get; set; }

        /// <summary>
        /// <p>jdk版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JdkVersion")]
        public string JdkVersion{ get; set; }

        /// <summary>
        /// <p>状态桶名字</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StateCOSBucket")]
        public string StateCOSBucket{ get; set; }

        /// <summary>
        /// <p>新的状态桶名字</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewStateCOSBucket")]
        public string NewStateCOSBucket{ get; set; }

        /// <summary>
        /// <p>同类型</p><p>枚举值：</p><ul><li>0： 普通桶</li><li>1： 加速桶</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StateCOSBucketType")]
        public long? StateCOSBucketType{ get; set; }

        /// <summary>
        /// <p>新的桶类型</p><p>枚举值：</p><ul><li>0： 普通桶</li><li>1： 加速桶</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewStateCOSBucketType")]
        public long? NewStateCOSBucketType{ get; set; }

        /// <summary>
        /// <p>健康分数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthScore")]
        public long? HealthScore{ get; set; }

        /// <summary>
        /// <p>最新诊断时间</p><p>参数格式：RFC3339</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastDiagnoseTime")]
        public string LastDiagnoseTime{ get; set; }

        /// <summary>
        /// <p>负责人Uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerUin")]
        public string ManagerUin{ get; set; }

        /// <summary>
        /// <p>启动位点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartupPoint")]
        public string StartupPoint{ get; set; }

        /// <summary>
        /// <p>是否有事件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsEvent")]
        public bool? IsEvent{ get; set; }

        /// <summary>
        /// <p>是否告警</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAlarm")]
        public bool? IsAlarm{ get; set; }

        /// <summary>
        /// <p>Session名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionName")]
        public string SessionName{ get; set; }

        /// <summary>
        /// <p>Session集群SerialId</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionClusterSerialId")]
        public string SessionClusterSerialId{ get; set; }

        /// <summary>
        /// <p>运行模式</p><p>枚举值：</p><ul><li>0： 流</li><li>1： 批</li><li>2： 增量</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningMode")]
        public long? RunningMode{ get; set; }

        /// <summary>
        /// <p>最近运行状态数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecentStatuses")]
        public long?[] RecentStatuses{ get; set; }

        /// <summary>
        /// <p>作业实例数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobInstanceCount")]
        public long? JobInstanceCount{ get; set; }

        /// <summary>
        /// <p>增量作业调度间隔(秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleInterval")]
        public long? ScheduleInterval{ get; set; }

        /// <summary>
        /// <p>增量作业下次触发时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextRunTime")]
        public string NextRunTime{ get; set; }

        /// <summary>
        /// <p>开启调度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleEnabled")]
        public long? ScheduleEnabled{ get; set; }

        /// <summary>
        /// <p>最近运行实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecentInstances")]
        public RecentInstance[] RecentInstances{ get; set; }

        /// <summary>
        /// <p>session集群状态</p><p>枚举值：</p><ul><li>3： 运行中</li><li>1： 停止</li><li>2： 开启中</li><li>4： 开启失败</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionClusterStatus")]
        public long? SessionClusterStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "CreatorUin", this.CreatorUin);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "JobType", this.JobType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "StopTime", this.StopTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "TotalRunMillis", this.TotalRunMillis);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "LastOpResult", this.LastOpResult);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "LatestJobConfigVersion", this.LatestJobConfigVersion);
            this.SetParamSimple(map, prefix + "LatestValidJobConfigVersion", this.LatestValidJobConfigVersion);
            this.SetParamSimple(map, prefix + "PublishedJobConfigVersion", this.PublishedJobConfigVersion);
            this.SetParamSimple(map, prefix + "RunningCuNum", this.RunningCuNum);
            this.SetParamSimple(map, prefix + "CuMem", this.CuMem);
            this.SetParamSimple(map, prefix + "StatusDesc", this.StatusDesc);
            this.SetParamSimple(map, prefix + "CurrentRunMillis", this.CurrentRunMillis);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "WebUIUrl", this.WebUIUrl);
            this.SetParamSimple(map, prefix + "SchedulerType", this.SchedulerType);
            this.SetParamSimple(map, prefix + "ClusterStatus", this.ClusterStatus);
            this.SetParamSimple(map, prefix + "RunningCu", this.RunningCu);
            this.SetParamSimple(map, prefix + "FlinkVersion", this.FlinkVersion);
            this.SetParamSimple(map, prefix + "WorkSpaceId", this.WorkSpaceId);
            this.SetParamSimple(map, prefix + "WorkSpaceName", this.WorkSpaceName);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamObj(map, prefix + "EventInfo.", this.EventInfo);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ScalingType", this.ScalingType);
            this.SetParamSimple(map, prefix + "RunningCpu", this.RunningCpu);
            this.SetParamSimple(map, prefix + "RunningMem", this.RunningMem);
            this.SetParamSimple(map, prefix + "OpenJobDefaultAlarm", this.OpenJobDefaultAlarm);
            this.SetParamSimple(map, prefix + "ProgressDesc", this.ProgressDesc);
            this.SetParamSimple(map, prefix + "ContinueAlarm", this.ContinueAlarm);
            this.SetParamSimple(map, prefix + "RestartCount", this.RestartCount);
            this.SetParamSimple(map, prefix + "ExpectJobDefaultAlarmStatus", this.ExpectJobDefaultAlarmStatus);
            this.SetParamSimple(map, prefix + "JdkVersion", this.JdkVersion);
            this.SetParamSimple(map, prefix + "StateCOSBucket", this.StateCOSBucket);
            this.SetParamSimple(map, prefix + "NewStateCOSBucket", this.NewStateCOSBucket);
            this.SetParamSimple(map, prefix + "StateCOSBucketType", this.StateCOSBucketType);
            this.SetParamSimple(map, prefix + "NewStateCOSBucketType", this.NewStateCOSBucketType);
            this.SetParamSimple(map, prefix + "HealthScore", this.HealthScore);
            this.SetParamSimple(map, prefix + "LastDiagnoseTime", this.LastDiagnoseTime);
            this.SetParamSimple(map, prefix + "ManagerUin", this.ManagerUin);
            this.SetParamSimple(map, prefix + "StartupPoint", this.StartupPoint);
            this.SetParamSimple(map, prefix + "IsEvent", this.IsEvent);
            this.SetParamSimple(map, prefix + "IsAlarm", this.IsAlarm);
            this.SetParamSimple(map, prefix + "SessionName", this.SessionName);
            this.SetParamSimple(map, prefix + "SessionClusterSerialId", this.SessionClusterSerialId);
            this.SetParamSimple(map, prefix + "RunningMode", this.RunningMode);
            this.SetParamArraySimple(map, prefix + "RecentStatuses.", this.RecentStatuses);
            this.SetParamSimple(map, prefix + "JobInstanceCount", this.JobInstanceCount);
            this.SetParamSimple(map, prefix + "ScheduleInterval", this.ScheduleInterval);
            this.SetParamSimple(map, prefix + "NextRunTime", this.NextRunTime);
            this.SetParamSimple(map, prefix + "ScheduleEnabled", this.ScheduleEnabled);
            this.SetParamArrayObj(map, prefix + "RecentInstances.", this.RecentInstances);
            this.SetParamSimple(map, prefix + "SessionClusterStatus", this.SessionClusterStatus);
        }
    }
}

