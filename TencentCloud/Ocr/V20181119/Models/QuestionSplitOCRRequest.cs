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

    public class QuestionSplitOCRRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>图片/PDF的 Url 地址。要求图片经Base64编码后不超过10M，分辨率建议600*800以上，支持PNG、JPG、JPEG、BMP、PDF格式。图片下载时间不超过 3 秒。图片存储于腾讯云的 Url 可保障更高的下载速度和稳定性，建议图片存储于腾讯云。非腾讯云存储的 Url 速度和稳定性可能受一定影响。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>图片/PDF的 Base64 值。要求Base64不超过10M，分辨率建议600*800以上，支持PNG、JPG、JPEG、BMP、PDF格式。图片的 ImageUrl、ImageBase64 必须提供一个，如果都提供，只使用 ImageUrl。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageBase64")]
        public string ImageBase64{ get; set; }

        /// <summary>
        /// <p>是否开启PDF识别，默认值为false，开启后可同时支持图片和PDF的识别。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPdf")]
        public bool? IsPdf{ get; set; }

        /// <summary>
        /// <p>需要识别的PDF页面的对应页码，仅支持PDF单页识别，当上传文件为PDF且IsPdf参数值为true时有效，默认值为1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PdfPageNumber")]
        public ulong? PdfPageNumber{ get; set; }

        /// <summary>
        /// <p>是否开启切边增强和弯曲矫正【<strong>更新大模型版图像切边矫正，效果强劲</strong>】,默认为false不开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableImageCrop")]
        public bool? EnableImageCrop{ get; set; }

        /// <summary>
        /// <p>是否只返回检测框，默认false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableOnlyDetectBorder")]
        public bool? EnableOnlyDetectBorder{ get; set; }

        /// <summary>
        /// <p>模型选择，默认true<br>true:  使用hunyuan多模态推理模型，推理效果更强（题目框选、手写答案坐标定位能力更优，但不返回题目选项和题目类型信息）<br>false: 使用youtu模型(结构化信息更全面，但手写答案坐标精度一般)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseNewModel")]
        public bool? UseNewModel{ get; set; }

        /// <summary>
        /// <p>是否开启单题跨栏检测，默认false</p><p>true:开启，跨栏检测耗时更长（+10s）<br>false:关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowCrossColumn")]
        public bool? AllowCrossColumn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "ImageBase64", this.ImageBase64);
            this.SetParamSimple(map, prefix + "IsPdf", this.IsPdf);
            this.SetParamSimple(map, prefix + "PdfPageNumber", this.PdfPageNumber);
            this.SetParamSimple(map, prefix + "EnableImageCrop", this.EnableImageCrop);
            this.SetParamSimple(map, prefix + "EnableOnlyDetectBorder", this.EnableOnlyDetectBorder);
            this.SetParamSimple(map, prefix + "UseNewModel", this.UseNewModel);
            this.SetParamSimple(map, prefix + "AllowCrossColumn", this.AllowCrossColumn);
        }
    }
}

