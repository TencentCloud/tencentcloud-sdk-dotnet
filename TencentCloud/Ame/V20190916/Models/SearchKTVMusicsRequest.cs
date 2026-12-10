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

namespace TencentCloud.Ame.V20190916.Models
{
    using System.Collections.Generic;

    public class SearchKTVMusicsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 搜索关键词
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyWord")]
        public string KeyWord{ get; set; }

        /// <summary>
        /// 分页返回的起始偏移量，默认值：0。将返回第 Offset 到第 Offset+Limit-1 条。
        /// 取值范围：Offset + Limit 不超过5000。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 分页返回的起始偏移量，默认值：50。将返回第 Offset 到第 Offset+Limit-1 条。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 排序方式。默认按照匹配度排序
        /// <li> Sort.Field 可选 CreateTime</li>
        /// <li> Sort.Order 可选 Desc </li>
        /// <li> 当 KeyWord 不为空时，Sort.Field 字段无效， 搜索结果将以匹配度排序。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public SortBy Sort{ get; set; }

        /// <summary>
        /// 标签 ID 集合，匹配集合指定所有 ID 。
        /// <li>数组长度限制：10。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public string[] TagIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KeyWord", this.KeyWord);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamObj(map, prefix + "Sort.", this.Sort);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
        }
    }
}

