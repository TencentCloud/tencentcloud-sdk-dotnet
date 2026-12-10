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

namespace TencentCloud.Bm.V20180423.Models
{
    using System.Collections.Generic;

    public class DescribePsaRegulationsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数量限制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 偏移量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 规则ID过滤，支持模糊查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PsaIds")]
        public string[] PsaIds{ get; set; }

        /// <summary>
        /// 规则别名过滤，支持模糊查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PsaNames")]
        public string[] PsaNames{ get; set; }

        /// <summary>
        /// 标签过滤
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// 排序字段，取值支持：CreateTime
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderField")]
        public string OrderField{ get; set; }

        /// <summary>
        /// 排序方式 0:递增(默认) 1:递减
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public ulong? Order{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamArraySimple(map, prefix + "PsaIds.", this.PsaIds);
            this.SetParamArraySimple(map, prefix + "PsaNames.", this.PsaNames);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "OrderField", this.OrderField);
            this.SetParamSimple(map, prefix + "Order", this.Order);
        }
    }
}

