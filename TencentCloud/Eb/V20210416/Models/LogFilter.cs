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

namespace TencentCloud.Eb.V20210416.Models
{
    using System.Collections.Generic;

    public class LogFilter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 过滤字段名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// 运算符，全等 eq，不等 neq，相似 like，排除相似 not like,  小于 lt，小于且等于 lte，大于 gt，大于且等于 gte，在范围内 range，不在范围内 norange
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }

        /// <summary>
        /// 过滤值,范围运算需要同时输入两个值，以英文逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// 该层级filters逻辑关系，取值 "AND" 或 "OR"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// LogFilters数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public LogFilters[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

