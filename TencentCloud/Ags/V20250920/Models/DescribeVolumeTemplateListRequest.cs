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

    public class DescribeVolumeTemplateListRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>VolumeTemplate ID 精确过滤列表，单次最多 100 个，格式为 volt-xxxxxxxx</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeTemplateIds")]
        public string[] VolumeTemplateIds{ get; set; }

        /// <summary>
        /// <p>VolumeTemplate 名称精确过滤列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeTemplateNames")]
        public string[] VolumeTemplateNames{ get; set; }

        /// <summary>
        /// <p>通用过滤条件；不同 Filter 之间为 AND，同一 Filter 的 Values 之间为 OR</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// <p>分页偏移量，从 0 开始，默认值为 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>单次返回数量，默认值为 20，最大值为 100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "VolumeTemplateIds.", this.VolumeTemplateIds);
            this.SetParamArraySimple(map, prefix + "VolumeTemplateNames.", this.VolumeTemplateNames);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

