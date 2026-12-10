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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class WhiteModelUsage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>上下文输入累计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTokens")]
        public long? InputTokens{ get; set; }

        /// <summary>
        /// <p>原始输入里命中缓存的部分（input_tokens 的子集）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedReadTokens")]
        public long? CachedReadTokens{ get; set; }

        /// <summary>
        /// <p>新写入缓存的部分（input_tokens 的子集）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheWriteTokens")]
        public long? CacheWriteTokens{ get; set; }

        /// <summary>
        /// <p>模型输出累计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputTokens")]
        public long? OutputTokens{ get; set; }

        /// <summary>
        /// <p>总的上下文累计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTokens")]
        public long? TotalTokens{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InputTokens", this.InputTokens);
            this.SetParamSimple(map, prefix + "CachedReadTokens", this.CachedReadTokens);
            this.SetParamSimple(map, prefix + "CacheWriteTokens", this.CacheWriteTokens);
            this.SetParamSimple(map, prefix + "OutputTokens", this.OutputTokens);
            this.SetParamSimple(map, prefix + "TotalTokens", this.TotalTokens);
        }
    }
}

