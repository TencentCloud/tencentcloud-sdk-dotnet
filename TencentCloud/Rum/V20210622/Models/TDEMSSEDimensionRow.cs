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

namespace TencentCloud.Rum.V20210622.Models
{
    using System.Collections.Generic;

    public class TDEMSSEDimensionRow : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>维度取值。空值保留为空字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DimensionValue")]
        public string DimensionValue{ get; set; }

        /// <summary>
        /// <p>该取值的对话次数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConversationCount")]
        public long? ConversationCount{ get; set; }

        /// <summary>
        /// <p>该取值上当前指标的值。没有可计算样本时为 null。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public float? Value{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DimensionValue", this.DimensionValue);
            this.SetParamSimple(map, prefix + "ConversationCount", this.ConversationCount);
            this.SetParamSimple(map, prefix + "Value", this.Value);
        }
    }
}

