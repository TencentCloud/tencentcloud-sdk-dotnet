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

namespace TencentCloud.Vm.V20200709.Models
{
    using System.Collections.Generic;

    public class MediaModerationConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否使用OCR，默认为true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseOCR")]
        public bool? UseOCR{ get; set; }

        /// <summary>
        /// 是否使用音频，默认为true。视频场景下，默认为 false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseAudio")]
        public bool? UseAudio{ get; set; }

        /// <summary>
        /// 图片取帧频率, 单位（秒/帧），默认 5， 可选 1 ～ 300
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageFrequency")]
        public long? ImageFrequency{ get; set; }

        /// <summary>
        /// 音频片段长度。单位为：秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioFrequency")]
        public long? AudioFrequency{ get; set; }

        /// <summary>
        /// 临时文件存储位置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentOutput")]
        public FileOutput SegmentOutput{ get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackUrl")]
        public string CallbackUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UseOCR", this.UseOCR);
            this.SetParamSimple(map, prefix + "UseAudio", this.UseAudio);
            this.SetParamSimple(map, prefix + "ImageFrequency", this.ImageFrequency);
            this.SetParamSimple(map, prefix + "AudioFrequency", this.AudioFrequency);
            this.SetParamObj(map, prefix + "SegmentOutput.", this.SegmentOutput);
            this.SetParamSimple(map, prefix + "CallbackUrl", this.CallbackUrl);
        }
    }
}

