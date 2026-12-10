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

namespace TencentCloud.Ims.V20200713.Models
{
    using System.Collections.Generic;

    public class OcrResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 场景识别结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scene")]
        public string Scene{ get; set; }

        /// <summary>
        /// 建议您拿到判断结果后的执行操作。
        /// 建议值，Block：建议屏蔽，Review：建议复审，Pass：建议通过
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// 恶意标签，Normal：正常，Porn：色情，Abuse：谩骂，Ad：广告，Custom：自定义词库。
        /// 以及令人反感、不安全或不适宜的内容类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// 子标签检测结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubLabel")]
        public string SubLabel{ get; set; }

        /// <summary>
        /// 该标签模型命中的分值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Score")]
        public ulong? Score{ get; set; }

        /// <summary>
        /// ocr结果详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Details")]
        public OcrTextDetail[] Details{ get; set; }

        /// <summary>
        /// ocr识别出的文本结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// 是否命中结果，0 未命中 1命中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitFlag")]
        public ulong? HitFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Scene", this.Scene);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "SubLabel", this.SubLabel);
            this.SetParamSimple(map, prefix + "Score", this.Score);
            this.SetParamArrayObj(map, prefix + "Details.", this.Details);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "HitFlag", this.HitFlag);
        }
    }
}

