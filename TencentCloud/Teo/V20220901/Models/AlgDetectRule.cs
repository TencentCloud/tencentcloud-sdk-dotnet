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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class AlgDetectRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 规则id。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleID")]
        public long? RuleID{ get; set; }

        /// <summary>
        /// 规则名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// 规则开关。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// 自定义规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlgConditions")]
        public AclCondition[] AlgConditions{ get; set; }

        /// <summary>
        /// Cookie校验和会话行为分析。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlgDetectSession")]
        public AlgDetectSession AlgDetectSession{ get; set; }

        /// <summary>
        /// 客户端行为校验。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlgDetectJS")]
        public AlgDetectJS[] AlgDetectJS{ get; set; }

        /// <summary>
        /// 更新时间。仅出参使用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleID", this.RuleID);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamArrayObj(map, prefix + "AlgConditions.", this.AlgConditions);
            this.SetParamObj(map, prefix + "AlgDetectSession.", this.AlgDetectSession);
            this.SetParamArrayObj(map, prefix + "AlgDetectJS.", this.AlgDetectJS);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

