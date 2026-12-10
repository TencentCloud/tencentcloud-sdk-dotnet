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

    public class EraseHandwrittenImageOCRRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 图片/PDF的 Base64 值。要求Base64不超过10M，分辨率建议600*800以上，支持PNG、JPG、JPEG、BMP、PDF格式。图片的 ImageUrl、ImageBase64 必须提供一个，如果都提供，只使用 ImageUrl。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageBase64")]
        public string ImageBase64{ get; set; }

        /// <summary>
        /// 图片/PDF的 Url 地址。要求图片经Base64编码后不超过10M，分辨率建议600*800以上，支持PNG、JPG、JPEG、BMP、PDF格式。图片下载时间不超过 3 秒。图片存储于腾讯云的 Url 可保障更高的下载速度和稳定性，建议图片存储于腾讯云。非腾讯云存储的 Url 速度和稳定性可能受一定影响。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// 需要识别的PDF页面的对应页码，仅支持PDF单页识别，默认值为1。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PdfPageNumber")]
        public long? PdfPageNumber{ get; set; }

        /// <summary>
        /// 0表示关闭切边，默认为0
        /// 1表示开启切边
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Crop")]
        public long? Crop{ get; set; }

        /// <summary>
        /// 0表示关闭弯曲矫正，默认为0
        /// 1表示开启弯曲矫正
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Deskew")]
        public long? Deskew{ get; set; }

        /// <summary>
        /// 0表示关闭增强锐化，默认为0
        /// 1表示开启增强锐化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sharpen")]
        public long? Sharpen{ get; set; }

        /// <summary>
        /// 0表示返回黑白图像
        /// 1表示返回彩色图像，默认为1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Grayscale")]
        public long? Grayscale{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageBase64", this.ImageBase64);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "PdfPageNumber", this.PdfPageNumber);
            this.SetParamSimple(map, prefix + "Crop", this.Crop);
            this.SetParamSimple(map, prefix + "Deskew", this.Deskew);
            this.SetParamSimple(map, prefix + "Sharpen", this.Sharpen);
            this.SetParamSimple(map, prefix + "Grayscale", this.Grayscale);
        }
    }
}

