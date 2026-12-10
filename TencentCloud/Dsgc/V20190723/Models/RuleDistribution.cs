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

    public class RuleDistribution : TencentCloud.Common.AbstractModel
    {
        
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
        /// 分级id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelId")]
        public long? LevelId{ get; set; }

        /// <summary>
        /// 分级名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelName")]
        public string LevelName{ get; set; }

        /// <summary>
        /// 规则数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleCnt")]
        public long? RuleCnt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "LevelId", this.LevelId);
            this.SetParamSimple(map, prefix + "LevelName", this.LevelName);
            this.SetParamSimple(map, prefix + "RuleCnt", this.RuleCnt);
        }
    }
}

