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

namespace TencentCloud.Ga2.V20250115.Models
{
    using System.Collections.Generic;

    public class RuleCondition : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>七层转发规则条件类型</p><p>枚举值：</p><ul><li>Path： Path</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleConditionType")]
        public string RuleConditionType{ get; set; }

        /// <summary>
        /// <p>七层转发规则条件值</p><p>参数格式：当 PathMatchType 为 LEGACY 时，只允许大小写字母、数字及 $ - _ . + / &amp; ~ @ : 单引号；当 PathMatchType 为 REGEX 或 REGEX_IGNORE_CASE 时，为 PCRE 兼容的正则表达式（不带 ~ 前缀），只允许大小写字母、数字及 . - _ / = ? ~ ^ * $ : ( ) [ ] + | ! &amp; 单引号 @ 反斜杠；</p><p>入参限制：数组长度不能超过1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleConditionValue")]
        public string[] RuleConditionValue{ get; set; }

        /// <summary>
        /// <p>七层转发规则路径匹配类型</p><p>枚举值：</p><ul><li>LEGACY： 精确匹配</li><li>REGEX： 正则匹配（区分大小写）</li><li>REGEX_IGNORE_CASE： 正则匹配（不区分大小写）</li></ul><p>默认值：LEGACY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathMatchType")]
        public string PathMatchType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleConditionType", this.RuleConditionType);
            this.SetParamArraySimple(map, prefix + "RuleConditionValue.", this.RuleConditionValue);
            this.SetParamSimple(map, prefix + "PathMatchType", this.PathMatchType);
        }
    }
}

