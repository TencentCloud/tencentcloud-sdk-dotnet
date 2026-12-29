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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class NotebookDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>notebook  ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>notebook 名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>生命周期脚本</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifecycleScriptId")]
        public string LifecycleScriptId{ get; set; }

        /// <summary>
        /// <p>Pod-Name</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodName")]
        public string PodName{ get; set; }

        /// <summary>
        /// <p>Update-Time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>是否访问公网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirectInternetAccess")]
        public bool? DirectInternetAccess{ get; set; }

        /// <summary>
        /// <p>预付费专用资源组</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// <p>标签配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>是否自动停止</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoStopping")]
        public bool? AutoStopping{ get; set; }

        /// <summary>
        /// <p>其他GIT存储库，最多3个，单个<br>长度不超过512字符</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdditionalCodeRepoIds")]
        public string[] AdditionalCodeRepoIds{ get; set; }

        /// <summary>
        /// <p>自动停止时间，单位小时</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutomaticStopTime")]
        public long? AutomaticStopTime{ get; set; }

        /// <summary>
        /// <p>资源配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConf")]
        public ResourceConf ResourceConf{ get; set; }

        /// <summary>
        /// <p>默认GIT存储库，长度不超过512字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultCodeRepoId")]
        public string DefaultCodeRepoId{ get; set; }

        /// <summary>
        /// <p>训练输出</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>是否上报日志</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogEnable")]
        public bool? LogEnable{ get; set; }

        /// <summary>
        /// <p>日志配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public LogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>VPC ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>子网ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>任务状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>运行时长</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuntimeInSeconds")]
        public ulong? RuntimeInSeconds{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>训练开始时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>计费状态，eg：BILLING计费中，ARREARS_STOP欠费停止，NOT_BILLING不在计费中</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeStatus")]
        public string ChargeStatus{ get; set; }

        /// <summary>
        /// <p>是否ROOT权限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RootAccess")]
        public bool? RootAccess{ get; set; }

        /// <summary>
        /// <p>计贺金额信息，eg:2.00元/小时</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingInfos")]
        public string[] BillingInfos{ get; set; }

        /// <summary>
        /// <p>存储卷大小 （单位时GB，最小10GB，必须是10G的倍数）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeSizeInGB")]
        public ulong? VolumeSizeInGB{ get; set; }

        /// <summary>
        /// <p>失败原因</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureReason")]
        public string FailureReason{ get; set; }

        /// <summary>
        /// <p>计算资源付费模式 (- PREPAID：预付费，即包年包月 - POSTPAID_BY_HOUR：按小时后付费)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// <p>后付费资源规格说明</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypeAlias")]
        public string InstanceTypeAlias{ get; set; }

        /// <summary>
        /// <p>预付费资源组名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupName")]
        public string ResourceGroupName{ get; set; }

        /// <summary>
        /// <p>存储的类型。取值包含：<br>    FREE:        预付费的免费存储<br>    CLOUD_PREMIUM： 高性能云硬盘<br>    CLOUD_SSD： SSD云硬盘<br>    CFS:     CFS存储，包含NFS和turbo</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeSourceType")]
        public string VolumeSourceType{ get; set; }

        /// <summary>
        /// <p>CFS存储的配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeSourceCFS")]
        public CFSConfig VolumeSourceCFS{ get; set; }

        /// <summary>
        /// <p>数据配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataConfigs")]
        public DataConfig[] DataConfigs{ get; set; }

        /// <summary>
        /// <p>notebook 信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// <p>数据源来源，eg：WeData_HDFS</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSource")]
        public string DataSource{ get; set; }

        /// <summary>
        /// <p>镜像信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageInfo")]
        public ImageInfo ImageInfo{ get; set; }

        /// <summary>
        /// <p>镜像类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageType")]
        public string ImageType{ get; set; }

        /// <summary>
        /// <p>SSH配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSHConfig")]
        public SSHConfig SSHConfig{ get; set; }

        /// <summary>
        /// <p>GooseFS存储配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeSourceGooseFS")]
        public GooseFS VolumeSourceGooseFS{ get; set; }

        /// <summary>
        /// <p>告警信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Warnings")]
        public Warning[] Warnings{ get; set; }

        /// <summary>
        /// <p>子用户ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUin")]
        public string SubUin{ get; set; }

        /// <summary>
        /// <p>调度节点ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupInstanceId")]
        public string ResourceGroupInstanceId{ get; set; }

        /// <summary>
        /// <p>子用户名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubUinName")]
        public string SubUinName{ get; set; }

        /// <summary>
        /// <p>任务实例创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobCreateTime")]
        public string JobCreateTime{ get; set; }

        /// <summary>
        /// <p>Appid</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>自定义环境变量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Envs")]
        public EnvVar[] Envs{ get; set; }

        /// <summary>
        /// <p>自定义端口暴露</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposePortConfig")]
        public ExposePortConfig ExposePortConfig{ get; set; }

        /// <summary>
        /// <p>系统盘信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDiskConfig")]
        public SystemDiskConfig SystemDiskConfig{ get; set; }

        /// <summary>
        /// <p>项目ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TiProjectId")]
        public string TiProjectId{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Isaac Sim GUI 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsaacSimConfig")]
        public IsaacSimConfig IsaacSimConfig{ get; set; }

        /// <summary>
        /// <p>运行记录列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunRecords")]
        public NotebookRunRecord[] RunRecords{ get; set; }

        /// <summary>
        /// <p>最后操作者信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestOperatorInfo")]
        public OperatorInfo LatestOperatorInfo{ get; set; }

        /// <summary>
        /// <p>Worker配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkerConfig")]
        public WorkerConfig WorkerConfig{ get; set; }

        /// <summary>
        /// <p>是否有 worker 实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasWorkerInstance")]
        public bool? HasWorkerInstance{ get; set; }

        /// <summary>
        /// <p>错误标题说明</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureTitle")]
        public string FailureTitle{ get; set; }

        /// <summary>
        /// <p>发生错误的实例 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureInstanceIds")]
        public string[] FailureInstanceIds{ get; set; }

        /// <summary>
        /// <p>开发机调度策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulePolicy")]
        public NotebookSchedulePolicy SchedulePolicy{ get; set; }

        /// <summary>
        /// <p>开始排队时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartScheduleTime")]
        public string StartScheduleTime{ get; set; }

        /// <summary>
        /// <p>资源供应属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceSupplyAttribute")]
        public ResourceSupplyAttribute ResourceSupplyAttribute{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "LifecycleScriptId", this.LifecycleScriptId);
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "DirectInternetAccess", this.DirectInternetAccess);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "AutoStopping", this.AutoStopping);
            this.SetParamArraySimple(map, prefix + "AdditionalCodeRepoIds.", this.AdditionalCodeRepoIds);
            this.SetParamSimple(map, prefix + "AutomaticStopTime", this.AutomaticStopTime);
            this.SetParamObj(map, prefix + "ResourceConf.", this.ResourceConf);
            this.SetParamSimple(map, prefix + "DefaultCodeRepoId", this.DefaultCodeRepoId);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "LogEnable", this.LogEnable);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "RuntimeInSeconds", this.RuntimeInSeconds);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "ChargeStatus", this.ChargeStatus);
            this.SetParamSimple(map, prefix + "RootAccess", this.RootAccess);
            this.SetParamArraySimple(map, prefix + "BillingInfos.", this.BillingInfos);
            this.SetParamSimple(map, prefix + "VolumeSizeInGB", this.VolumeSizeInGB);
            this.SetParamSimple(map, prefix + "FailureReason", this.FailureReason);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "InstanceTypeAlias", this.InstanceTypeAlias);
            this.SetParamSimple(map, prefix + "ResourceGroupName", this.ResourceGroupName);
            this.SetParamSimple(map, prefix + "VolumeSourceType", this.VolumeSourceType);
            this.SetParamObj(map, prefix + "VolumeSourceCFS.", this.VolumeSourceCFS);
            this.SetParamArrayObj(map, prefix + "DataConfigs.", this.DataConfigs);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "DataSource", this.DataSource);
            this.SetParamObj(map, prefix + "ImageInfo.", this.ImageInfo);
            this.SetParamSimple(map, prefix + "ImageType", this.ImageType);
            this.SetParamObj(map, prefix + "SSHConfig.", this.SSHConfig);
            this.SetParamObj(map, prefix + "VolumeSourceGooseFS.", this.VolumeSourceGooseFS);
            this.SetParamArrayObj(map, prefix + "Warnings.", this.Warnings);
            this.SetParamSimple(map, prefix + "SubUin", this.SubUin);
            this.SetParamSimple(map, prefix + "ResourceGroupInstanceId", this.ResourceGroupInstanceId);
            this.SetParamSimple(map, prefix + "SubUinName", this.SubUinName);
            this.SetParamSimple(map, prefix + "JobCreateTime", this.JobCreateTime);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamArrayObj(map, prefix + "Envs.", this.Envs);
            this.SetParamObj(map, prefix + "ExposePortConfig.", this.ExposePortConfig);
            this.SetParamObj(map, prefix + "SystemDiskConfig.", this.SystemDiskConfig);
            this.SetParamSimple(map, prefix + "TiProjectId", this.TiProjectId);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "IsaacSimConfig.", this.IsaacSimConfig);
            this.SetParamArrayObj(map, prefix + "RunRecords.", this.RunRecords);
            this.SetParamObj(map, prefix + "LatestOperatorInfo.", this.LatestOperatorInfo);
            this.SetParamObj(map, prefix + "WorkerConfig.", this.WorkerConfig);
            this.SetParamSimple(map, prefix + "HasWorkerInstance", this.HasWorkerInstance);
            this.SetParamSimple(map, prefix + "FailureTitle", this.FailureTitle);
            this.SetParamArraySimple(map, prefix + "FailureInstanceIds.", this.FailureInstanceIds);
            this.SetParamObj(map, prefix + "SchedulePolicy.", this.SchedulePolicy);
            this.SetParamSimple(map, prefix + "StartScheduleTime", this.StartScheduleTime);
            this.SetParamObj(map, prefix + "ResourceSupplyAttribute.", this.ResourceSupplyAttribute);
        }
    }
}

