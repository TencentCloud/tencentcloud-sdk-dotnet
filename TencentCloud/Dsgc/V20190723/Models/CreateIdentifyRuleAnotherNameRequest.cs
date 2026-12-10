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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class CreateIdentifyRuleAnotherNameRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DSPA实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DspaId")]
        public string DspaId{ get; set; }

        /// <summary>
        /// 合规组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceId")]
        public long? ComplianceId{ get; set; }

        /// <summary>
        /// 规则绑定的分类id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryId")]
        public long? CategoryId{ get; set; }

        /// <summary>
        /// 规则id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public long? RuleId{ get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// 规则别名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnotherName")]
        public string AnotherName{ get; set; }

        /// <summary>
        /// 别名规则id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasRuleId")]
        public long? AliasRuleId{ get; set; }

        /// <summary>
        /// 别名规则名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliasRuleName")]
        public string AliasRuleName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DspaId", this.DspaId);
            this.SetParamSimple(map, prefix + "ComplianceId", this.ComplianceId);
            this.SetParamSimple(map, prefix + "CategoryId", this.CategoryId);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "AnotherName", this.AnotherName);
            this.SetParamSimple(map, prefix + "AliasRuleId", this.AliasRuleId);
            this.SetParamSimple(map, prefix + "AliasRuleName", this.AliasRuleName);
        }
    }
}

