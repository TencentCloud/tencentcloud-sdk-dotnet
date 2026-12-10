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

    public class DescribeTrafficMirrorsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 流量镜像实例ID的数组，支持批量查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficMirrorIds")]
        public string[] TrafficMirrorIds{ get; set; }

        /// <summary>
        /// 流量镜像实例别名数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Aliases")]
        public string[] Aliases{ get; set; }

        /// <summary>
        /// 流量镜像实例所属的私有网络ID数组，形如：vpc-xxx。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcIds")]
        public string[] VpcIds{ get; set; }

        /// <summary>
        /// 分页的偏移量，也即从第几条记录开始查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 单次查询返回的条目数，默认值：500。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 排序字段。trafficMirrorId或者createTime。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderField")]
        public string OrderField{ get; set; }

        /// <summary>
        /// 排序方式，取值：0:增序(默认)，1:降序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public long? Order{ get; set; }

        /// <summary>
        /// 模糊匹配trafficMirrorId或者alias字段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchKey")]
        public string SearchKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "TrafficMirrorIds.", this.TrafficMirrorIds);
            this.SetParamArraySimple(map, prefix + "Aliases.", this.Aliases);
            this.SetParamArraySimple(map, prefix + "VpcIds.", this.VpcIds);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "OrderField", this.OrderField);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "SearchKey", this.SearchKey);
        }
    }
}

