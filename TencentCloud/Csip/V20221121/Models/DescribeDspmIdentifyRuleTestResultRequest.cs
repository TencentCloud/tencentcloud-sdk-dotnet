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

    public class DescribeDspmIdentifyRuleTestResultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>规则类型</p><p>枚举值：</p><ul><li>structured： 结构化规则</li><li>unstructrued： 非结构化规则</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleType")]
        public string RuleType{ get; set; }

        /// <summary>
        /// <p>规则内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleContent")]
        public string RuleContent{ get; set; }

        /// <summary>
        /// <p>数据项id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public ulong? RuleId{ get; set; }

        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>结构化测试内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StructuredTestContent")]
        public DspmIdentifyRuleStructuredTestItem[] StructuredTestContent{ get; set; }

        /// <summary>
        /// <p>非结构化测试内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnStructuredTestContent")]
        public string UnStructuredTestContent{ get; set; }

        /// <summary>
        /// <p>操作来源：空/dspm=数据库风险监测入口，cos=对象存储风险监测入口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationSource")]
        public string OperationSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleType", this.RuleType);
            this.SetParamSimple(map, prefix + "RuleContent", this.RuleContent);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArrayObj(map, prefix + "StructuredTestContent.", this.StructuredTestContent);
            this.SetParamSimple(map, prefix + "UnStructuredTestContent", this.UnStructuredTestContent);
            this.SetParamSimple(map, prefix + "OperationSource", this.OperationSource);
        }
    }
}

