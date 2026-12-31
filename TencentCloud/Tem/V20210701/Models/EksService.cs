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

    public class EksService : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 可用端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ports")]
        public long?[] Ports{ get; set; }

        /// <summary>
        /// yaml 内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Yaml")]
        public string Yaml{ get; set; }

        /// <summary>
        /// 服务名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        public string ApplicationName{ get; set; }

        /// <summary>
        /// 版本名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VersionName")]
        public string VersionName{ get; set; }

        /// <summary>
        /// 内网ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterIp")]
        public string[] ClusterIp{ get; set; }

        /// <summary>
        /// 外网ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalIp")]
        public string ExternalIp{ get; set; }

        /// <summary>
        /// 访问类型，可选值：
        /// - EXTERNAL（公网访问）
        /// - VPC（vpc内访问）
        /// - CLUSTER（集群内访问）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 子网 ID，只在类型为 vpc 访问时才有值，可在私有网络控制台子网页查看，或通过查询子网列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 负载均衡实例 ID，只在外网访问和 vpc 内访问时才有值（默认自动创建），可在负载均衡 CLB 控制台实例页面查看，或通过查询负载均衡实例列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalanceId")]
        public string LoadBalanceId{ get; set; }

        /// <summary>
        /// 端口映射
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortMappings")]
        public PortMapping[] PortMappings{ get; set; }

        /// <summary>
        /// 每种类型访问配置详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServicePortMappingList")]
        public ServicePortMapping[] ServicePortMappingList{ get; set; }

        /// <summary>
        /// 刷新复写所有类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlushAll")]
        public bool? FlushAll{ get; set; }

        /// <summary>
        /// 1: 下次部署自动注入注册中心信息；0：不注入
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRegistryNextDeploy")]
        public long? EnableRegistryNextDeploy{ get; set; }

        /// <summary>
        /// 返回应用id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// 所有服务IP是否已经ready
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllIpDone")]
        public bool? AllIpDone{ get; set; }

        /// <summary>
        /// clb 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalDomain")]
        public string ExternalDomain{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Ports.", this.Ports);
            this.SetParamSimple(map, prefix + "Yaml", this.Yaml);
            this.SetParamSimple(map, prefix + "ApplicationName", this.ApplicationName);
            this.SetParamSimple(map, prefix + "VersionName", this.VersionName);
            this.SetParamArraySimple(map, prefix + "ClusterIp.", this.ClusterIp);
            this.SetParamSimple(map, prefix + "ExternalIp", this.ExternalIp);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "LoadBalanceId", this.LoadBalanceId);
            this.SetParamArrayObj(map, prefix + "PortMappings.", this.PortMappings);
            this.SetParamArrayObj(map, prefix + "ServicePortMappingList.", this.ServicePortMappingList);
            this.SetParamSimple(map, prefix + "FlushAll", this.FlushAll);
            this.SetParamSimple(map, prefix + "EnableRegistryNextDeploy", this.EnableRegistryNextDeploy);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "AllIpDone", this.AllIpDone);
            this.SetParamSimple(map, prefix + "ExternalDomain", this.ExternalDomain);
        }
    }
}

