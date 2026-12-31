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

    public class IngressInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 环境ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentId")]
        public string EnvironmentId{ get; set; }

        /// <summary>
        /// IP 地址版本，如 IPV4、IPV6
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressIPVersion")]
        public string AddressIPVersion{ get; set; }

        /// <summary>
        /// Ingress 名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IngressName")]
        public string IngressName{ get; set; }

        /// <summary>
        /// rules 配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public IngressRule[] Rules{ get; set; }

        /// <summary>
        /// 负载均衡实例 ID，可在负载均衡 CLB 控制台实例页面查看，或通过查询负载均衡实例列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClbId")]
        public string ClbId{ get; set; }

        /// <summary>
        /// 环境namespace
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterNamespace")]
        public string ClusterNamespace{ get; set; }

        /// <summary>
        /// tls 配置
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tls")]
        public IngressTls[] Tls{ get; set; }

        /// <summary>
        /// 环境集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// clb ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 是否混合 https，默认 false，可选值 true 代表有 https 协议监听
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mixed")]
        public bool? Mixed{ get; set; }

        /// <summary>
        /// 重定向模式，可选值：
        /// - AUTO（自动重定向http到https）
        /// - NONE（不使用重定向）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RewriteType")]
        public string RewriteType{ get; set; }

        /// <summary>
        /// clb 域名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvironmentId", this.EnvironmentId);
            this.SetParamSimple(map, prefix + "AddressIPVersion", this.AddressIPVersion);
            this.SetParamSimple(map, prefix + "IngressName", this.IngressName);
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
            this.SetParamSimple(map, prefix + "ClbId", this.ClbId);
            this.SetParamSimple(map, prefix + "ClusterNamespace", this.ClusterNamespace);
            this.SetParamArrayObj(map, prefix + "Tls.", this.Tls);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Mixed", this.Mixed);
            this.SetParamSimple(map, prefix + "RewriteType", this.RewriteType);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
        }
    }
}

