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

namespace TencentCloud.Tione.V20191022.Models
{
    using System.Collections.Generic;

    public class DescribeTrainingJobsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 偏移量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 限制数目
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 创建时间晚于
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTimeAfter")]
        public string CreationTimeAfter{ get; set; }

        /// <summary>
        /// 创建时间早于
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTimeBefore")]
        public string CreationTimeBefore{ get; set; }

        /// <summary>
        /// 根据名称过滤
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameContains")]
        public string NameContains{ get; set; }

        /// <summary>
        /// 根据状态过滤
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusEquals")]
        public string StatusEquals{ get; set; }

        /// <summary>
        /// 过滤条件。
        /// instance-name - String - 是否必填：否 -（过滤条件）按照名称过滤。
        /// search-by-name - String - 是否必填：否 -（过滤条件）按照名称检索，模糊匹配。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "CreationTimeAfter", this.CreationTimeAfter);
            this.SetParamSimple(map, prefix + "CreationTimeBefore", this.CreationTimeBefore);
            this.SetParamSimple(map, prefix + "NameContains", this.NameContains);
            this.SetParamSimple(map, prefix + "StatusEquals", this.StatusEquals);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

