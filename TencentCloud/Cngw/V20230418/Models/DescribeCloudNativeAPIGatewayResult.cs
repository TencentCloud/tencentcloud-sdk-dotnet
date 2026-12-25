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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class DescribeCloudNativeAPIGatewayResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>云原生API网关ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>云原生API网关状态。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>云原生API网关名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>云原生API网关类型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>实例版本：</p><ul><li>2.4.1</li><li>2.5.1</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayVersion")]
        public string GatewayVersion{ get; set; }

        /// <summary>
        /// <p>云原生API网关节点信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeConfig")]
        public CloudNativeAPIGatewayNodeConfig NodeConfig{ get; set; }

        /// <summary>
        /// <p>云原生API网关vpc配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcConfig")]
        public CloudNativeAPIGatewayVpcConfig VpcConfig{ get; set; }

        /// <summary>
        /// <p>云原生API网关描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>云原生API网关创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>实例的标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public InstanceTagInfo[] Tags{ get; set; }

        /// <summary>
        /// <p>是否开启 cls 日志</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCls")]
        public bool? EnableCls{ get; set; }

        /// <summary>
        /// <p>付费模式，0表示后付费，1预付费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TradeType")]
        public long? TradeType{ get; set; }

        /// <summary>
        /// <p>实例版本，当前支持开发版、标准版、专业版【TRIAL、STANDARD、PROFESSIONAL】</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeatureVersion")]
        public string FeatureVersion{ get; set; }

        /// <summary>
        /// <p>公网出流量带宽，[1,2048]Mbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternetMaxBandwidthOut")]
        public ulong? InternetMaxBandwidthOut{ get; set; }

        /// <summary>
        /// <p>自动续费标记，0表示默认状态(用户未设置，即初始状态)；<br>1表示自动续费，2表示明确不自动续费(用户设置)，若业务无续费概念或无需自动续费，需要设置为0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public long? AutoRenewFlag{ get; set; }

        /// <summary>
        /// <p>到期时间，预付费时使用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurDeadline")]
        public string CurDeadline{ get; set; }

        /// <summary>
        /// <p>隔离时间，实例隔离时使用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolateTime")]
        public string IsolateTime{ get; set; }

        /// <summary>
        /// <p>是否开启客户端公网。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableInternet")]
        public bool? EnableInternet{ get; set; }

        /// <summary>
        /// <p>实例实际的地域信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineRegion")]
        public string EngineRegion{ get; set; }

        /// <summary>
        /// <p>Ingress class名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IngressClassName")]
        public string IngressClassName{ get; set; }

        /// <summary>
        /// <p>公网计费方式。可选取值 BANDWIDTH | TRAFFIC ，表示按带宽和按流量计费。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternetPayMode")]
        public string InternetPayMode{ get; set; }

        /// <summary>
        /// <p>云原生API网关小版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayMinorVersion")]
        public string GatewayMinorVersion{ get; set; }

        /// <summary>
        /// <p>实例监听的端口信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstancePort")]
        public InstancePort InstancePort{ get; set; }

        /// <summary>
        /// <p>公网CLB默认类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerType")]
        public string LoadBalancerType{ get; set; }

        /// <summary>
        /// <p>公网IP地址列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIpAddresses")]
        public string[] PublicIpAddresses{ get; set; }

        /// <summary>
        /// <p>是否开启删除保护</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteProtect")]
        public bool? DeleteProtect{ get; set; }

        /// <summary>
        /// <p>表示可以升级的版本号</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableVersions")]
        public string[] AvailableVersions{ get; set; }

        /// <summary>
        /// <p>网关可以升级的版本号列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableUpgradeVersions")]
        public string[] AvailableUpgradeVersions{ get; set; }

        /// <summary>
        /// <p>是否提示可升级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableUpgrade")]
        public bool? AvailableUpgrade{ get; set; }

        /// <summary>
        /// <p>可回退的版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailableRollbackVersion")]
        public string AvailableRollbackVersion{ get; set; }

        /// <summary>
        /// <p>强制跳转HTTPS开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceHTTPSRedirect")]
        public bool? ForceHTTPSRedirect{ get; set; }

        /// <summary>
        /// <p>内网IP地址列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIpAddresses")]
        public string[] PrivateIpAddresses{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "GatewayVersion", this.GatewayVersion);
            this.SetParamObj(map, prefix + "NodeConfig.", this.NodeConfig);
            this.SetParamObj(map, prefix + "VpcConfig.", this.VpcConfig);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "EnableCls", this.EnableCls);
            this.SetParamSimple(map, prefix + "TradeType", this.TradeType);
            this.SetParamSimple(map, prefix + "FeatureVersion", this.FeatureVersion);
            this.SetParamSimple(map, prefix + "InternetMaxBandwidthOut", this.InternetMaxBandwidthOut);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamSimple(map, prefix + "CurDeadline", this.CurDeadline);
            this.SetParamSimple(map, prefix + "IsolateTime", this.IsolateTime);
            this.SetParamSimple(map, prefix + "EnableInternet", this.EnableInternet);
            this.SetParamSimple(map, prefix + "EngineRegion", this.EngineRegion);
            this.SetParamSimple(map, prefix + "IngressClassName", this.IngressClassName);
            this.SetParamSimple(map, prefix + "InternetPayMode", this.InternetPayMode);
            this.SetParamSimple(map, prefix + "GatewayMinorVersion", this.GatewayMinorVersion);
            this.SetParamObj(map, prefix + "InstancePort.", this.InstancePort);
            this.SetParamSimple(map, prefix + "LoadBalancerType", this.LoadBalancerType);
            this.SetParamArraySimple(map, prefix + "PublicIpAddresses.", this.PublicIpAddresses);
            this.SetParamSimple(map, prefix + "DeleteProtect", this.DeleteProtect);
            this.SetParamArraySimple(map, prefix + "AvailableVersions.", this.AvailableVersions);
            this.SetParamArraySimple(map, prefix + "AvailableUpgradeVersions.", this.AvailableUpgradeVersions);
            this.SetParamSimple(map, prefix + "AvailableUpgrade", this.AvailableUpgrade);
            this.SetParamSimple(map, prefix + "AvailableRollbackVersion", this.AvailableRollbackVersion);
            this.SetParamSimple(map, prefix + "ForceHTTPSRedirect", this.ForceHTTPSRedirect);
            this.SetParamArraySimple(map, prefix + "PrivateIpAddresses.", this.PrivateIpAddresses);
        }
    }
}

