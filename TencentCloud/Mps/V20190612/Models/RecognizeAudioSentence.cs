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

    public class RecognizeAudioSentence : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 在音频中的起始时间，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Start")]
        public float? Start{ get; set; }

        /// <summary>
        /// 在音频中的截止时间，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("End")]
        public float? End{ get; set; }

        /// <summary>
        /// 音频识别结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// 字词时间戳结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WordsInfo")]
        public WordResult[] WordsInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Start", this.Start);
            this.SetParamSimple(map, prefix + "End", this.End);
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamArrayObj(map, prefix + "WordsInfo.", this.WordsInfo);
        }
    }
}

