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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class DescribeUserRolesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 列举的数量限制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 列举的偏移位置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 按照arn模糊列举
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fuzzy")]
        public string Fuzzy{ get; set; }

        /// <summary>
        /// 返回结果按照该字段排序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortBy")]
        public string SortBy{ get; set; }

        /// <summary>
        /// 正序或者倒序，例如：desc
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sorting")]
        public string Sorting{ get; set; }

        /// <summary>
        /// 是否设置为常驻：1非常驻（默认）、2常驻（仅能设置一个常驻）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefault")]
        public long? IsDefault{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Fuzzy", this.Fuzzy);
            this.SetParamSimple(map, prefix + "SortBy", this.SortBy);
            this.SetParamSimple(map, prefix + "Sorting", this.Sorting);
            this.SetParamSimple(map, prefix + "IsDefault", this.IsDefault);
        }
    }
}

