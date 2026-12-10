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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class ExportPrometheusReadOnlyDynamicAPIRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Prometheus 实例 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>HTTP 方法名 GET/POST/PUT/DELETE 等</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// <p>HTTP 路径（包括 query string）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>HTTP 请求体，任何数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestBody")]
        public string RequestBody{ get; set; }

        /// <summary>
        /// <p>HTTP 请求头</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Headers")]
        public PrometheusStringKeyValuePair[] Headers{ get; set; }

        /// <summary>
        /// <p>是否请求自监控数据。自监控仅支持 /api/v1/query 与 /api/v1/query_range 接口。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelfMonitor")]
        public bool? SelfMonitor{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "RequestBody", this.RequestBody);
            this.SetParamArrayObj(map, prefix + "Headers.", this.Headers);
            this.SetParamSimple(map, prefix + "SelfMonitor", this.SelfMonitor);
        }
    }
}

