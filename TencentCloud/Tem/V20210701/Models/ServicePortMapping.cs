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

    public class ServicePortMapping : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务类型：如：EXTERNAL，VPC，CLUSTER
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 服务名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// 集群内访问vip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterIp")]
        public string ClusterIp{ get; set; }

        /// <summary>
        /// 集群外访问vip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalIp")]
        public string ExternalIp{ get; set; }

        /// <summary>
        /// 子网 ID，可在私有网络控制台子网页查看，或通过查询子网列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 私有网络 VPC ID，可在私有网络控制台 VPC 页面查看，或通过查询私有网络列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 负载均衡实例 ID，可在负载均衡 CLB 控制台实例页面查看，或通过查询负载均衡实例列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalanceId")]
        public string LoadBalanceId{ get; set; }

        /// <summary>
        /// yaml 内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Yaml")]
        public string Yaml{ get; set; }

        /// <summary>
        /// 暴露端口列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ports")]
        public long?[] Ports{ get; set; }

        /// <summary>
        /// 端口映射数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortMappingItemList")]
        public ServicePortMappingItem[] PortMappingItemList{ get; set; }

        /// <summary>
        /// clb domain
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalDomain")]
        public string ExternalDomain{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "ClusterIp", this.ClusterIp);
            this.SetParamSimple(map, prefix + "ExternalIp", this.ExternalIp);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "LoadBalanceId", this.LoadBalanceId);
            this.SetParamSimple(map, prefix + "Yaml", this.Yaml);
            this.SetParamArraySimple(map, prefix + "Ports.", this.Ports);
            this.SetParamArrayObj(map, prefix + "PortMappingItemList.", this.PortMappingItemList);
            this.SetParamSimple(map, prefix + "ExternalDomain", this.ExternalDomain);
        }
    }
}

