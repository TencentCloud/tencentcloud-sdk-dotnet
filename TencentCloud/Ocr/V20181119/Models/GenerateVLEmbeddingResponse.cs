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

    public class GenerateVLEmbeddingResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>向量化结果列表。单条图文混合输入可能返回多个向量。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public EmbeddingObject[] Data{ get; set; }

        /// <summary>
        /// <p>输入 Token 数，多模态场景含图像、视频折算的 Token。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTokens")]
        public long? InputTokens{ get; set; }

        /// <summary>
        /// <p>总 Token 数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTokens")]
        public long? TotalTokens{ get; set; }

        /// <summary>
        /// <p>输入 token 用量明细，按输入模态拆分，某模态无输入时对应字段为 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTokensDetails")]
        public InputTokensDetailsObject InputTokensDetails{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Data.", this.Data);
            this.SetParamSimple(map, prefix + "InputTokens", this.InputTokens);
            this.SetParamSimple(map, prefix + "TotalTokens", this.TotalTokens);
            this.SetParamObj(map, prefix + "InputTokensDetails.", this.InputTokensDetails);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

