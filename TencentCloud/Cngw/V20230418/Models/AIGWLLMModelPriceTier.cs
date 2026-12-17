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

    public class AIGWLLMModelPriceTier : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>阶梯价阶梯索引</p><p>取值范围：[1, 5]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TierIndex")]
        public long? TierIndex{ get; set; }

        /// <summary>
        /// <p>最小输入Token数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinPromptTokens")]
        public long? MinPromptTokens{ get; set; }

        /// <summary>
        /// <p>模型输入单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputPrice")]
        public string InputPrice{ get; set; }

        /// <summary>
        /// <p>模型输出单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputPrice")]
        public string OutputPrice{ get; set; }

        /// <summary>
        /// <p>最大输入Token数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxPromptTokens")]
        public long? MaxPromptTokens{ get; set; }

        /// <summary>
        /// <p>缓存命中模型输入单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedInputPrice")]
        public string CachedInputPrice{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TierIndex", this.TierIndex);
            this.SetParamSimple(map, prefix + "MinPromptTokens", this.MinPromptTokens);
            this.SetParamSimple(map, prefix + "InputPrice", this.InputPrice);
            this.SetParamSimple(map, prefix + "OutputPrice", this.OutputPrice);
            this.SetParamSimple(map, prefix + "MaxPromptTokens", this.MaxPromptTokens);
            this.SetParamSimple(map, prefix + "CachedInputPrice", this.CachedInputPrice);
        }
    }
}

