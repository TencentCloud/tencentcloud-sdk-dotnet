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

    public class DescribeDisasterRecoverySitePairsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>要查询的容灾策略产品类型。取值范围：INSTANCE 。</p><p>枚举值：</p><ul><li>INSTANCE： CVM站点对</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SitePairType")]
        public string SitePairType{ get; set; }

        /// <summary>
        /// <p>要查询的容灾策略ID列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SitePairIds")]
        public string[] SitePairIds{ get; set; }

        /// <summary>
        /// <p>过滤条件。</p><ul><li>disaster-recovery-site-pair-id - Array of String - 是否必填：否 - 按容灾站点对ID过滤，取值格式为 sitepair-xxxxxxxx，格式非法将报错。</li><li>disaster-recovery-site-pair-name - Array of String - 是否必填：否 - 按容灾站点对名称过滤，模糊匹配，多个取值之间为“或”关系。</li><li>disaster-recovery-site-pair-state - Array of String - 是否必填：否 - 按容灾站点对状态过滤，取值：NORMAL（可用）。已删除的站点对不会返回。</li><li>disaster-recovery-type - Array of String - 是否必填：否 - 按容灾类型过滤，取值：CROSS_ZONE（跨可用区容灾）、CROSS_REGION（跨地域容灾）、CROSS_CLOUD（跨云容灾）。取值非法将报错。</li><li>create-from - Array of String - 是否必填：否 - 按站点对创建端过滤，取值：LOCAL（本端创建）、PEER（对端创建）。</li><li>source-zone - Array of String - 是否必填：否 - 按源端可用区过滤，取值为可用区ID（如 ap-guangzhou-1）；因可能为其他地域的可用区，不做取值校验。</li><li>target-zone - Array of String - 是否必填：否 - 按目标端可用区过滤，取值为可用区ID；因可能为其他地域的可用区，不做取值校验。</li><li>source-region - Array of String - 是否必填：否 - 按源端地域过滤，取值为地域ID（如 ap-guangzhou）；因可能为其他云的地域，不做取值校验。</li><li>target-region - Array of String - 是否必填：否 - 按目标端地域过滤，取值为地域ID；因可能为其他云的地域，不做取值校验。</li><li>source-cloud-name - Array of String - 是否必填：否 - 按源端云名称过滤，仅在入参 IsCrossCloud 为 true 时支持，其余场景传入将报错。</li><li>target-cloud-name - Array of String - 是否必填：否 - 按目标端云名称过滤，仅在入参 IsCrossCloud 为 true 时支持，其余场景传入将报错。</li></ul><p>说明：单个过滤条件的 Values 数量上限为 100，超出将返回 InvalidParameterValue.LimitExceeded。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public FilterModel[] Filters{ get; set; }

        /// <summary>
        /// <p>偏移量，默认为0。关于Offset的更进一步介绍请参考 API 简介中的相关小节。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>返回数量，默认为20，最大值为100。关于Limit的更进一步介绍请参考 API 简介中的相关小节。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>输出结果按升序还是降序，DESC表示降序，ASC表示升序</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// <p>输出结果的排序字段</p><p>枚举值：</p><ul><li>CREATE_TIME： 创建时间</li></ul><p>默认值：CREATE_TIME</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderField")]
        public string OrderField{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SitePairType", this.SitePairType);
            this.SetParamArraySimple(map, prefix + "SitePairIds.", this.SitePairIds);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "OrderField", this.OrderField);
        }
    }
}

