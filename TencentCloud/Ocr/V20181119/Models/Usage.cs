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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class Usage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>输入 Token 数，包含文本 Token 与图像视觉 Token。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromptTokens")]
        public long? PromptTokens{ get; set; }

        /// <summary>
        /// <p>输出 Token 数，按 OCR 结果 JSON 字符串计算。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompletionTokens")]
        public long? CompletionTokens{ get; set; }

        /// <summary>
        /// <p>总 Token 数 = PromptTokens + CompletionTokens，作为计费口径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTokens")]
        public long? TotalTokens{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PromptTokens", this.PromptTokens);
            this.SetParamSimple(map, prefix + "CompletionTokens", this.CompletionTokens);
            this.SetParamSimple(map, prefix + "TotalTokens", this.TotalTokens);
        }
    }
}

