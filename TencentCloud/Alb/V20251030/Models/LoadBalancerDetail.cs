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

namespace TencentCloud.Alb.V20251030.Models
{
    using System.Collections.Generic;

    public class LoadBalancerDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 访问日志配置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessLogConfig")]
        public AccessLogConfig AccessLogConfig{ get; set; }

        /// <summary>
        /// IP 地址版本，取值 IPv4 或 IPv6。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressIpVersion")]
        public string AddressIpVersion{ get; set; }

        /// <summary>
        /// 应用型负载均衡实例的网络地址类型。取值：
        /// 
        /// - **Internet/Public**：负载均衡具有公网IP地址，DNS域名被解析到公网IP，因此可以在公网环境访问。
        /// 
        /// - **Intranet/Internal**：负载均衡只有私网IP地址，DNS域名被解析到私网IP，因此只能被负载均衡所在VPC的内网环境访问。
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressType")]
        public string AddressType{ get; set; }

        /// <summary>
        /// 资源创建时间，格式为`yyyy-MM-ddTHH:mm:ss±hh:mm`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 删除保护设置信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletionProtection")]
        public DeletionProtectionConfig DeletionProtection{ get; set; }

        /// <summary>
        /// DNS域名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 负载均衡实例付计费配置信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerBillingConfig")]
        public LoadBalancerBillingConfig LoadBalancerBillingConfig{ get; set; }

        /// <summary>
        /// 负载均衡实例 ID，格式为 alb- 后接 8 位字母数字。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerId")]
        public string LoadBalancerId{ get; set; }

        /// <summary>
        /// 实例名称。
        /// 
        /// 长度为1~80个字符，可包含中文、字母、数字、短划线（-）、正斜线（/）、半角句号（.）和下划线（_）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerName")]
        public string LoadBalancerName{ get; set; }

        /// <summary>
        /// 应用型负载均衡操作锁配置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerOperationLocks")]
        public LoadBalancerOperationLocksItem[] LoadBalancerOperationLocks{ get; set; }

        /// <summary>
        /// 应用型负载均衡实例状态。取值：
        /// 
        /// - **Provisioning**：创建中。
        /// - **Active**: 运行中。
        /// - **Configuring**: 变配中。
        /// - **Deleting**：删除中。
        /// - **ProvisionFailed**：创建失败。
        /// - **ConfigureFailed**：变配失败。
        /// - **DeletionFailed**：删除失败。
        /// - **Abnormal**：异常状态，具体异常原因参见LoadBalancerOperationLocks字段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerStatus")]
        public string LoadBalancerStatus{ get; set; }

        /// <summary>
        /// 修改保护设置信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModificationProtection")]
        public ModificationProtectionInfo ModificationProtection{ get; set; }

        /// <summary>
        /// 应用型负载均衡实例绑定的安全组ID集合。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// 标签。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }

        /// <summary>
        /// 私有网络 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 可用区及子网映射列表，最多返回10个可用区。若当前地域支持2个及以上可用区，至少返回2个及以上可用区。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneMappings")]
        public ZoneMappingInfo[] ZoneMappings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "AccessLogConfig.", this.AccessLogConfig);
            this.SetParamSimple(map, prefix + "AddressIpVersion", this.AddressIpVersion);
            this.SetParamSimple(map, prefix + "AddressType", this.AddressType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamObj(map, prefix + "DeletionProtection.", this.DeletionProtection);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamObj(map, prefix + "LoadBalancerBillingConfig.", this.LoadBalancerBillingConfig);
            this.SetParamSimple(map, prefix + "LoadBalancerId", this.LoadBalancerId);
            this.SetParamSimple(map, prefix + "LoadBalancerName", this.LoadBalancerName);
            this.SetParamArrayObj(map, prefix + "LoadBalancerOperationLocks.", this.LoadBalancerOperationLocks);
            this.SetParamSimple(map, prefix + "LoadBalancerStatus", this.LoadBalancerStatus);
            this.SetParamObj(map, prefix + "ModificationProtection.", this.ModificationProtection);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamArrayObj(map, prefix + "ZoneMappings.", this.ZoneMappings);
        }
    }
}

