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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class KongRoutePreview : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>服务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// <p>服务名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>HTTP 方法列表。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Methods")]
        public string[] Methods{ get; set; }

        /// <summary>
        /// <p>路径列表。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Paths")]
        public string[] Paths{ get; set; }

        /// <summary>
        /// <p>域名列表。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hosts")]
        public string[] Hosts{ get; set; }

        /// <summary>
        /// <p>协议列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocols")]
        public string[] Protocols{ get; set; }

        /// <summary>
        /// <p>是否保留 Host 头。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreserveHost")]
        public bool? PreserveHost{ get; set; }

        /// <summary>
        /// <p>HTTPS 重定向状态码。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpsRedirectStatusCode")]
        public long? HttpsRedirectStatusCode{ get; set; }

        /// <summary>
        /// <p>是否去除匹配的路径前缀。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StripPath")]
        public bool? StripPath{ get; set; }

        /// <summary>
        /// <p>创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>是否开启了强制HTTPS</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceHttps")]
        [System.Obsolete]
        public bool? ForceHttps{ get; set; }

        /// <summary>
        /// <p>服务名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>服务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceID")]
        public string ServiceID{ get; set; }

        /// <summary>
        /// <p>目的端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationPorts")]
        public ulong?[] DestinationPorts{ get; set; }

        /// <summary>
        /// <p>路由匹配的 Headers 键值列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public KVMapping[] Headers{ get; set; }

        /// <summary>
        /// <p>是否缓存请求body，默认true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestBuffering")]
        public bool? RequestBuffering{ get; set; }

        /// <summary>
        /// <p>是否缓存响应body，默认true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResponseBuffering")]
        public bool? ResponseBuffering{ get; set; }

        /// <summary>
        /// <p>正则优先级</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegexPriority")]
        public long? RegexPriority{ get; set; }

        /// <summary>
        /// <p>querystring参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryStringParameters")]
        public KVMapping[] QueryStringParameters{ get; set; }

        /// <summary>
        /// <p>路由来源</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteSource")]
        public string RouteSource{ get; set; }

        /// <summary>
        /// <p>用户绑定的业务标签（路由/服务标签分组能力，不含 Kong 内部 tag）。未绑定时字段为空数组或不返回。关联需求：路由/服务标签分组管理</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public KongUserTagKV[] Tags{ get; set; }

        /// <summary>
        /// <p>超时时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public long? Timeout{ get; set; }

        /// <summary>
        /// <p>路由超时配置的来源。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeoutSource")]
        public string TimeoutSource{ get; set; }

        /// <summary>
        /// <p>路由各 Host 的证书状态列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostCerts")]
        public HostCertStatus[] HostCerts{ get; set; }

        /// <summary>
        /// <p>熔断标识：路由 route/inherited，服务 service；空串/缺失=无标识</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BreakerBadge")]
        public string BreakerBadge{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "Methods.", this.Methods);
            this.SetParamArraySimple(map, prefix + "Paths.", this.Paths);
            this.SetParamArraySimple(map, prefix + "Hosts.", this.Hosts);
            this.SetParamArraySimple(map, prefix + "Protocols.", this.Protocols);
            this.SetParamSimple(map, prefix + "PreserveHost", this.PreserveHost);
            this.SetParamSimple(map, prefix + "HttpsRedirectStatusCode", this.HttpsRedirectStatusCode);
            this.SetParamSimple(map, prefix + "StripPath", this.StripPath);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ForceHttps", this.ForceHttps);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "ServiceID", this.ServiceID);
            this.SetParamArraySimple(map, prefix + "DestinationPorts.", this.DestinationPorts);
            this.SetParamArrayObj(map, prefix + "Headers.", this.Headers);
            this.SetParamSimple(map, prefix + "RequestBuffering", this.RequestBuffering);
            this.SetParamSimple(map, prefix + "ResponseBuffering", this.ResponseBuffering);
            this.SetParamSimple(map, prefix + "RegexPriority", this.RegexPriority);
            this.SetParamArrayObj(map, prefix + "QueryStringParameters.", this.QueryStringParameters);
            this.SetParamSimple(map, prefix + "RouteSource", this.RouteSource);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "TimeoutSource", this.TimeoutSource);
            this.SetParamArrayObj(map, prefix + "HostCerts.", this.HostCerts);
            this.SetParamSimple(map, prefix + "BreakerBadge", this.BreakerBadge);
        }
    }
}

