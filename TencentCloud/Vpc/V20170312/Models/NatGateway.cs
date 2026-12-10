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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class NatGateway : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// NAT网关的ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatGatewayId")]
        public string NatGatewayId{ get; set; }

        /// <summary>
        /// NAT网关的名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatGatewayName")]
        public string NatGatewayName{ get; set; }

        /// <summary>
        /// NAT网关创建的时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// NAT网关的状态。
        ///  'PENDING'：生产中，'DELETING'：删除中/子实例关闭中，'AVAILABLE'：运行中，'UPDATING'：升级中，
        /// ‘PENDFAILURE’：创建失败，‘DELETEFAILURE：删除失败，‘DENIED’：子实例关闭中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// 网关最大外网出带宽(单位:Mbps)。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternetMaxBandwidthOut")]
        public ulong? InternetMaxBandwidthOut{ get; set; }

        /// <summary>
        /// 网关并发连接上限。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrentConnection")]
        public ulong? MaxConcurrentConnection{ get; set; }

        /// <summary>
        /// 绑定NAT网关的公网IP对象数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIpAddressSet")]
        public NatGatewayAddress[] PublicIpAddressSet{ get; set; }

        /// <summary>
        /// NAT网关网络状态。“AVAILABLE”:运行中, “UNAVAILABLE”:不可用, “INSUFFICIENT”:欠费停服。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkState")]
        public string NetworkState{ get; set; }

        /// <summary>
        /// NAT网关的端口转发规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationIpPortTranslationNatRuleSet")]
        public DestinationIpPortTranslationNatRule[] DestinationIpPortTranslationNatRuleSet{ get; set; }

        /// <summary>
        /// VPC实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// NAT网关所在的可用区。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 绑定的专线网关ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DirectConnectGatewayIds")]
        public string[] DirectConnectGatewayIds{ get; set; }

        /// <summary>
        /// 所属子网ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 标签键值对。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSet")]
        public Tag[] TagSet{ get; set; }

        /// <summary>
        /// NAT网关绑定的安全组列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupSet")]
        public string[] SecurityGroupSet{ get; set; }

        /// <summary>
        /// NAT网关的SNAT转发规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIpTranslationNatRuleSet")]
        public SourceIpTranslationNatRule[] SourceIpTranslationNatRuleSet{ get; set; }

        /// <summary>
        /// 是否独享型NAT。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsExclusive")]
        public bool? IsExclusive{ get; set; }

        /// <summary>
        /// 独享型NAT所在的网关集群的带宽(单位:Mbps)，当IsExclusive为false时无此字段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveGatewayBandwidth")]
        public ulong? ExclusiveGatewayBandwidth{ get; set; }

        /// <summary>
        /// NAT网关是否被封禁。“NORMAL”：未被封禁，“RESTRICTED”：已被封禁。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestrictState")]
        public string RestrictState{ get; set; }

        /// <summary>
        /// NAT网关类型，1表示传统型NAT网关，2表示标准型NAT网关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatProductVersion")]
        public ulong? NatProductVersion{ get; set; }

        /// <summary>
        /// true代表仅允许匹配SNAT规则的内网IP的流量进行转发，false代表所有内网IP发起的流量都进行转发。默认为false。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrictSnatMode")]
        public bool? StrictSnatMode{ get; set; }

        /// <summary>
        /// 是否启用根据目的网段选择SNAT使用的EIP功能	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmartScheduleMode")]
        public bool? SmartScheduleMode{ get; set; }

        /// <summary>
        /// NAT实例归属的专属集群id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DedicatedClusterId")]
        public string DedicatedClusterId{ get; set; }

        /// <summary>
        /// NAT实例是否开启删除保护
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletionProtectionEnabled")]
        public bool? DeletionProtectionEnabled{ get; set; }

        /// <summary>
        /// NAT实例连接超时时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionStateTimeouts")]
        public ConnectionStateTimeouts ConnectionStateTimeouts{ get; set; }

        /// <summary>
        /// 独享实例规格。取值范围：ExclusiveSmall/ExclusiveMedium1/ExclusiveLarge1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExclusiveType")]
        public string ExclusiveType{ get; set; }

        /// <summary>
        /// 标准型NAT网关自动扩容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScaling")]
        public bool? AutoScaling{ get; set; }

        /// <summary>
        /// 是否代答公网发给NAT网关上弹性公网IP的ICMP echo请求报文，默认为true，应答请求报文；false代表不应答。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ICMPProxy")]
        public bool? ICMPProxy{ get; set; }

        /// <summary>
        /// 同一个内网地址通过NAT网关访问同一个目的IP时，是否使用固定的弹性公网IP。默认为true，使用固定IP；false代表使用随机IP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicAddressAffinity")]
        public bool? PublicAddressAffinity{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NatGatewayId", this.NatGatewayId);
            this.SetParamSimple(map, prefix + "NatGatewayName", this.NatGatewayName);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "InternetMaxBandwidthOut", this.InternetMaxBandwidthOut);
            this.SetParamSimple(map, prefix + "MaxConcurrentConnection", this.MaxConcurrentConnection);
            this.SetParamArrayObj(map, prefix + "PublicIpAddressSet.", this.PublicIpAddressSet);
            this.SetParamSimple(map, prefix + "NetworkState", this.NetworkState);
            this.SetParamArrayObj(map, prefix + "DestinationIpPortTranslationNatRuleSet.", this.DestinationIpPortTranslationNatRuleSet);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamArraySimple(map, prefix + "DirectConnectGatewayIds.", this.DirectConnectGatewayIds);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamArrayObj(map, prefix + "TagSet.", this.TagSet);
            this.SetParamArraySimple(map, prefix + "SecurityGroupSet.", this.SecurityGroupSet);
            this.SetParamArrayObj(map, prefix + "SourceIpTranslationNatRuleSet.", this.SourceIpTranslationNatRuleSet);
            this.SetParamSimple(map, prefix + "IsExclusive", this.IsExclusive);
            this.SetParamSimple(map, prefix + "ExclusiveGatewayBandwidth", this.ExclusiveGatewayBandwidth);
            this.SetParamSimple(map, prefix + "RestrictState", this.RestrictState);
            this.SetParamSimple(map, prefix + "NatProductVersion", this.NatProductVersion);
            this.SetParamSimple(map, prefix + "StrictSnatMode", this.StrictSnatMode);
            this.SetParamSimple(map, prefix + "SmartScheduleMode", this.SmartScheduleMode);
            this.SetParamSimple(map, prefix + "DedicatedClusterId", this.DedicatedClusterId);
            this.SetParamSimple(map, prefix + "DeletionProtectionEnabled", this.DeletionProtectionEnabled);
            this.SetParamObj(map, prefix + "ConnectionStateTimeouts.", this.ConnectionStateTimeouts);
            this.SetParamSimple(map, prefix + "ExclusiveType", this.ExclusiveType);
            this.SetParamSimple(map, prefix + "AutoScaling", this.AutoScaling);
            this.SetParamSimple(map, prefix + "ICMPProxy", this.ICMPProxy);
            this.SetParamSimple(map, prefix + "PublicAddressAffinity", this.PublicAddressAffinity);
        }
    }
}

