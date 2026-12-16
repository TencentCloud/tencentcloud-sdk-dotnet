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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class RulePayloadItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>条件字段名，须为该接口条件字段声明中已注册的 Key；与 Option、Value 组成叶子条件，Groups 为空时生效，未注册会返回字段未注册错误</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldKey")]
        public string FieldKey{ get; set; }

        /// <summary>
        /// <p>条件操作符。通用取值：eq、neq、like、nlike、ilike（包含文本，不区分大小写）、nilike、gt、lt、egt、elt、any（数组列）；like/ilike 按字面子串匹配，% 与 _ 会转义。具体字段可用操作符以该接口条件字段声明的子集为准，未声明的操作符会被拒绝</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Option")]
        public string Option{ get; set; }

        /// <summary>
        /// <p>条件值列表，同一条件多个值之间按 OR 连接（等价 IN 语义）；为空时该条件被跳过；模糊匹配时自动包裹 % 并转义通配符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string[] Value{ get; set; }

        /// <summary>
        /// <p>嵌套条件组，递归引用本结构；非空时本节点为分组节点，组内条件由本节点的 RelateOption 连接，叶子节点传空数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Groups")]
        public RulePayloadItem[] Groups{ get; set; }

        /// <summary>
        /// <p>组内条件关系操作符，取值 and 或 or，用于当前节点下多个子条件（含嵌套组）的连接；子条件多于 1 个时必须显式指定</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RelateOption")]
        public string RelateOption{ get; set; }

        /// <summary>
        /// <p>条件值类型，取值 string、int、float、bool、json；用于条件值的校验与转换</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValueType")]
        public string ValueType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FieldKey", this.FieldKey);
            this.SetParamSimple(map, prefix + "Option", this.Option);
            this.SetParamArraySimple(map, prefix + "Value.", this.Value);
            this.SetParamArrayObj(map, prefix + "Groups.", this.Groups);
            this.SetParamSimple(map, prefix + "RelateOption", this.RelateOption);
            this.SetParamSimple(map, prefix + "ValueType", this.ValueType);
        }
    }
}

