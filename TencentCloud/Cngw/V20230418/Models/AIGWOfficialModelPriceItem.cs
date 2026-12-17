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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWOfficialModelPriceItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>单价类型</p><p>枚举值：</p><ul><li>Fixed： 固定价</li><li>Tiered： 阶梯价</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceType")]
        public string PriceType{ get; set; }

        /// <summary>
        /// <p>单价计量单位</p><p>枚举值：</p><ul><li>Per1KTokens： 每1千Tokens</li><li>Per1MTokens： 每1百万Tokens</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceUnit")]
        public string PriceUnit{ get; set; }

        /// <summary>
        /// <p>货币单位</p><p>枚举值：</p><ul><li>CNY： 人民币元</li></ul><p>当前仅支持CNY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// <p>模型输入单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputPrice")]
        public string InputPrice{ get; set; }

        /// <summary>
        /// <p>缓存命中模型输入单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedInputPrice")]
        public string CachedInputPrice{ get; set; }

        /// <summary>
        /// <p>模型输出单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputPrice")]
        public string OutputPrice{ get; set; }

        /// <summary>
        /// <p>阶梯价配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tiers")]
        public AIGWLLMModelPriceTier[] Tiers{ get; set; }

        /// <summary>
        /// <p>分时段计费单价配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimePeriods")]
        public AIGWModelPriceTimePeriodItem[] TimePeriods{ get; set; }

        /// <summary>
        /// <p>分时段计价未命中任何时段时使用的默认价格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultPrice")]
        public AIGWModelPriceDefaultPrice DefaultPrice{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PriceType", this.PriceType);
            this.SetParamSimple(map, prefix + "PriceUnit", this.PriceUnit);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamSimple(map, prefix + "InputPrice", this.InputPrice);
            this.SetParamSimple(map, prefix + "CachedInputPrice", this.CachedInputPrice);
            this.SetParamSimple(map, prefix + "OutputPrice", this.OutputPrice);
            this.SetParamArrayObj(map, prefix + "Tiers.", this.Tiers);
            this.SetParamArrayObj(map, prefix + "TimePeriods.", this.TimePeriods);
            this.SetParamObj(map, prefix + "DefaultPrice.", this.DefaultPrice);
        }
    }
}

