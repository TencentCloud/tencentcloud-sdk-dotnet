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

    public class ContainerGroupDeploy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>部署组id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>分组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>实例总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNum")]
        public long? InstanceNum{ get; set; }

        /// <summary>
        /// <p>已启动实例总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentNum")]
        public long? CurrentNum{ get; set; }

        /// <summary>
        /// <p>镜像server</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Server")]
        public string Server{ get; set; }

        /// <summary>
        /// <p>无</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reponame")]
        [System.Obsolete]
        public string Reponame{ get; set; }

        /// <summary>
        /// <p>镜像版本名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// <p>业务容器初始分配的 CPU 核数，对应 K8S request</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuRequest")]
        public string CpuRequest{ get; set; }

        /// <summary>
        /// <p>业务容器最大分配的 CPU 核数，对应 K8S limit</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuLimit")]
        public string CpuLimit{ get; set; }

        /// <summary>
        /// <p>业务容器初始分配的内存 MiB 数，对应 K8S request</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemRequest")]
        public string MemRequest{ get; set; }

        /// <summary>
        /// <p>业务容器最大分配的内存 MiB 数，对应 K8S limit</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemLimit")]
        public string MemLimit{ get; set; }

        /// <summary>
        /// <p>0:公网 1:集群内访问 2：NodePort</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public long? AccessType{ get; set; }

        /// <summary>
        /// <p>端口映射</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolPorts")]
        public ProtocolPort[] ProtocolPorts{ get; set; }

        /// <summary>
        /// <p>更新方式：0:快速更新 1:滚动更新</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateType")]
        public long? UpdateType{ get; set; }

        /// <summary>
        /// <p>更新间隔,单位秒</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateIvl")]
        public long? UpdateIvl{ get; set; }

        /// <summary>
        /// <p>jvm参数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JvmOpts")]
        public string JvmOpts{ get; set; }

        /// <summary>
        /// <p>子网id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>agent容器初始分配的 CPU 核数，对应 K8S request</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCpuRequest")]
        public string AgentCpuRequest{ get; set; }

        /// <summary>
        /// <p>agent容器最大分配的 CPU 核数，对应 K8S limit</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCpuLimit")]
        public string AgentCpuLimit{ get; set; }

        /// <summary>
        /// <p>agent容器初始分配的内存 MiB 数，对应 K8S request</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentMemRequest")]
        public string AgentMemRequest{ get; set; }

        /// <summary>
        /// <p>agent容器最大分配的内存 MiB 数，对应 K8S limit</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentMemLimit")]
        public string AgentMemLimit{ get; set; }

        /// <summary>
        /// <p>istioproxy容器初始分配的 CPU 核数，对应 K8S request</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IstioCpuRequest")]
        public string IstioCpuRequest{ get; set; }

        /// <summary>
        /// <p>istioproxy容器最大分配的 CPU 核数，对应 K8S limit</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IstioCpuLimit")]
        public string IstioCpuLimit{ get; set; }

        /// <summary>
        /// <p>istioproxy容器初始分配的内存 MiB 数，对应 K8S request</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IstioMemRequest")]
        public string IstioMemRequest{ get; set; }

        /// <summary>
        /// <p>istioproxy容器最大分配的内存 MiB 数，对应 K8S limit</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IstioMemLimit")]
        public string IstioMemLimit{ get; set; }

        /// <summary>
        /// <p>部署组的环境变量数组，这里没有展示 tsf 使用的环境变量，只展示了用户设置的环境变量。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Envs")]
        public Env[] Envs{ get; set; }

        /// <summary>
        /// <p>健康检查配置信息，若不指定该参数，则默认不设置健康检查。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckSettings")]
        public HealthCheckSettings HealthCheckSettings{ get; set; }

        /// <summary>
        /// <p>是否部署Agent容器</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployAgent")]
        public bool? DeployAgent{ get; set; }

        /// <summary>
        /// <p>部署组备注</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// <p>是否创建 k8s service</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableService")]
        public bool? DisableService{ get; set; }

        /// <summary>
        /// <p>service 是否为 headless 类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadlessService")]
        public bool? HeadlessService{ get; set; }

        /// <summary>
        /// <p>TcrRepoInfo值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcrRepoInfo")]
        public TcrRepoInfo TcrRepoInfo{ get; set; }

        /// <summary>
        /// <p>数据卷信息，数组结构</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeInfos")]
        public VolumeInfo[] VolumeInfos{ get; set; }

        /// <summary>
        /// <p>数据卷挂载信息，list</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeMountInfos")]
        public VolumeMountInfo[] VolumeMountInfos{ get; set; }

        /// <summary>
        /// <p>KubeInjectEnable值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KubeInjectEnable")]
        public bool? KubeInjectEnable{ get; set; }

        /// <summary>
        /// <p>仓库类型 (person, tcr)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoType")]
        public string RepoType{ get; set; }

        /// <summary>
        /// <p>预热配置设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmupSetting")]
        public WarmupSetting WarmupSetting{ get; set; }

        /// <summary>
        /// <p>Envoy网关服务配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayConfig")]
        public GatewayConfig GatewayConfig{ get; set; }

        /// <summary>
        /// <p>容器名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerName")]
        public string ContainerName{ get; set; }

        /// <summary>
        /// <p>附加容器列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdditionalContainerList")]
        public GroupContainerInfo[] AdditionalContainerList{ get; set; }

        /// <summary>
        /// <p>内部容器列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternalContainerList")]
        public GroupContainerInfo[] InternalContainerList{ get; set; }

        /// <summary>
        /// <p>service列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceSettingList")]
        public ServiceSetting[] ServiceSettingList{ get; set; }

        /// <summary>
        /// <p>mesh版本选择</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MeshSidecarVersion")]
        public string MeshSidecarVersion{ get; set; }

        /// <summary>
        /// <p>工作负载类型</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerKind")]
        public string ContainerKind{ get; set; }

        /// <summary>
        /// <p>容器平台集群 ID；空则回落为 ClusterId</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpClusterId")]
        public string CpClusterId{ get; set; }

        /// <summary>
        /// <p>部署描述</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeployDesc")]
        public string DeployDesc{ get; set; }

        /// <summary>
        /// <p>镜像拉取 Secret 名称列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImagePullSecretList")]
        public string[] ImagePullSecretList{ get; set; }

        /// <summary>
        /// <p>实际使用的 K8s 命名空间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("K8sNamespaceName")]
        public string K8sNamespaceName{ get; set; }

        /// <summary>
        /// <p>可观测配置（agent 资源、业务日志配置等）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObservabilityConfig")]
        public ObservabilityConfig ObservabilityConfig{ get; set; }

        /// <summary>
        /// <p>StatefulSet 滚动更新 partition</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Partition")]
        public long? Partition{ get; set; }

        /// <summary>
        /// <p>StatefulSet Pod 管理策略</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodManagementPolicyType")]
        public string PodManagementPolicyType{ get; set; }

        /// <summary>
        /// <p>DB 中镜像仓库名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepoNameFromDB")]
        public string RepoNameFromDB{ get; set; }

        /// <summary>
        /// <p>Pod 重启策略</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestartPolicy")]
        public string RestartPolicy{ get; set; }

        /// <summary>
        /// <p>容器启动参数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunArg")]
        public string RunArg{ get; set; }

        /// <summary>
        /// <p>容器启动命令</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunCommand")]
        public string RunCommand{ get; set; }

        /// <summary>
        /// <p>服务治理配置（开关、类型、Mesh/Istio 等）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGovernanceConfig")]
        public ServiceGovernanceConfig ServiceGovernanceConfig{ get; set; }

        /// <summary>
        /// <p>是否开启静态 IP</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaticIpEnabled")]
        public bool? StaticIpEnabled{ get; set; }

        /// <summary>
        /// <p>DB 中镜像 tag</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagNameFromDB")]
        public string TagNameFromDB{ get; set; }

        /// <summary>
        /// <p>TSF 内置环境变量名列表（展示用）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TsfDefaultEnvs")]
        public string[] TsfDefaultEnvs{ get; set; }

        /// <summary>
        /// <p>已更新实例数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedNum")]
        public long? UpdatedNum{ get; set; }

        /// <summary>
        /// <p>数据卷定义列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeInfoList")]
        public VolumeInfo[] VolumeInfoList{ get; set; }

        /// <summary>
        /// <p>数据卷挂载列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeMountInfoList")]
        public VolumeMountInfo[] VolumeMountInfoList{ get; set; }

        /// <summary>
        /// <p>生命周期钩子</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifeCycleHookList")]
        public LifeCycleHook[] LifeCycleHookList{ get; set; }

        /// <summary>
        /// <p>是否特权容器</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivilegeContainerEnable")]
        public bool? PrivilegeContainerEnable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "InstanceNum", this.InstanceNum);
            this.SetParamSimple(map, prefix + "CurrentNum", this.CurrentNum);
            this.SetParamSimple(map, prefix + "Server", this.Server);
            this.SetParamSimple(map, prefix + "Reponame", this.Reponame);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "CpuRequest", this.CpuRequest);
            this.SetParamSimple(map, prefix + "CpuLimit", this.CpuLimit);
            this.SetParamSimple(map, prefix + "MemRequest", this.MemRequest);
            this.SetParamSimple(map, prefix + "MemLimit", this.MemLimit);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamArrayObj(map, prefix + "ProtocolPorts.", this.ProtocolPorts);
            this.SetParamSimple(map, prefix + "UpdateType", this.UpdateType);
            this.SetParamSimple(map, prefix + "UpdateIvl", this.UpdateIvl);
            this.SetParamSimple(map, prefix + "JvmOpts", this.JvmOpts);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "AgentCpuRequest", this.AgentCpuRequest);
            this.SetParamSimple(map, prefix + "AgentCpuLimit", this.AgentCpuLimit);
            this.SetParamSimple(map, prefix + "AgentMemRequest", this.AgentMemRequest);
            this.SetParamSimple(map, prefix + "AgentMemLimit", this.AgentMemLimit);
            this.SetParamSimple(map, prefix + "IstioCpuRequest", this.IstioCpuRequest);
            this.SetParamSimple(map, prefix + "IstioCpuLimit", this.IstioCpuLimit);
            this.SetParamSimple(map, prefix + "IstioMemRequest", this.IstioMemRequest);
            this.SetParamSimple(map, prefix + "IstioMemLimit", this.IstioMemLimit);
            this.SetParamArrayObj(map, prefix + "Envs.", this.Envs);
            this.SetParamObj(map, prefix + "HealthCheckSettings.", this.HealthCheckSettings);
            this.SetParamSimple(map, prefix + "DeployAgent", this.DeployAgent);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "DisableService", this.DisableService);
            this.SetParamSimple(map, prefix + "HeadlessService", this.HeadlessService);
            this.SetParamObj(map, prefix + "TcrRepoInfo.", this.TcrRepoInfo);
            this.SetParamArrayObj(map, prefix + "VolumeInfos.", this.VolumeInfos);
            this.SetParamArrayObj(map, prefix + "VolumeMountInfos.", this.VolumeMountInfos);
            this.SetParamSimple(map, prefix + "KubeInjectEnable", this.KubeInjectEnable);
            this.SetParamSimple(map, prefix + "RepoType", this.RepoType);
            this.SetParamObj(map, prefix + "WarmupSetting.", this.WarmupSetting);
            this.SetParamObj(map, prefix + "GatewayConfig.", this.GatewayConfig);
            this.SetParamSimple(map, prefix + "ContainerName", this.ContainerName);
            this.SetParamArrayObj(map, prefix + "AdditionalContainerList.", this.AdditionalContainerList);
            this.SetParamArrayObj(map, prefix + "InternalContainerList.", this.InternalContainerList);
            this.SetParamArrayObj(map, prefix + "ServiceSettingList.", this.ServiceSettingList);
            this.SetParamSimple(map, prefix + "MeshSidecarVersion", this.MeshSidecarVersion);
            this.SetParamSimple(map, prefix + "ContainerKind", this.ContainerKind);
            this.SetParamSimple(map, prefix + "CpClusterId", this.CpClusterId);
            this.SetParamSimple(map, prefix + "DeployDesc", this.DeployDesc);
            this.SetParamArraySimple(map, prefix + "ImagePullSecretList.", this.ImagePullSecretList);
            this.SetParamSimple(map, prefix + "K8sNamespaceName", this.K8sNamespaceName);
            this.SetParamObj(map, prefix + "ObservabilityConfig.", this.ObservabilityConfig);
            this.SetParamSimple(map, prefix + "Partition", this.Partition);
            this.SetParamSimple(map, prefix + "PodManagementPolicyType", this.PodManagementPolicyType);
            this.SetParamSimple(map, prefix + "RepoNameFromDB", this.RepoNameFromDB);
            this.SetParamSimple(map, prefix + "RestartPolicy", this.RestartPolicy);
            this.SetParamSimple(map, prefix + "RunArg", this.RunArg);
            this.SetParamSimple(map, prefix + "RunCommand", this.RunCommand);
            this.SetParamObj(map, prefix + "ServiceGovernanceConfig.", this.ServiceGovernanceConfig);
            this.SetParamSimple(map, prefix + "StaticIpEnabled", this.StaticIpEnabled);
            this.SetParamSimple(map, prefix + "TagNameFromDB", this.TagNameFromDB);
            this.SetParamArraySimple(map, prefix + "TsfDefaultEnvs.", this.TsfDefaultEnvs);
            this.SetParamSimple(map, prefix + "UpdatedNum", this.UpdatedNum);
            this.SetParamArrayObj(map, prefix + "VolumeInfoList.", this.VolumeInfoList);
            this.SetParamArrayObj(map, prefix + "VolumeMountInfoList.", this.VolumeMountInfoList);
            this.SetParamArrayObj(map, prefix + "LifeCycleHookList.", this.LifeCycleHookList);
            this.SetParamSimple(map, prefix + "PrivilegeContainerEnable", this.PrivilegeContainerEnable);
        }
    }
}

