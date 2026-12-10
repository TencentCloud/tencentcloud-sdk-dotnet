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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class DeployContainerGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 部署组ID，可通过调用[DescribeContainerGroups](https://cloud.tencent.com/document/api/649/36068)查询已创建的部署组列表或登录控制台进行查看；也可以调用[CreateContainGroup](https://cloud.tencent.com/document/api/649/36075)创建新的部署组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 镜像版本名称,如v1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// 实例数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNum")]
        public long? InstanceNum{ get; set; }

        /// <summary>
        /// 镜像server
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Server")]
        public string Server{ get; set; }

        /// <summary>
        /// 旧版镜像名，如/tsf/nginx
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reponame")]
        [System.Obsolete]
        public string Reponame{ get; set; }

        /// <summary>
        /// 业务容器最大的 CPU 核数，对应 K8S 的 limit；不填时默认为 request 的 2 倍
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuLimit")]
        public string CpuLimit{ get; set; }

        /// <summary>
        /// 业务容器最大的内存 MiB 数，对应 K8S 的 limit；不填时默认为 request 的 2 倍
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemLimit")]
        public string MemLimit{ get; set; }

        /// <summary>
        /// jvm参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JvmOpts")]
        public string JvmOpts{ get; set; }

        /// <summary>
        /// 业务容器分配的 CPU 核数，对应 K8S 的 request，默认0.25
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuRequest")]
        public string CpuRequest{ get; set; }

        /// <summary>
        /// 业务容器分配的内存 MiB 数，对应 K8S 的 request，默认640 MiB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemRequest")]
        public string MemRequest{ get; set; }

        /// <summary>
        /// 是否不立即启动
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DoNotStart")]
        public bool? DoNotStart{ get; set; }

        /// <summary>
        /// （优先使用）新版镜像名，如/tsf/nginx
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoName")]
        public string RepoName{ get; set; }

        /// <summary>
        /// 更新方式：0:快速更新 1:滚动更新
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateType")]
        public long? UpdateType{ get; set; }

        /// <summary>
        /// 滚动更新必填，更新间隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateIvl")]
        public long? UpdateIvl{ get; set; }

        /// <summary>
        /// agent 容器分配的 CPU 核数，对应 K8S 的 request
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCpuRequest")]
        public string AgentCpuRequest{ get; set; }

        /// <summary>
        /// agent 容器最大的 CPU 核数，对应 K8S 的 limit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCpuLimit")]
        public string AgentCpuLimit{ get; set; }

        /// <summary>
        /// agent 容器分配的内存 MiB 数，对应 K8S 的 request
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentMemRequest")]
        public string AgentMemRequest{ get; set; }

        /// <summary>
        /// agent 容器最大的内存 MiB 数，对应 K8S 的 limit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentMemLimit")]
        public string AgentMemLimit{ get; set; }

        /// <summary>
        /// istioproxy 容器分配的 CPU 核数，对应 K8S 的 request
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IstioCpuRequest")]
        public string IstioCpuRequest{ get; set; }

        /// <summary>
        /// istioproxy 容器最大的 CPU 核数，对应 K8S 的 limit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IstioCpuLimit")]
        public string IstioCpuLimit{ get; set; }

        /// <summary>
        /// istioproxy 容器分配的内存 MiB 数，对应 K8S 的 request
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IstioMemRequest")]
        public string IstioMemRequest{ get; set; }

        /// <summary>
        /// istioproxy 容器最大的内存 MiB 数，对应 K8S 的 limit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IstioMemLimit")]
        public string IstioMemLimit{ get; set; }

        /// <summary>
        /// kubernetes滚动更新策略的MaxSurge参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxSurge")]
        public string MaxSurge{ get; set; }

        /// <summary>
        /// kubernetes滚动更新策略的MaxUnavailable参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxUnavailable")]
        public string MaxUnavailable{ get; set; }

        /// <summary>
        /// 健康检查配置信息，若不指定该参数，则默认不设置健康检查。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckSettings")]
        public HealthCheckSettings HealthCheckSettings{ get; set; }

        /// <summary>
        /// 部署组应用运行的环境变量。若不指定该参数，则默认不设置额外的环境变量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Envs")]
        public Env[] Envs{ get; set; }

        /// <summary>
        /// 容器部署组的网络设置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceSetting")]
        public ServiceSetting ServiceSetting{ get; set; }

        /// <summary>
        /// 是否部署 agent 容器。若不指定该参数，则默认不部署 agent 容器。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployAgent")]
        public bool? DeployAgent{ get; set; }

        /// <summary>
        /// 节点调度策略。若不指定该参数，则默认不使用节点调度策略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulingStrategy")]
        public SchedulingStrategy SchedulingStrategy{ get; set; }

        /// <summary>
        /// 是否进行增量部署，默认为false，全量更新
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncrementalDeployment")]
        public bool? IncrementalDeployment{ get; set; }

        /// <summary>
        /// tcr或者不填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoType")]
        public string RepoType{ get; set; }

        /// <summary>
        /// 数据卷信息-废弃，请用VolumeInfoList参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeInfos")]
        [System.Obsolete]
        public VolumeInfo VolumeInfos{ get; set; }

        /// <summary>
        /// 数据卷挂载点信息-废弃，请用VolumeMountInfoList参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeMountInfos")]
        [System.Obsolete]
        public VolumeMountInfo VolumeMountInfos{ get; set; }

        /// <summary>
        /// 数据卷信息，list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeInfoList")]
        public VolumeInfo[] VolumeInfoList{ get; set; }

        /// <summary>
        /// 数据卷挂载点信息，list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeMountInfoList")]
        public VolumeMountInfo[] VolumeMountInfoList{ get; set; }

        /// <summary>
        /// 是否清除数据卷信息，默认false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeClean")]
        public bool? VolumeClean{ get; set; }

        /// <summary>
        /// javaagent信息: SERVICE_AGENT/OT_AGENT
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentProfileList")]
        public AgentProfile[] AgentProfileList{ get; set; }

        /// <summary>
        /// 预热配置信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmupSetting")]
        public WarmupSetting WarmupSetting{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "InstanceNum", this.InstanceNum);
            this.SetParamSimple(map, prefix + "Server", this.Server);
            this.SetParamSimple(map, prefix + "Reponame", this.Reponame);
            this.SetParamSimple(map, prefix + "CpuLimit", this.CpuLimit);
            this.SetParamSimple(map, prefix + "MemLimit", this.MemLimit);
            this.SetParamSimple(map, prefix + "JvmOpts", this.JvmOpts);
            this.SetParamSimple(map, prefix + "CpuRequest", this.CpuRequest);
            this.SetParamSimple(map, prefix + "MemRequest", this.MemRequest);
            this.SetParamSimple(map, prefix + "DoNotStart", this.DoNotStart);
            this.SetParamSimple(map, prefix + "RepoName", this.RepoName);
            this.SetParamSimple(map, prefix + "UpdateType", this.UpdateType);
            this.SetParamSimple(map, prefix + "UpdateIvl", this.UpdateIvl);
            this.SetParamSimple(map, prefix + "AgentCpuRequest", this.AgentCpuRequest);
            this.SetParamSimple(map, prefix + "AgentCpuLimit", this.AgentCpuLimit);
            this.SetParamSimple(map, prefix + "AgentMemRequest", this.AgentMemRequest);
            this.SetParamSimple(map, prefix + "AgentMemLimit", this.AgentMemLimit);
            this.SetParamSimple(map, prefix + "IstioCpuRequest", this.IstioCpuRequest);
            this.SetParamSimple(map, prefix + "IstioCpuLimit", this.IstioCpuLimit);
            this.SetParamSimple(map, prefix + "IstioMemRequest", this.IstioMemRequest);
            this.SetParamSimple(map, prefix + "IstioMemLimit", this.IstioMemLimit);
            this.SetParamSimple(map, prefix + "MaxSurge", this.MaxSurge);
            this.SetParamSimple(map, prefix + "MaxUnavailable", this.MaxUnavailable);
            this.SetParamObj(map, prefix + "HealthCheckSettings.", this.HealthCheckSettings);
            this.SetParamArrayObj(map, prefix + "Envs.", this.Envs);
            this.SetParamObj(map, prefix + "ServiceSetting.", this.ServiceSetting);
            this.SetParamSimple(map, prefix + "DeployAgent", this.DeployAgent);
            this.SetParamObj(map, prefix + "SchedulingStrategy.", this.SchedulingStrategy);
            this.SetParamSimple(map, prefix + "IncrementalDeployment", this.IncrementalDeployment);
            this.SetParamSimple(map, prefix + "RepoType", this.RepoType);
            this.SetParamObj(map, prefix + "VolumeInfos.", this.VolumeInfos);
            this.SetParamObj(map, prefix + "VolumeMountInfos.", this.VolumeMountInfos);
            this.SetParamArrayObj(map, prefix + "VolumeInfoList.", this.VolumeInfoList);
            this.SetParamArrayObj(map, prefix + "VolumeMountInfoList.", this.VolumeMountInfoList);
            this.SetParamSimple(map, prefix + "VolumeClean", this.VolumeClean);
            this.SetParamArrayObj(map, prefix + "AgentProfileList.", this.AgentProfileList);
            this.SetParamObj(map, prefix + "WarmupSetting.", this.WarmupSetting);
        }
    }
}

