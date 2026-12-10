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

namespace TencentCloud.Ssa.V20180608.Models
{
    using System.Collections.Generic;

    public class DescribeSocCheckResultListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 查询参数,可支持的查询参数：
        /// Name,Type,AssetType,Result,PloyName,PloyId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public QueryFilter[] Filter{ get; set; }

        /// <summary>
        /// 排序参数,可支持的排序参数：CheckStatus,RiskCount
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sorter")]
        public QuerySort[] Sorter{ get; set; }

        /// <summary>
        /// 当前页码数据，默认值为10
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// 当前页面索引，默认值为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageIndex")]
        public long? PageIndex{ get; set; }

        /// <summary>
        /// 资产id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetId")]
        public string AssetId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filter.", this.Filter);
            this.SetParamArrayObj(map, prefix + "Sorter.", this.Sorter);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "PageIndex", this.PageIndex);
            this.SetParamSimple(map, prefix + "AssetId", this.AssetId);
        }
    }
}

