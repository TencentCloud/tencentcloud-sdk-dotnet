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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class DescribePolicyConditionListConfigManual : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>检测方式</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalcType")]
        public DescribePolicyConditionListConfigManualCalcType CalcType{ get; set; }

        /// <summary>
        /// <p>检测阈值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalcValue")]
        public DescribePolicyConditionListConfigManualCalcValue CalcValue{ get; set; }

        /// <summary>
        /// <p>持续时间</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContinueTime")]
        public DescribePolicyConditionListConfigManualContinueTime ContinueTime{ get; set; }

        /// <summary>
        /// <p>数据周期</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public DescribePolicyConditionListConfigManualPeriod Period{ get; set; }

        /// <summary>
        /// <p>持续周期个数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodNum")]
        public DescribePolicyConditionListConfigManualPeriodNum PeriodNum{ get; set; }

        /// <summary>
        /// <p>聚合方式</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatType")]
        public DescribePolicyConditionListConfigManualStatType StatType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "CalcType.", this.CalcType);
            this.SetParamObj(map, prefix + "CalcValue.", this.CalcValue);
            this.SetParamObj(map, prefix + "ContinueTime.", this.ContinueTime);
            this.SetParamObj(map, prefix + "Period.", this.Period);
            this.SetParamObj(map, prefix + "PeriodNum.", this.PeriodNum);
            this.SetParamObj(map, prefix + "StatType.", this.StatType);
        }
    }
}

