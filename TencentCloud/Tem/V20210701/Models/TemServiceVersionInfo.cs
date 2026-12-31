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

namespace TencentCloud.Tem.V20210701.Models
{
    using System.Collections.Generic;

    public class TemServiceVersionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 主键
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionId")]
        public string VersionId{ get; set; }

        /// <summary>
        /// 服务id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// 部署方式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployMode")]
        public string DeployMode{ get; set; }

        /// <summary>
        /// jdk版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JdkVersion")]
        public string JdkVersion{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 部署版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployVersion")]
        public string DeployVersion{ get; set; }

        /// <summary>
        /// 发布方式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishMode")]
        public string PublishMode{ get; set; }

        /// <summary>
        /// 启动参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JvmOpts")]
        public string JvmOpts{ get; set; }

        /// <summary>
        /// 初始实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitPodNum")]
        public long? InitPodNum{ get; set; }

        /// <summary>
        /// cpu规格，单位：核
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuSpec")]
        public float? CpuSpec{ get; set; }

        /// <summary>
        /// 内存规格，单位：GiB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemorySpec")]
        public float? MemorySpec{ get; set; }

        /// <summary>
        /// 镜像路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImgRepo")]
        public string ImgRepo{ get; set; }

        /// <summary>
        /// 镜像名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImgName")]
        public string ImgName{ get; set; }

        /// <summary>
        /// 镜像版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImgVersion")]
        public string ImgVersion{ get; set; }

        /// <summary>
        /// 弹性配置
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsInfo")]
        public EsInfo EsInfo{ get; set; }

        /// <summary>
        /// 环境配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvConf")]
        public Pair[] EnvConf{ get; set; }

        /// <summary>
        /// 存储配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageConfs")]
        public StorageConf[] StorageConfs{ get; set; }

        /// <summary>
        /// 运行状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 私有网络
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vpc")]
        public string Vpc{ get; set; }

        /// <summary>
        /// 子网网络
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateDate")]
        public string CreateDate{ get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyDate")]
        public string ModifyDate{ get; set; }

        /// <summary>
        /// 挂载配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageMountConfs")]
        public StorageMountConf[] StorageMountConfs{ get; set; }

        /// <summary>
        /// 版本名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionName")]
        public string VersionName{ get; set; }

        /// <summary>
        /// 日志输出配置
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogOutputConf")]
        public LogOutputConf LogOutputConf{ get; set; }

        /// <summary>
        /// 服务名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        public string ApplicationName{ get; set; }

        /// <summary>
        /// 服务描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationDescription")]
        public string ApplicationDescription{ get; set; }

        /// <summary>
        /// 环境名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentName")]
        public string EnvironmentName{ get; set; }

        /// <summary>
        /// 环境ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentId")]
        public string EnvironmentId{ get; set; }

        /// <summary>
        /// 公网地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicDomain")]
        public string PublicDomain{ get; set; }

        /// <summary>
        /// 是否开通公网访问
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnablePublicAccess")]
        public bool? EnablePublicAccess{ get; set; }

        /// <summary>
        /// 现有的实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentInstances")]
        public long? CurrentInstances{ get; set; }

        /// <summary>
        /// 期望的实例
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpectedInstances")]
        public long? ExpectedInstances{ get; set; }

        /// <summary>
        /// 编程语言
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodingLanguage")]
        public string CodingLanguage{ get; set; }

        /// <summary>
        /// 程序包名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgName")]
        public string PkgName{ get; set; }

        /// <summary>
        /// 是否启用弹性伸缩
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsEnable")]
        public long? EsEnable{ get; set; }

        /// <summary>
        /// 弹性策略
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsStrategy")]
        public long? EsStrategy{ get; set; }

        /// <summary>
        /// 镜像tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageTag")]
        public string ImageTag{ get; set; }

        /// <summary>
        /// 是否启用log
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogEnable")]
        public long? LogEnable{ get; set; }

        /// <summary>
        /// 最小实例数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinAliveInstances")]
        public string MinAliveInstances{ get; set; }

        /// <summary>
        /// 安全组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// 镜像命令
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCommand")]
        public string ImageCommand{ get; set; }

        /// <summary>
        /// 镜像命令参数
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageArgs")]
        public string[] ImageArgs{ get; set; }

        /// <summary>
        /// 是否使用默认注册中心配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseRegistryDefaultConfig")]
        public bool? UseRegistryDefaultConfig{ get; set; }

        /// <summary>
        /// eks 访问设置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Service")]
        public EksService Service{ get; set; }

        /// <summary>
        /// 挂载配置信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SettingConfs")]
        public MountedSettingConf[] SettingConfs{ get; set; }

        /// <summary>
        /// log path数组信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfs")]
        public string[] LogConfs{ get; set; }

        /// <summary>
        /// 启动后立即执行的脚本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostStart")]
        public string PostStart{ get; set; }

        /// <summary>
        /// 停止前执行的脚本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreStop")]
        public string PreStop{ get; set; }

        /// <summary>
        /// 存活探针配置
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Liveness")]
        public HealthCheckConfig Liveness{ get; set; }

        /// <summary>
        /// 就绪探针配置
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Readiness")]
        public HealthCheckConfig Readiness{ get; set; }

        /// <summary>
        /// 弹性策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HorizontalAutoscaler")]
        public HorizontalAutoscaler[] HorizontalAutoscaler{ get; set; }

        /// <summary>
        /// 定时弹性策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CronHorizontalAutoscaler")]
        public CronHorizontalAutoscaler[] CronHorizontalAutoscaler{ get; set; }

        /// <summary>
        /// 应用实际可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zones")]
        public string[] Zones{ get; set; }

        /// <summary>
        /// 最新部署时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastDeployDate")]
        public string LastDeployDate{ get; set; }

        /// <summary>
        /// 最新部署成功时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastDeploySuccessDate")]
        public string LastDeploySuccessDate{ get; set; }

        /// <summary>
        /// 应用所在node信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeInfos")]
        public NodeInfo[] NodeInfos{ get; set; }

        /// <summary>
        /// image类型 -0 为demo -1为正常image
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageType")]
        public long? ImageType{ get; set; }

        /// <summary>
        /// 是否启用调用链组件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableTracing")]
        public ulong? EnableTracing{ get; set; }

        /// <summary>
        /// 是否开启调用链上报，只有 EnableTracing=1 时生效（参数已弃用）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableTracingReport")]
        public ulong? EnableTracingReport{ get; set; }

        /// <summary>
        /// 镜像类型：0-个人镜像、1-企业镜像、2-公有镜像
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoType")]
        public ulong? RepoType{ get; set; }

        /// <summary>
        /// 分批发布子状态：batch_updating、batch_updating_waiting_confirm
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BatchDeployStatus")]
        public string BatchDeployStatus{ get; set; }

        /// <summary>
        /// APM 资源 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApmInstanceId")]
        public string ApmInstanceId{ get; set; }

        /// <summary>
        /// 工作负载信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkloadInfo")]
        public WorkloadInfo WorkloadInfo{ get; set; }

        /// <summary>
        /// 是否启用应用加速
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeedUp")]
        public bool? SpeedUp{ get; set; }

        /// <summary>
        /// 启动检测探针配置
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartupProbe")]
        public HealthCheckConfig StartupProbe{ get; set; }

        /// <summary>
        /// 操作系统版本，可选参数：
        /// - ALPINE
        /// - CENTOS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsFlavour")]
        public string OsFlavour{ get; set; }

        /// <summary>
        /// 镜像仓库server
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoServer")]
        public string RepoServer{ get; set; }

        /// <summary>
        /// 是否正在发布中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnderDeploying")]
        public bool? UnderDeploying{ get; set; }

        /// <summary>
        /// 监控业务指标监控
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnablePrometheusConf")]
        public EnablePrometheusConf EnablePrometheusConf{ get; set; }

        /// <summary>
        /// 是否为手动停止
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoppedManually")]
        public bool? StoppedManually{ get; set; }

        /// <summary>
        /// tcr实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcrInstanceId")]
        public string TcrInstanceId{ get; set; }

        /// <summary>
        /// 1：开始自动metrics采集（open-telemetry）；
        /// 0：关闭metrics采集；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableMetrics")]
        public long? EnableMetrics{ get; set; }

        /// <summary>
        /// 用户AppId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// 用户SubAccountUin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAccountUin")]
        public string SubAccountUin{ get; set; }

        /// <summary>
        /// 用户Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 应用分组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 是否启用注册中心
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRegistry")]
        public long? EnableRegistry{ get; set; }

        /// <summary>
        /// 弹性伸缩数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoscalerList")]
        public Autoscaler[] AutoscalerList{ get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Modifier")]
        public string Modifier{ get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// 部署策略
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployStrategyConf")]
        public DeployStrategyConf DeployStrategyConf{ get; set; }

        /// <summary>
        /// 实例列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodList")]
        public DescribeRunPodPage PodList{ get; set; }

        /// <summary>
        /// 发布时配置是否有修改
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfEdited")]
        public bool? ConfEdited{ get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// 是否编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreStopEncoded")]
        public string PreStopEncoded{ get; set; }

        /// <summary>
        /// 是否编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostStartEncoded")]
        public string PostStartEncoded{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VersionId", this.VersionId);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "DeployMode", this.DeployMode);
            this.SetParamSimple(map, prefix + "JdkVersion", this.JdkVersion);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "DeployVersion", this.DeployVersion);
            this.SetParamSimple(map, prefix + "PublishMode", this.PublishMode);
            this.SetParamSimple(map, prefix + "JvmOpts", this.JvmOpts);
            this.SetParamSimple(map, prefix + "InitPodNum", this.InitPodNum);
            this.SetParamSimple(map, prefix + "CpuSpec", this.CpuSpec);
            this.SetParamSimple(map, prefix + "MemorySpec", this.MemorySpec);
            this.SetParamSimple(map, prefix + "ImgRepo", this.ImgRepo);
            this.SetParamSimple(map, prefix + "ImgName", this.ImgName);
            this.SetParamSimple(map, prefix + "ImgVersion", this.ImgVersion);
            this.SetParamObj(map, prefix + "EsInfo.", this.EsInfo);
            this.SetParamArrayObj(map, prefix + "EnvConf.", this.EnvConf);
            this.SetParamArrayObj(map, prefix + "StorageConfs.", this.StorageConfs);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Vpc", this.Vpc);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "CreateDate", this.CreateDate);
            this.SetParamSimple(map, prefix + "ModifyDate", this.ModifyDate);
            this.SetParamArrayObj(map, prefix + "StorageMountConfs.", this.StorageMountConfs);
            this.SetParamSimple(map, prefix + "VersionName", this.VersionName);
            this.SetParamObj(map, prefix + "LogOutputConf.", this.LogOutputConf);
            this.SetParamSimple(map, prefix + "ApplicationName", this.ApplicationName);
            this.SetParamSimple(map, prefix + "ApplicationDescription", this.ApplicationDescription);
            this.SetParamSimple(map, prefix + "EnvironmentName", this.EnvironmentName);
            this.SetParamSimple(map, prefix + "EnvironmentId", this.EnvironmentId);
            this.SetParamSimple(map, prefix + "PublicDomain", this.PublicDomain);
            this.SetParamSimple(map, prefix + "EnablePublicAccess", this.EnablePublicAccess);
            this.SetParamSimple(map, prefix + "CurrentInstances", this.CurrentInstances);
            this.SetParamSimple(map, prefix + "ExpectedInstances", this.ExpectedInstances);
            this.SetParamSimple(map, prefix + "CodingLanguage", this.CodingLanguage);
            this.SetParamSimple(map, prefix + "PkgName", this.PkgName);
            this.SetParamSimple(map, prefix + "EsEnable", this.EsEnable);
            this.SetParamSimple(map, prefix + "EsStrategy", this.EsStrategy);
            this.SetParamSimple(map, prefix + "ImageTag", this.ImageTag);
            this.SetParamSimple(map, prefix + "LogEnable", this.LogEnable);
            this.SetParamSimple(map, prefix + "MinAliveInstances", this.MinAliveInstances);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamSimple(map, prefix + "ImageCommand", this.ImageCommand);
            this.SetParamArraySimple(map, prefix + "ImageArgs.", this.ImageArgs);
            this.SetParamSimple(map, prefix + "UseRegistryDefaultConfig", this.UseRegistryDefaultConfig);
            this.SetParamObj(map, prefix + "Service.", this.Service);
            this.SetParamArrayObj(map, prefix + "SettingConfs.", this.SettingConfs);
            this.SetParamArraySimple(map, prefix + "LogConfs.", this.LogConfs);
            this.SetParamSimple(map, prefix + "PostStart", this.PostStart);
            this.SetParamSimple(map, prefix + "PreStop", this.PreStop);
            this.SetParamObj(map, prefix + "Liveness.", this.Liveness);
            this.SetParamObj(map, prefix + "Readiness.", this.Readiness);
            this.SetParamArrayObj(map, prefix + "HorizontalAutoscaler.", this.HorizontalAutoscaler);
            this.SetParamArrayObj(map, prefix + "CronHorizontalAutoscaler.", this.CronHorizontalAutoscaler);
            this.SetParamArraySimple(map, prefix + "Zones.", this.Zones);
            this.SetParamSimple(map, prefix + "LastDeployDate", this.LastDeployDate);
            this.SetParamSimple(map, prefix + "LastDeploySuccessDate", this.LastDeploySuccessDate);
            this.SetParamArrayObj(map, prefix + "NodeInfos.", this.NodeInfos);
            this.SetParamSimple(map, prefix + "ImageType", this.ImageType);
            this.SetParamSimple(map, prefix + "EnableTracing", this.EnableTracing);
            this.SetParamSimple(map, prefix + "EnableTracingReport", this.EnableTracingReport);
            this.SetParamSimple(map, prefix + "RepoType", this.RepoType);
            this.SetParamSimple(map, prefix + "BatchDeployStatus", this.BatchDeployStatus);
            this.SetParamSimple(map, prefix + "ApmInstanceId", this.ApmInstanceId);
            this.SetParamObj(map, prefix + "WorkloadInfo.", this.WorkloadInfo);
            this.SetParamSimple(map, prefix + "SpeedUp", this.SpeedUp);
            this.SetParamObj(map, prefix + "StartupProbe.", this.StartupProbe);
            this.SetParamSimple(map, prefix + "OsFlavour", this.OsFlavour);
            this.SetParamSimple(map, prefix + "RepoServer", this.RepoServer);
            this.SetParamSimple(map, prefix + "UnderDeploying", this.UnderDeploying);
            this.SetParamObj(map, prefix + "EnablePrometheusConf.", this.EnablePrometheusConf);
            this.SetParamSimple(map, prefix + "StoppedManually", this.StoppedManually);
            this.SetParamSimple(map, prefix + "TcrInstanceId", this.TcrInstanceId);
            this.SetParamSimple(map, prefix + "EnableMetrics", this.EnableMetrics);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "SubAccountUin", this.SubAccountUin);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "EnableRegistry", this.EnableRegistry);
            this.SetParamArrayObj(map, prefix + "AutoscalerList.", this.AutoscalerList);
            this.SetParamSimple(map, prefix + "Modifier", this.Modifier);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamObj(map, prefix + "DeployStrategyConf.", this.DeployStrategyConf);
            this.SetParamObj(map, prefix + "PodList.", this.PodList);
            this.SetParamSimple(map, prefix + "ConfEdited", this.ConfEdited);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "PreStopEncoded", this.PreStopEncoded);
            this.SetParamSimple(map, prefix + "PostStartEncoded", this.PostStartEncoded);
        }
    }
}

