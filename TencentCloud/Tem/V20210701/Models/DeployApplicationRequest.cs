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

    public class DeployApplicationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// 初始化 pod 数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitPodNum")]
        public ulong? InitPodNum{ get; set; }

        /// <summary>
        /// cpu规格 单位：核
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuSpec")]
        public float? CpuSpec{ get; set; }

        /// <summary>
        /// 内存规格 单位：G
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemorySpec")]
        public float? MemorySpec{ get; set; }

        /// <summary>
        /// 环境ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentId")]
        public string EnvironmentId{ get; set; }

        /// <summary>
        /// 部署类型为 IMAGE 时，该参数表示镜像 tag。
        /// 部署类型为 JAR/WAR 时，该参数表示包版本号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployVersion")]
        public string DeployVersion{ get; set; }

        /// <summary>
        /// 镜像仓库
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImgRepo")]
        public string ImgRepo{ get; set; }

        /// <summary>
        /// 版本描述信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionDesc")]
        public string VersionDesc{ get; set; }

        /// <summary>
        /// 启动参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JvmOpts")]
        public string JvmOpts{ get; set; }

        /// <summary>
        /// 弹性伸缩配置（已废弃，请使用HorizontalAutoscaler设置弹性策略）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EsInfo")]
        public EsInfo EsInfo{ get; set; }

        /// <summary>
        /// 环境变量配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvConf")]
        public Pair[] EnvConf{ get; set; }

        /// <summary>
        /// 日志配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfs")]
        public string[] LogConfs{ get; set; }

        /// <summary>
        /// 数据卷配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageConfs")]
        public StorageConf[] StorageConfs{ get; set; }

        /// <summary>
        /// 数据卷挂载配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageMountConfs")]
        public StorageMountConf[] StorageMountConfs{ get; set; }

        /// <summary>
        /// 部署类型。
        /// - JAR：通过 jar 包部署
        /// - WAR：通过 war 包部署
        /// - IMAGE：通过镜像部署
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployMode")]
        public string DeployMode{ get; set; }

        /// <summary>
        /// 传入内容为 /jar包名字 的形式。也就是在 jar包名字前增加一个/。
        /// 
        /// 如上传的 jar 包名字为 demo-1.0.0.jar，那么这里传入内容为：/demo-1.0.0.jar
        /// 
        /// 注：jar 包需要通过 tem 页面上传过，tem 后端才能拉到该 jar 包。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgName")]
        public string PkgName{ get; set; }

        /// <summary>
        /// JDK 版本。
        /// - KONA:8：使用 kona jdk 8。
        /// - OPEN:8：使用 open jdk 8。
        /// - KONA:11：使用 kona jdk 11。
        /// - OPEN:11：使用 open jdk 11。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JdkVersion")]
        public string JdkVersion{ get; set; }

        /// <summary>
        /// 安全组 ID 列表，可在私有网络控制台安全组页面查看，或通过查询安全组列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// 日志输出配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogOutputConf")]
        public LogOutputConf LogOutputConf{ get; set; }

        /// <summary>
        /// 来源渠道
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceChannel")]
        public long? SourceChannel{ get; set; }

        /// <summary>
        /// 版本描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 镜像命令
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageCommand")]
        public string ImageCommand{ get; set; }

        /// <summary>
        /// 镜像命令参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageArgs")]
        public string[] ImageArgs{ get; set; }

        /// <summary>
        /// 是否添加默认注册中心配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseRegistryDefaultConfig")]
        public bool? UseRegistryDefaultConfig{ get; set; }

        /// <summary>
        /// 挂载配置信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SettingConfs")]
        public MountedSettingConf[] SettingConfs{ get; set; }

        /// <summary>
        /// 应用访问设置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Service")]
        public EksService Service{ get; set; }

        /// <summary>
        /// 要回滚到的历史版本id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionId")]
        public string VersionId{ get; set; }

        /// <summary>
        /// 启动后执行的脚本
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
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Liveness")]
        public HealthCheckConfig Liveness{ get; set; }

        /// <summary>
        /// 就绪探针配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Readiness")]
        public HealthCheckConfig Readiness{ get; set; }

        /// <summary>
        /// 分批发布策略配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployStrategyConf")]
        public DeployStrategyConf DeployStrategyConf{ get; set; }

        /// <summary>
        /// 弹性策略（已弃用，请使用弹性伸缩策略组合相关接口）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HorizontalAutoscaler")]
        public HorizontalAutoscaler[] HorizontalAutoscaler{ get; set; }

        /// <summary>
        /// 定时弹性策略（已弃用，请使用弹性伸缩策略组合相关接口）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CronHorizontalAutoscaler")]
        public CronHorizontalAutoscaler[] CronHorizontalAutoscaler{ get; set; }

        /// <summary>
        /// 是否启用log，1为启用，0为不启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogEnable")]
        public long? LogEnable{ get; set; }

        /// <summary>
        /// （除开镜像配置）配置是否修改
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfEdited")]
        public bool? ConfEdited{ get; set; }

        /// <summary>
        /// 是否开启应用加速
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeedUp")]
        public bool? SpeedUp{ get; set; }

        /// <summary>
        /// 启动探针配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartupProbe")]
        public HealthCheckConfig StartupProbe{ get; set; }

        /// <summary>
        /// 操作系统版本；
        /// 当选择openjdk时，可选参数：
        /// - ALPINE
        /// - CENTOS
        /// 当选择konajdk时，可选参数：
        /// - ALPINE
        /// - TENCENTOS
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsFlavour")]
        public string OsFlavour{ get; set; }

        /// <summary>
        /// metrics业务指标监控配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnablePrometheusConf")]
        public EnablePrometheusConf EnablePrometheusConf{ get; set; }

        /// <summary>
        /// 1：开始自动apm采集（skywalking）；
        /// 0：关闭apm采集；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableTracing")]
        public long? EnableTracing{ get; set; }

        /// <summary>
        /// 1：开始自动metrics采集（open-telemetry）；
        /// 0：关闭metrics采集；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableMetrics")]
        public long? EnableMetrics{ get; set; }

        /// <summary>
        /// 镜像部署时选择的 TCR 实例 ID，可在容器镜像服务 TCR 控制台实例列表中查看，或通过 TCR 实例列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcrInstanceId")]
        public string TcrInstanceId{ get; set; }

        /// <summary>
        /// 镜像部署时，选择的镜像服务器地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoServer")]
        public string RepoServer{ get; set; }

        /// <summary>
        /// 镜像部署时，仓库类型：0：个人仓库；1：企业版；2：公共仓库；3：tem托管仓库；4：demo仓库
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoType")]
        public long? RepoType{ get; set; }

        /// <summary>
        /// 启动后执行的脚本，base64 编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostStartEncoded")]
        public string PostStartEncoded{ get; set; }

        /// <summary>
        /// 停止前执行的脚本，base64 编码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreStopEncoded")]
        public string PreStopEncoded{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "InitPodNum", this.InitPodNum);
            this.SetParamSimple(map, prefix + "CpuSpec", this.CpuSpec);
            this.SetParamSimple(map, prefix + "MemorySpec", this.MemorySpec);
            this.SetParamSimple(map, prefix + "EnvironmentId", this.EnvironmentId);
            this.SetParamSimple(map, prefix + "DeployVersion", this.DeployVersion);
            this.SetParamSimple(map, prefix + "ImgRepo", this.ImgRepo);
            this.SetParamSimple(map, prefix + "VersionDesc", this.VersionDesc);
            this.SetParamSimple(map, prefix + "JvmOpts", this.JvmOpts);
            this.SetParamObj(map, prefix + "EsInfo.", this.EsInfo);
            this.SetParamArrayObj(map, prefix + "EnvConf.", this.EnvConf);
            this.SetParamArraySimple(map, prefix + "LogConfs.", this.LogConfs);
            this.SetParamArrayObj(map, prefix + "StorageConfs.", this.StorageConfs);
            this.SetParamArrayObj(map, prefix + "StorageMountConfs.", this.StorageMountConfs);
            this.SetParamSimple(map, prefix + "DeployMode", this.DeployMode);
            this.SetParamSimple(map, prefix + "PkgName", this.PkgName);
            this.SetParamSimple(map, prefix + "JdkVersion", this.JdkVersion);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamObj(map, prefix + "LogOutputConf.", this.LogOutputConf);
            this.SetParamSimple(map, prefix + "SourceChannel", this.SourceChannel);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ImageCommand", this.ImageCommand);
            this.SetParamArraySimple(map, prefix + "ImageArgs.", this.ImageArgs);
            this.SetParamSimple(map, prefix + "UseRegistryDefaultConfig", this.UseRegistryDefaultConfig);
            this.SetParamArrayObj(map, prefix + "SettingConfs.", this.SettingConfs);
            this.SetParamObj(map, prefix + "Service.", this.Service);
            this.SetParamSimple(map, prefix + "VersionId", this.VersionId);
            this.SetParamSimple(map, prefix + "PostStart", this.PostStart);
            this.SetParamSimple(map, prefix + "PreStop", this.PreStop);
            this.SetParamObj(map, prefix + "Liveness.", this.Liveness);
            this.SetParamObj(map, prefix + "Readiness.", this.Readiness);
            this.SetParamObj(map, prefix + "DeployStrategyConf.", this.DeployStrategyConf);
            this.SetParamArrayObj(map, prefix + "HorizontalAutoscaler.", this.HorizontalAutoscaler);
            this.SetParamArrayObj(map, prefix + "CronHorizontalAutoscaler.", this.CronHorizontalAutoscaler);
            this.SetParamSimple(map, prefix + "LogEnable", this.LogEnable);
            this.SetParamSimple(map, prefix + "ConfEdited", this.ConfEdited);
            this.SetParamSimple(map, prefix + "SpeedUp", this.SpeedUp);
            this.SetParamObj(map, prefix + "StartupProbe.", this.StartupProbe);
            this.SetParamSimple(map, prefix + "OsFlavour", this.OsFlavour);
            this.SetParamObj(map, prefix + "EnablePrometheusConf.", this.EnablePrometheusConf);
            this.SetParamSimple(map, prefix + "EnableTracing", this.EnableTracing);
            this.SetParamSimple(map, prefix + "EnableMetrics", this.EnableMetrics);
            this.SetParamSimple(map, prefix + "TcrInstanceId", this.TcrInstanceId);
            this.SetParamSimple(map, prefix + "RepoServer", this.RepoServer);
            this.SetParamSimple(map, prefix + "RepoType", this.RepoType);
            this.SetParamSimple(map, prefix + "PostStartEncoded", this.PostStartEncoded);
            this.SetParamSimple(map, prefix + "PreStopEncoded", this.PreStopEncoded);
        }
    }
}

