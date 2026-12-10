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

namespace TencentCloud.Tmt.V20180321.Models
{
    using System.Collections.Generic;

    public class ImageTranslateLLMResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>图片数据的Base64字符串，输出格式为JPG。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public string Data{ get; set; }

        /// <summary>
        /// <p>原文本主要源语言。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// <p>目标翻译语言。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Target")]
        public string Target{ get; set; }

        /// <summary>
        /// <p>图片中的全部原文本。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceText")]
        public string SourceText{ get; set; }

        /// <summary>
        /// <p>图片中全部译文。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetText")]
        public string TargetText{ get; set; }

        /// <summary>
        /// <p>逆时针图片角度，取值范围为0-359</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Angle")]
        public float? Angle{ get; set; }

        /// <summary>
        /// <p>翻译详情信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransDetails")]
        public TransDetail[] TransDetails{ get; set; }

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
            this.SetParamSimple(map, prefix + "Data", this.Data);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Target", this.Target);
            this.SetParamSimple(map, prefix + "SourceText", this.SourceText);
            this.SetParamSimple(map, prefix + "TargetText", this.TargetText);
            this.SetParamSimple(map, prefix + "Angle", this.Angle);
            this.SetParamArrayObj(map, prefix + "TransDetails.", this.TransDetails);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

