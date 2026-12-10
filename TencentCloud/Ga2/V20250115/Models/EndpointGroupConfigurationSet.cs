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

namespace TencentCloud.Ga2.V20250115.Models
{
    using System.Collections.Generic;

    public class EndpointGroupConfigurationSet : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>全球加速实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalAcceleratorId")]
        public string GlobalAcceleratorId{ get; set; }

        /// <summary>
        /// <p>监听器实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// <p>终端节点组ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointGroupId")]
        public string EndpointGroupId{ get; set; }

        /// <summary>
        /// <p>名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>地域。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointGroupRegion")]
        public string EndpointGroupRegion{ get; set; }

        /// <summary>
        /// <p>描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>终端节点信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointConfigurations")]
        public EndpointConfigurations[] EndpointConfigurations{ get; set; }

        /// <summary>
        /// <p>是否开启健康检查。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableHealthCheck")]
        public bool? EnableHealthCheck{ get; set; }

        /// <summary>
        /// <p>响应超时时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectTimeout")]
        public ulong? ConnectTimeout{ get; set; }

        /// <summary>
        /// <p>健康检查间隔。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckInterval")]
        public ulong? HealthCheckInterval{ get; set; }

        /// <summary>
        /// <p>不健康阈值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnhealthyThreshold")]
        public ulong? UnhealthyThreshold{ get; set; }

        /// <summary>
        /// <p>健康阈值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthyThreshold")]
        public ulong? HealthyThreshold{ get; set; }

        /// <summary>
        /// <p>检查协议。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckType")]
        public string CheckType{ get; set; }

        /// <summary>
        /// <p>检查端口。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckPort")]
        public ulong? CheckPort{ get; set; }

        /// <summary>
        /// <p>检查内容。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContextType")]
        public string ContextType{ get; set; }

        /// <summary>
        /// <p>检查请求。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckSendContext")]
        public string CheckSendContext{ get; set; }

        /// <summary>
        /// <p>检查返回结果。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckRecvContext")]
        public string CheckRecvContext{ get; set; }

        /// <summary>
        /// <p>检查域名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckDomain")]
        public string CheckDomain{ get; set; }

        /// <summary>
        /// <p>检查URL。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckPath")]
        public string CheckPath{ get; set; }

        /// <summary>
        /// <p>请求方式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckMethod")]
        public string CheckMethod{ get; set; }

        /// <summary>
        /// <p>状态检测码。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusMask")]
        public string[] StatusMask{ get; set; }

        /// <summary>
        /// <p>终端节点组类型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointGroupType")]
        public string EndpointGroupType{ get; set; }

        /// <summary>
        /// <p>回源协议。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForwardProtocol")]
        public string ForwardProtocol{ get; set; }

        /// <summary>
        /// <p>端口映射信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortOverrides")]
        public PortOverride[] PortOverrides{ get; set; }

        /// <summary>
        /// <p>自定义终端节点组是否绑定七层转发规则。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VirtualExistForwardingRuleFlag")]
        public bool? VirtualExistForwardingRuleFlag{ get; set; }

        /// <summary>
        /// <p>出终端节点组公网IP。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginPublicIps")]
        public string[] OriginPublicIps{ get; set; }

        /// <summary>
        /// <p>运营商类型；中国移动(CMCC)，中国联通(CUCC)，中国电信(CTCC)。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IspType")]
        public string IspType{ get; set; }

        /// <summary>
        /// <p>HPPTS加密算法套件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CipherPolicyId")]
        public string CipherPolicyId{ get; set; }

        /// <summary>
        /// <p>仅HTTPS回源协议支持选择[&#39;HTTP/1.1&#39;, &#39;HTTP/2&#39;]</p><p>枚举值：</p><ul><li>HTTP/1.1： 版本HTTP/1.1</li><li>HTTP/2： 版本HTTP/2</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpVersion")]
        public string HttpVersion{ get; set; }

        /// <summary>
        /// <p>出终端节点组内网IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginPrivateIps")]
        public string[] OriginPrivateIps{ get; set; }

        /// <summary>
        /// <p>出终端节点组公网CIDR</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginPublicCidrs")]
        public string[] OriginPublicCidrs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GlobalAcceleratorId", this.GlobalAcceleratorId);
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamSimple(map, prefix + "EndpointGroupId", this.EndpointGroupId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "EndpointGroupRegion", this.EndpointGroupRegion);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArrayObj(map, prefix + "EndpointConfigurations.", this.EndpointConfigurations);
            this.SetParamSimple(map, prefix + "EnableHealthCheck", this.EnableHealthCheck);
            this.SetParamSimple(map, prefix + "ConnectTimeout", this.ConnectTimeout);
            this.SetParamSimple(map, prefix + "HealthCheckInterval", this.HealthCheckInterval);
            this.SetParamSimple(map, prefix + "UnhealthyThreshold", this.UnhealthyThreshold);
            this.SetParamSimple(map, prefix + "HealthyThreshold", this.HealthyThreshold);
            this.SetParamSimple(map, prefix + "CheckType", this.CheckType);
            this.SetParamSimple(map, prefix + "CheckPort", this.CheckPort);
            this.SetParamSimple(map, prefix + "ContextType", this.ContextType);
            this.SetParamSimple(map, prefix + "CheckSendContext", this.CheckSendContext);
            this.SetParamSimple(map, prefix + "CheckRecvContext", this.CheckRecvContext);
            this.SetParamSimple(map, prefix + "CheckDomain", this.CheckDomain);
            this.SetParamSimple(map, prefix + "CheckPath", this.CheckPath);
            this.SetParamSimple(map, prefix + "CheckMethod", this.CheckMethod);
            this.SetParamArraySimple(map, prefix + "StatusMask.", this.StatusMask);
            this.SetParamSimple(map, prefix + "EndpointGroupType", this.EndpointGroupType);
            this.SetParamSimple(map, prefix + "ForwardProtocol", this.ForwardProtocol);
            this.SetParamArrayObj(map, prefix + "PortOverrides.", this.PortOverrides);
            this.SetParamSimple(map, prefix + "VirtualExistForwardingRuleFlag", this.VirtualExistForwardingRuleFlag);
            this.SetParamArraySimple(map, prefix + "OriginPublicIps.", this.OriginPublicIps);
            this.SetParamSimple(map, prefix + "IspType", this.IspType);
            this.SetParamSimple(map, prefix + "CipherPolicyId", this.CipherPolicyId);
            this.SetParamSimple(map, prefix + "HttpVersion", this.HttpVersion);
            this.SetParamArraySimple(map, prefix + "OriginPrivateIps.", this.OriginPrivateIps);
            this.SetParamArraySimple(map, prefix + "OriginPublicCidrs.", this.OriginPublicCidrs);
        }
    }
}

