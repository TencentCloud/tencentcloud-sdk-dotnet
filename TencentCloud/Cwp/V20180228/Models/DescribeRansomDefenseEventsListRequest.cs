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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class DescribeRansomDefenseEventsListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>分页参数 最大100条</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>分页参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>过滤条件。</p><li>HostName- string- 主机名称</li><li>Status - Uint64 - 0待处理，1已处理，2已信任</li><li>HostIp- String - 主机ip</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filters[] Filters{ get; set; }

        /// <summary>
        /// <p>排序方法 ASC DESC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// <p>排序字段支持CreateTime</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("By")]
        public string By{ get; set; }

        /// <summary>
        /// <p>事件创建起始时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateBeginTime")]
        public string CreateBeginTime{ get; set; }

        /// <summary>
        /// <p>事件创建结束时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateEndTime")]
        public string CreateEndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "By", this.By);
            this.SetParamSimple(map, prefix + "CreateBeginTime", this.CreateBeginTime);
            this.SetParamSimple(map, prefix + "CreateEndTime", this.CreateEndTime);
        }
    }
}

