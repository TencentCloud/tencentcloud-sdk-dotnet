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

namespace TencentCloud.Tke.V20220501.Models
{
    using System.Collections.Generic;

    public class UpdateNativeNodePoolParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>伸缩配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scaling")]
        public MachineSetScaling Scaling{ get; set; }

        /// <summary>
        /// <p>子网列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetIds")]
        public string[] SubnetIds{ get; set; }

        /// <summary>
        /// <p>安全组列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// <p>自动升级配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpgradeSettings")]
        public MachineUpgradeSettings UpgradeSettings{ get; set; }

        /// <summary>
        /// <p>是否开启自愈能力</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRepair")]
        public bool? AutoRepair{ get; set; }

        /// <summary>
        /// <p>计费类型</p><p>枚举值：</p><ul><li>POSTPAID_BY_HOUR： 目标计费类型为按量计费</li><li>PREPAID： 目标计费类型为包年包月计费</li><li>UNDERWRITE： 目标计费类型为包销计费</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceChargeType")]
        public string InstanceChargeType{ get; set; }

        /// <summary>
        /// <p>包年包月机型计费配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceChargePrepaid")]
        public InstanceChargePrepaid InstanceChargePrepaid{ get; set; }

        /// <summary>
        /// <p>系统盘配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SystemDisk")]
        public Disk SystemDisk{ get; set; }

        /// <summary>
        /// <p>Machine 系统配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Management")]
        public ManagementConfig Management{ get; set; }

        /// <summary>
        /// <p>故障自愈规则名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckPolicyName")]
        public string HealthCheckPolicyName{ get; set; }

        /// <summary>
        /// <p>原生节点池hostName模式串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostNamePattern")]
        public string HostNamePattern{ get; set; }

        /// <summary>
        /// <p>kubelet 自定义参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KubeletArgs")]
        public string[] KubeletArgs{ get; set; }

        /// <summary>
        /// <p>预定义脚本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lifecycle")]
        public LifecycleConfig Lifecycle{ get; set; }

        /// <summary>
        /// <p>运行时根目录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuntimeRootDir")]
        public string RuntimeRootDir{ get; set; }

        /// <summary>
        /// <p>是否开启弹性伸缩</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableAutoscaling")]
        public bool? EnableAutoscaling{ get; set; }

        /// <summary>
        /// <p>机型列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypes")]
        public string[] InstanceTypes{ get; set; }

        /// <summary>
        /// <p>期望节点数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Replicas")]
        public long? Replicas{ get; set; }

        /// <summary>
        /// <p>是否更新存量节点MetaData(包括： metadata、annotation、label)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateExistedNode")]
        public bool? UpdateExistedNode{ get; set; }

        /// <summary>
        /// <p>数据盘列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDisks")]
        public DataDisk[] DataDisks{ get; set; }

        /// <summary>
        /// <p>节点management参数存量更新开关，有enable（打开）、disable（关闭）两个状态可选</p><p>management包括：nameserver、host、kubelet、kernel参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateMachineManagement")]
        public string UpdateMachineManagement{ get; set; }

        /// <summary>
        /// <p>ssh公钥id数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyIds")]
        public string[] KeyIds{ get; set; }

        /// <summary>
        /// <p>节点移出策略，有Random（随机）、Newest（优先移出最新实例）、Oldest（优先移出最旧实例）三种可选，默认是Newest</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletePolicy")]
        public string DeletePolicy{ get; set; }

        /// <summary>
        /// <p>节点池 GPU 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GPUConfigs")]
        public GPUConfig[] GPUConfigs{ get; set; }

        /// <summary>
        /// <p>原生节点池安装自动化助手开关状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutomationService")]
        public bool? AutomationService{ get; set; }

        /// <summary>
        /// <p>原生节点池密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// <p>节点的 containerd 镜像仓库定制（仅 containerd 运行时生效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Registry")]
        public RegistryConfig Registry{ get; set; }

        /// <summary>
        /// <p>自定义镜像 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomImage")]
        public string CustomImage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Scaling.", this.Scaling);
            this.SetParamArraySimple(map, prefix + "SubnetIds.", this.SubnetIds);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamObj(map, prefix + "UpgradeSettings.", this.UpgradeSettings);
            this.SetParamSimple(map, prefix + "AutoRepair", this.AutoRepair);
            this.SetParamSimple(map, prefix + "InstanceChargeType", this.InstanceChargeType);
            this.SetParamObj(map, prefix + "InstanceChargePrepaid.", this.InstanceChargePrepaid);
            this.SetParamObj(map, prefix + "SystemDisk.", this.SystemDisk);
            this.SetParamObj(map, prefix + "Management.", this.Management);
            this.SetParamSimple(map, prefix + "HealthCheckPolicyName", this.HealthCheckPolicyName);
            this.SetParamSimple(map, prefix + "HostNamePattern", this.HostNamePattern);
            this.SetParamArraySimple(map, prefix + "KubeletArgs.", this.KubeletArgs);
            this.SetParamObj(map, prefix + "Lifecycle.", this.Lifecycle);
            this.SetParamSimple(map, prefix + "RuntimeRootDir", this.RuntimeRootDir);
            this.SetParamSimple(map, prefix + "EnableAutoscaling", this.EnableAutoscaling);
            this.SetParamArraySimple(map, prefix + "InstanceTypes.", this.InstanceTypes);
            this.SetParamSimple(map, prefix + "Replicas", this.Replicas);
            this.SetParamSimple(map, prefix + "UpdateExistedNode", this.UpdateExistedNode);
            this.SetParamArrayObj(map, prefix + "DataDisks.", this.DataDisks);
            this.SetParamSimple(map, prefix + "UpdateMachineManagement", this.UpdateMachineManagement);
            this.SetParamArraySimple(map, prefix + "KeyIds.", this.KeyIds);
            this.SetParamSimple(map, prefix + "DeletePolicy", this.DeletePolicy);
            this.SetParamArrayObj(map, prefix + "GPUConfigs.", this.GPUConfigs);
            this.SetParamSimple(map, prefix + "AutomationService", this.AutomationService);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamObj(map, prefix + "Registry.", this.Registry);
            this.SetParamSimple(map, prefix + "CustomImage", this.CustomImage);
        }
    }
}

