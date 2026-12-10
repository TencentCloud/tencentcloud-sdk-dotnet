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

namespace TencentCloud.Vclm.V20240523.Models
{
    using System.Collections.Generic;

    public class SubmitPortraitSingJobRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 传入音频URL地址，音频要求：
        /// - 音频时长：2秒 - 60秒
        /// - 音频格式：mp3、wav、m4a
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioUrl")]
        public string AudioUrl{ get; set; }

        /// <summary>
        /// 传入图片URL地址，图片要求：
        /// - 图片格式：jpg、jpeg、png、bmp、webp
        /// - 图片分辨率：192～4096
        /// - 图片大小：不超过10M
        /// - 图片宽高比：图片【宽：高】在1:2到2:1范围内
        /// - 图片内容：避免上传无人脸、无宠物脸或脸部过小、不完整、不清晰、偏转角度过大、嘴部被遮挡的图片。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// 传入图片Base64编码，编码后请求体大小不超过10M。
        /// 图片Base64编码与URL地址必传其一，如果都传以ImageBase64为准。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageBase64")]
        public string ImageBase64{ get; set; }

        /// <summary>
        /// 唱演模式，默认使用人像模式。
        /// Person：人像模式，仅支持上传人像图片，人像生成效果更好，如果图中未检测到有效人脸将被拦截，生成时会将视频短边分辨率放缩至512。
        /// Pet：宠物模式，支持宠物等非人像图片，固定生成512:512分辨率视频。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// 生成视频尺寸。可选取值："512:512"。
        /// 
        /// 人像模式下，如果不传该参数，默认生成视频的短边分辨率为512，长边分辨率不固定、由模型根据生成效果自动适配得到。如需固定生成分辨率可传入512:512。
        /// 
        /// 宠物模式下，如果不传该参数，默认将脸部唱演视频回贴原图，生成视频分辨率与原图一致。如不需要脸部回贴，仅保留脸部唱演视频，可传入512:512。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public string Resolution{ get; set; }

        /// <summary>
        /// 为生成视频添加标识的开关，默认为1。 
        /// 1：添加标识；
        ///  0：不添加标识；
        /// 其他数值：默认按1处理。 
        /// 建议您使用显著标识来提示，该视频是 AI 生成的视频。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogoAdd")]
        public long? LogoAdd{ get; set; }

        /// <summary>
        /// 标识内容设置。 默认在生成视频的右下角添加“视频由 AI 生成”字样，您可根据自身需要替换为其他的标识图片。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogoParam")]
        public LogoParam LogoParam{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AudioUrl", this.AudioUrl);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "ImageBase64", this.ImageBase64);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamSimple(map, prefix + "LogoAdd", this.LogoAdd);
            this.SetParamObj(map, prefix + "LogoParam.", this.LogoParam);
        }
    }
}

