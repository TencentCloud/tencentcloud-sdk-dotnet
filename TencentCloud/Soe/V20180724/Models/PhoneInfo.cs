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

namespace TencentCloud.Soe.V20180724.Models
{
    using System.Collections.Generic;

    public class PhoneInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 当前音节语音起始时间点，单位为ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemBeginTime")]
        public long? MemBeginTime{ get; set; }

        /// <summary>
        /// 当前音节语音终止时间点，单位为ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemEndTime")]
        public long? MemEndTime{ get; set; }

        /// <summary>
        /// 音节发音准确度，取值范围[-1, 100]，当取-1时指完全不匹配
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PronAccuracy")]
        public float? PronAccuracy{ get; set; }

        /// <summary>
        /// 当前音节是否检测为重音
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectedStress")]
        public bool? DetectedStress{ get; set; }

        /// <summary>
        /// 当前音节，当前评测识别的音素
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// 当前音节是否应为重音
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stress")]
        public bool? Stress{ get; set; }

        /// <summary>
        /// 参考音素，在单词诊断模式下，代表标准音素
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferencePhone")]
        public string ReferencePhone{ get; set; }

        /// <summary>
        /// 当前词与输入语句的匹配情况，0：匹配单词、1：新增单词、2：缺少单词、3：错读的词、4：未录入单词。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchTag")]
        public long? MatchTag{ get; set; }

        /// <summary>
        /// 参考字符，在单词诊断模式下，代表音素对应的原始文本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferenceLetter")]
        public string ReferenceLetter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MemBeginTime", this.MemBeginTime);
            this.SetParamSimple(map, prefix + "MemEndTime", this.MemEndTime);
            this.SetParamSimple(map, prefix + "PronAccuracy", this.PronAccuracy);
            this.SetParamSimple(map, prefix + "DetectedStress", this.DetectedStress);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "Stress", this.Stress);
            this.SetParamSimple(map, prefix + "ReferencePhone", this.ReferencePhone);
            this.SetParamSimple(map, prefix + "MatchTag", this.MatchTag);
            this.SetParamSimple(map, prefix + "ReferenceLetter", this.ReferenceLetter);
        }
    }
}

