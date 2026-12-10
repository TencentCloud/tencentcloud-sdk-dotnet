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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class ExportIpTraceLogRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ES集群ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>开始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>起始偏移量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>数据条数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>访问IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteIp")]
        public string[] RemoteIp{ get; set; }

        /// <summary>
        /// <p>Request/Response 请求/返回, 非必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceType")]
        public string[] TraceType{ get; set; }

        /// <summary>
        /// <p>Public/Private 公网访问/内网访问, 非必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetType")]
        public string[] NetType{ get; set; }

        /// <summary>
        /// <p>POST/GET/PUT/DELETE/HEAD/OPTIONS/PATCH/CONNECT/TRACE/CONNECT等, 非必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReqTypeOrRspStatus")]
        public string[] ReqTypeOrRspStatus{ get; set; }

        /// <summary>
        /// <p>关键字模糊查询，支持Lucene Query String</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchKey")]
        public string SearchKey{ get; set; }

        /// <summary>
        /// <p>uri搜索</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uri")]
        public string Uri{ get; set; }

        /// <summary>
        /// <p>集群节点IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeIp")]
        public string[] NodeIp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArraySimple(map, prefix + "RemoteIp.", this.RemoteIp);
            this.SetParamArraySimple(map, prefix + "TraceType.", this.TraceType);
            this.SetParamArraySimple(map, prefix + "NetType.", this.NetType);
            this.SetParamArraySimple(map, prefix + "ReqTypeOrRspStatus.", this.ReqTypeOrRspStatus);
            this.SetParamSimple(map, prefix + "SearchKey", this.SearchKey);
            this.SetParamSimple(map, prefix + "Uri", this.Uri);
            this.SetParamArraySimple(map, prefix + "NodeIp.", this.NodeIp);
        }
    }
}

