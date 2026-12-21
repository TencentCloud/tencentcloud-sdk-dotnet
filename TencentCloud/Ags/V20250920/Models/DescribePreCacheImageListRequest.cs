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

namespace TencentCloud.Ags.V20250920.Models
{
    using System.Collections.Generic;

    public class DescribePreCacheImageListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>查询过滤条件。支持 pre-cache-image-id、image、image-digest、image-registry-type、status 和 source-type。</p><p>入参限制：最多传入 10 项。仅普通镜像支持 pre-cache-image-repository-id，镜像卷不支持该条件。</p><p>不同条件之间为“且”，同一条件的多个取值之间为“或”。image 按前缀匹配，不传 status 时返回所有状态。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// <p>返回数据列数</p><p>取值范围：[1, 100]</p><p>默认值：20</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxResults")]
        public long? MaxResults{ get; set; }

        /// <summary>
        /// <p>NextToken是每个页面唯一的分页令牌。使用返回的令牌再次调用以检索下一页。需要保持所有其他参数不变。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextToken")]
        public string NextToken{ get; set; }

        /// <summary>
        /// <p>默认 false；仅控制是否返回精确总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedTotalCount")]
        public bool? NeedTotalCount{ get; set; }

        /// <summary>
        /// <p>返回数量</p><p>取值范围：[1, 100]</p><p>默认值：20</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>普通分页的起始偏移量</p><p>默认值：0</p><p>取值为非负整数，查询镜像卷时最大为 20000。与 Limit 配合使用，不能与 MaxResults 或 NextToken 同时使用。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>预热资源类型</p><p>枚举值：</p><ul><li>image： 普通镜像</li><li>image_volume： 镜像卷</li></ul><p>默认值：image</p><p>查询镜像卷时请指定 image_volume。一次仅查询一种资源。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreCacheType")]
        public string PreCacheType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "MaxResults", this.MaxResults);
            this.SetParamSimple(map, prefix + "NextToken", this.NextToken);
            this.SetParamSimple(map, prefix + "NeedTotalCount", this.NeedTotalCount);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "PreCacheType", this.PreCacheType);
        }
    }
}

