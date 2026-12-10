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

namespace TencentCloud.Vtc.V20240223.Models
{
    using System.Collections.Generic;

    public class SubmitVideoTranslateJobRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 视频地址URL。
        /// 格式要求：支持 mp4、mov 。
        /// 时长要求：【10-300】秒。
        /// fps 要求：【15-60】fps
        /// 分辨率要求：单边像素要求在 【540~1920】 之间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoUrl")]
        public string VideoUrl{ get; set; }

        /// <summary>
        /// 源语言：zh(中文), en(英文)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcLang")]
        public string SrcLang{ get; set; }

        /// <summary>
        /// 目标语种：
        /// zh(简体中文)、en(英语)、ar(阿拉伯语)、de(德语)、es(西班牙语)、fr(法语)、id(印尼语)、it(意大利语)、ja(日语)、ko(韩语)、ms(马来语)、pt(葡萄牙语)、ru(俄语)、th(泰语)、tr(土耳其语)、vi(越南语)
        /// 示例值：ar(阿拉伯语)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstLang")]
        public string DstLang{ get; set; }

        /// <summary>
        /// 当音频 URL 不为空时，默认以音频驱动视频任务口型。
        /// 格式要求：支持 mp3、m4a、acc、wav 格式。
        /// 时长要求：【10~300】秒
        /// 大小要求：不超过 100M。
        /// 示例值：http://xxx/audio.mp3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioUrl")]
        public string AudioUrl{ get; set; }

        /// <summary>
        /// 是否需要去除VideoUrl或AudioUrl中背景音，取值范围：0-不需要，1-需要，默认0 。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoveVocal")]
        public long? RemoveVocal{ get; set; }

        /// <summary>
        /// 是否需要确认翻译结果0：不需要，1：需要
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confirm")]
        public long? Confirm{ get; set; }

        /// <summary>
        /// 是否开启口型驱动，0：不开启，1：开启。默认开启。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LipSync")]
        public long? LipSync{ get; set; }

        /// <summary>
        /// 音色种别：一种音色种别对应一种不同区域的音色
        /// 1）目标语种为小语种(非zh,en)时，该项为必填
        /// 2）目标语种为zh,en时，该项为非必填，若填入，则对应填入的音色
        /// 
        /// 具体音色包含请见“支持音色种别列表”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceType")]
        public string VoiceType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VideoUrl", this.VideoUrl);
            this.SetParamSimple(map, prefix + "SrcLang", this.SrcLang);
            this.SetParamSimple(map, prefix + "DstLang", this.DstLang);
            this.SetParamSimple(map, prefix + "AudioUrl", this.AudioUrl);
            this.SetParamSimple(map, prefix + "RemoveVocal", this.RemoveVocal);
            this.SetParamSimple(map, prefix + "Confirm", this.Confirm);
            this.SetParamSimple(map, prefix + "LipSync", this.LipSync);
            this.SetParamSimple(map, prefix + "VoiceType", this.VoiceType);
        }
    }
}

