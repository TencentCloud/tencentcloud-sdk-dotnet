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

namespace TencentCloud.Bmlb.V20180625.Models
{
    using System.Collections.Generic;

    public class LoadBalancer : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 负载均衡器ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerId")]
        public string LoadBalancerId{ get; set; }

        /// <summary>
        /// 项目ID，通过v2/DescribeProject 接口获得
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public ulong? ProjectId{ get; set; }

        /// <summary>
        /// 负载均衡器名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerName")]
        public string LoadBalancerName{ get; set; }

        /// <summary>
        /// 负载均衡的类型 : open表示公网负载均衡类型，internal表示内网负载均衡类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerType")]
        public string LoadBalancerType{ get; set; }

        /// <summary>
        /// 是否筛选独占集群，0表示非独占集群，1表示四层独占集群，2表示七层独占集群，3表示四层和七层独占集群，4表示共享容灾
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Exclusive")]
        public ulong? Exclusive{ get; set; }

        /// <summary>
        /// 该负载均衡对应的tgw集群（fullnat,tunnel,dnat）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TgwSetType")]
        public string TgwSetType{ get; set; }

        /// <summary>
        /// 负载均衡域名。规则：1-60个小写英文字母、数字、点号“.”或连接线“-”。内网类型的负载均衡不能配置该字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 该负载均衡对应的所在的VpcId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 该负载均衡对应的所在的SubnetId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 无
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 无
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// 无
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestPayMode")]
        public string LatestPayMode{ get; set; }

        /// <summary>
        /// 无
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 无
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusTime")]
        public string StatusTime{ get; set; }

        /// <summary>
        /// 私有网络名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// 私有网络Cidr。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcCidrBlock")]
        public string VpcCidrBlock{ get; set; }

        /// <summary>
        /// 负载均衡的IPV4的VIP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerVips")]
        public string[] LoadBalancerVips{ get; set; }

        /// <summary>
        /// 无
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportListenerTypes")]
        public string[] SupportListenerTypes{ get; set; }

        /// <summary>
        /// 无
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public ulong? Bandwidth{ get; set; }

        /// <summary>
        /// 负载均衡个性化配置ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfId")]
        public string ConfId{ get; set; }

        /// <summary>
        /// 无
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfName")]
        public string ConfName{ get; set; }

        /// <summary>
        /// 负载均衡的IPV6的VIP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerVipv6s")]
        public string[] LoadBalancerVipv6s{ get; set; }

        /// <summary>
        /// 负载均衡IP协议类型。ipv4或者ipv6。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpProtocolType")]
        public string IpProtocolType{ get; set; }

        /// <summary>
        /// 保障型网关计费形式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BzPayMode")]
        public string BzPayMode{ get; set; }

        /// <summary>
        /// 保障型网关四层计费指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BzL4Metrics")]
        public string BzL4Metrics{ get; set; }

        /// <summary>
        /// 保障型网关七层计费指标
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BzL7Metrics")]
        public string BzL7Metrics{ get; set; }

        /// <summary>
        /// 该负载均衡对应的所在的整形类型的VpcId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntVpcId")]
        public ulong? IntVpcId{ get; set; }

        /// <summary>
        /// 负载均衡的IPV6或者IPV4的VIP。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurVips")]
        public string[] CurVips{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LoadBalancerId", this.LoadBalancerId);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "LoadBalancerName", this.LoadBalancerName);
            this.SetParamSimple(map, prefix + "LoadBalancerType", this.LoadBalancerType);
            this.SetParamSimple(map, prefix + "Exclusive", this.Exclusive);
            this.SetParamSimple(map, prefix + "TgwSetType", this.TgwSetType);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "LatestPayMode", this.LatestPayMode);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "StatusTime", this.StatusTime);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "VpcCidrBlock", this.VpcCidrBlock);
            this.SetParamArraySimple(map, prefix + "LoadBalancerVips.", this.LoadBalancerVips);
            this.SetParamArraySimple(map, prefix + "SupportListenerTypes.", this.SupportListenerTypes);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "ConfId", this.ConfId);
            this.SetParamSimple(map, prefix + "ConfName", this.ConfName);
            this.SetParamArraySimple(map, prefix + "LoadBalancerVipv6s.", this.LoadBalancerVipv6s);
            this.SetParamSimple(map, prefix + "IpProtocolType", this.IpProtocolType);
            this.SetParamSimple(map, prefix + "BzPayMode", this.BzPayMode);
            this.SetParamSimple(map, prefix + "BzL4Metrics", this.BzL4Metrics);
            this.SetParamSimple(map, prefix + "BzL7Metrics", this.BzL7Metrics);
            this.SetParamSimple(map, prefix + "IntVpcId", this.IntVpcId);
            this.SetParamArraySimple(map, prefix + "CurVips.", this.CurVips);
        }
    }
}

