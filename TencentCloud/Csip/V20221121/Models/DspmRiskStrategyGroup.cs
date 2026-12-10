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

    public class DspmRiskStrategyGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>策略类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyType")]
        public string StrategyType{ get; set; }

        /// <summary>
        /// <p>策略名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>策略类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyCategory")]
        public string StrategyCategory{ get; set; }

        /// <summary>
        /// <p>是否启用。0-禁用 1-启用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsEnabled")]
        public long? IsEnabled{ get; set; }

        /// <summary>
        /// <p>命中次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitCount")]
        public long? HitCount{ get; set; }

        /// <summary>
        /// <p>风险类型。risk-风险；alarm-告警。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskType")]
        public string RiskType{ get; set; }

        /// <summary>
        /// <p>策略列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyList")]
        public DspmRiskStrategy[] StrategyList{ get; set; }

        /// <summary>
        /// <p>规则来源</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleSource")]
        public string RuleSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StrategyType", this.StrategyType);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "StrategyCategory", this.StrategyCategory);
            this.SetParamSimple(map, prefix + "IsEnabled", this.IsEnabled);
            this.SetParamSimple(map, prefix + "HitCount", this.HitCount);
            this.SetParamSimple(map, prefix + "RiskType", this.RiskType);
            this.SetParamArrayObj(map, prefix + "StrategyList.", this.StrategyList);
            this.SetParamSimple(map, prefix + "RuleSource", this.RuleSource);
        }
    }
}

