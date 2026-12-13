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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class AigcImageTaskUsage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>输入文本的 Token 数目。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTextTokens")]
        public long? InputTextTokens{ get; set; }

        /// <summary>
        /// <p>输入图片的 Token 数目</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputImageTokens")]
        public long? InputImageTokens{ get; set; }

        /// <summary>
        /// <p>输出图片的 Token 数目</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputImageTokens")]
        public long? OutputImageTokens{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InputTextTokens", this.InputTextTokens);
            this.SetParamSimple(map, prefix + "InputImageTokens", this.InputImageTokens);
            this.SetParamSimple(map, prefix + "OutputImageTokens", this.OutputImageTokens);
        }
    }
}

