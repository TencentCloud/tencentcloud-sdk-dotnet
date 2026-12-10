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

    public class SmartSubtitleTaskTransTextSegmentItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>识别片段置信度。取值：0~100。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public float? Confidence{ get; set; }

        /// <summary>
        /// <p>识别片段起始的偏移时间，单位：秒。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTimeOffset")]
        public float? StartTimeOffset{ get; set; }

        /// <summary>
        /// <p>识别片段终止的偏移时间，单位：秒。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimeOffset")]
        public float? EndTimeOffset{ get; set; }

        /// <summary>
        /// <p>识别文本。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// <p>翻译文本。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trans")]
        public string Trans{ get; set; }

        /// <summary>
        /// <p>字词时间戳信息。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Wordlist")]
        public WordResult[] Wordlist{ get; set; }

        /// <summary>
        /// <p>说话人ID（如启用说话人识别）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerId")]
        public string SpeakerId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Confidence", this.Confidence);
            this.SetParamSimple(map, prefix + "StartTimeOffset", this.StartTimeOffset);
            this.SetParamSimple(map, prefix + "EndTimeOffset", this.EndTimeOffset);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "Trans", this.Trans);
            this.SetParamArrayObj(map, prefix + "Wordlist.", this.Wordlist);
            this.SetParamSimple(map, prefix + "SpeakerId", this.SpeakerId);
        }
    }
}

