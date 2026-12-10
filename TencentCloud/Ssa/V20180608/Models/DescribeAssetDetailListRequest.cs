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

    public class DescribeAssetDetailListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 查询条件，可支持的查询字段：AssetUniqid,AssetName,AssetIpAll,AssetVpcid,Tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filter")]
        public AssetQueryFilter[] Filter{ get; set; }

        /// <summary>
        /// 排序条件，可支持的排序字段：
        /// AssetCspmRiskNum,AssetVulNum,AssetEventNum,SsaAssetDiscoverTime
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sorter")]
        public QuerySort[] Sorter{ get; set; }

        /// <summary>
        /// 风险标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskTags")]
        public string[] RiskTags{ get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string[] Tags{ get; set; }

        /// <summary>
        /// 页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageIndex")]
        public ulong? PageIndex{ get; set; }

        /// <summary>
        /// 页大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filter.", this.Filter);
            this.SetParamArrayObj(map, prefix + "Sorter.", this.Sorter);
            this.SetParamArraySimple(map, prefix + "RiskTags.", this.RiskTags);
            this.SetParamArraySimple(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "PageIndex", this.PageIndex);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
        }
    }
}

