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

    public class QuestionAnswerAgentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>图片的 Base64 值，不包含 data: 前缀，解码后不超过 20MB。支持 PNG、JPG、JPEG、BMP、GIF、WEBP、HEIC、HEIF、TIFF 格式。ImageBase64 与 ImageUrl 至少需传入其一，都传入时以 ImageBase64 为准。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageBase64")]
        public string ImageBase64{ get; set; }

        /// <summary>
        /// <p>图片的 URL 地址，最大长度 2048 字符，图片下载时间不超过 3 秒。支持格式同 ImageBase64。建议图片存储于腾讯云，可保障更高的下载速度和稳定性。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>是否开启切边增强（含弯曲矫正与方向矫正）。默认为 true。关闭时不返回 ImagePreprocess 事件；开启后增强失败会自动使用原图继续处理，不影响结果返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCropEnhance")]
        public bool? EnableCropEnhance{ get; set; }

        /// <summary>
        /// <p>是否补齐题干与作答应答原文。默认为 false。开启后会在 Complete 事件中补齐 Question 与 Answer 的文本内容，并额外返回 Struct 阶段的 Progress 事件，处理耗时相应增加。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableQuestionText")]
        public bool? EnableQuestionText{ get; set; }

        /// <summary>
        /// <p>题目信息输出配置。当前版本暂不生效，可省略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuestionConfigMap")]
        public QuestionConfig QuestionConfigMap{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageBase64", this.ImageBase64);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "EnableCropEnhance", this.EnableCropEnhance);
            this.SetParamSimple(map, prefix + "EnableQuestionText", this.EnableQuestionText);
            this.SetParamObj(map, prefix + "QuestionConfigMap.", this.QuestionConfigMap);
        }
    }
}

