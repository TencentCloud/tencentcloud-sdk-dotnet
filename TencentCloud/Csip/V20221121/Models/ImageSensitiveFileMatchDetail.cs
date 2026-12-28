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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ImageSensitiveFileMatchDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>风险起始所在行号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartLine")]
        public ulong? StartLine{ get; set; }

        /// <summary>
        /// <p>风险结束所在行号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndLine")]
        public ulong? EndLine{ get; set; }

        /// <summary>
        /// <p>脱敏后的风险信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchData")]
        public string MatchData{ get; set; }

        /// <summary>
        /// <p>命中规则id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// <p>命中规则名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// <p>命中规则分类</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// <p>规则描述信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>风险修复建议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixSuggestion")]
        public string FixSuggestion{ get; set; }

        /// <summary>
        /// <p>风险级别</p><p>枚举值：</p><ul><li>LOW： 低风险</li><li>MEDIUM： 中分线</li><li>HIGH： 高风险</li><li>CRITICAL： 严重风险</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartLine", this.StartLine);
            this.SetParamSimple(map, prefix + "EndLine", this.EndLine);
            this.SetParamSimple(map, prefix + "MatchData", this.MatchData);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "FixSuggestion", this.FixSuggestion);
            this.SetParamSimple(map, prefix + "Level", this.Level);
        }
    }
}

