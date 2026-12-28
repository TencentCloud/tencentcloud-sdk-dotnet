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

namespace TencentCloud.Bdrc.V20260330.Models
{
    using System.Collections.Generic;

    public class DescribeSecurityGroupMappingsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 安全组映射所属的站点对ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SitePairId")]
        public string SitePairId{ get; set; }

        /// <summary>
        /// <p>过滤条件。</p><ul><li>src-security-group-id - Array of String - 是否必填：否 - 按源端安全组ID过滤，精确匹配，多个取值之间为“或”关系。</li><li>target-security-group-id - Array of String - 是否必填：否 - 按目标端安全组ID过滤，精确匹配，多个取值之间为“或”关系。</li></ul><p>说明：单个过滤条件的 Values 数量上限为 100，超出将返回 InvalidParameterValue.LimitExceeded。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public FilterModel[] Filters{ get; set; }

        /// <summary>
        /// 偏移量，默认为0。关于Offset的更进一步介绍请参考 API 简介中的相关小节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 返回数量，默认为20，最大值为500。关于Limit的更进一步介绍请参考 API 简介中的相关小节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 输出结果按升序还是降序，可选值：ASC、DESC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// 输出结果的排序字段，可选值：CREATE_TIME
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderField")]
        public string OrderField{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SitePairId", this.SitePairId);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "OrderField", this.OrderField);
        }
    }
}

