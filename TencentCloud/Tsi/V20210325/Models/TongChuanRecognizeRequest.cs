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

namespace TencentCloud.Tsi.V20210325.Models
{
    using System.Collections.Generic;

    public class TongChuanRecognizeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 一段完整的语音对应一个SessionUuid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionUuid")]
        public string SessionUuid{ get; set; }

        /// <summary>
        /// 源语言，支持：
        /// zh：中文
        /// en：英语
        /// ja：日语
        /// ko：韩语
        /// yue：粤语
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }

        /// <summary>
        /// 目标语言，各源语言的目标语言支持列表如下
        /// <li>zh（中文）：en（英语）、ja（日语）、ko（韩语）、yue（粤语）</li>
        /// <li>en（英语）：zh（中文）</li>
        /// <li>ja（日语）：zh（中文）</li>
        /// <li>ko（韩语）：zh（中文）</li>
        /// <li>yue（粤语）：zh（中文）</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Target")]
        public string Target{ get; set; }

        /// <summary>
        /// 语音编码类型，1-pcm
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioFormat")]
        public ulong? AudioFormat{ get; set; }

        /// <summary>
        /// 语音分片的序号，从0开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Seq")]
        public ulong? Seq{ get; set; }

        /// <summary>
        /// 语音开始的时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Utc")]
        public ulong? Utc{ get; set; }

        /// <summary>
        /// 是否最后一片语音分片，0-否，1-是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsEnd")]
        public ulong? IsEnd{ get; set; }

        /// <summary>
        /// 翻译时机，0-不翻译 2-句子实时翻译
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslateTime")]
        public ulong? TranslateTime{ get; set; }

        /// <summary>
        /// 语音分片内容进行 Base64 编码后的字符串。音频内容需包含有效并可识别的文本信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Data")]
        public string Data{ get; set; }

        /// <summary>
        /// TTS播报控制参数	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TTS")]
        public TTS TTS{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SessionUuid", this.SessionUuid);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "Target", this.Target);
            this.SetParamSimple(map, prefix + "AudioFormat", this.AudioFormat);
            this.SetParamSimple(map, prefix + "Seq", this.Seq);
            this.SetParamSimple(map, prefix + "Utc", this.Utc);
            this.SetParamSimple(map, prefix + "IsEnd", this.IsEnd);
            this.SetParamSimple(map, prefix + "TranslateTime", this.TranslateTime);
            this.SetParamSimple(map, prefix + "Data", this.Data);
            this.SetParamObj(map, prefix + "TTS.", this.TTS);
        }
    }
}

