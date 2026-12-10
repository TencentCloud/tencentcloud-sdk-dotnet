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

    public class BizLicenseOCRRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>图片的 Base64 值。<br>支持的图片格式：PNG、JPG、JPEG，暂不支持 GIF 格式。<br>支持的图片大小：所下载图片经Base64编码后不超过 7M。图片下载时间不超过 3 秒。<br>图片的 ImageUrl、ImageBase64 必须提供一个，如果都提供，只使用 ImageUrl。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageBase64")]
        public string ImageBase64{ get; set; }

        /// <summary>
        /// <p>图片的 Url 地址。<br>支持的图片格式：PNG、JPG、JPEG，暂不支持 GIF 格式。<br>支持的图片大小：所下载图片经 Base64 编码后不超过 7M。图片下载时间不超过 3 秒。<br>图片存储于腾讯云的 Url 可保障更高的下载速度和稳定性，建议图片存储于腾讯云。<br>非腾讯云存储的 Url 速度和稳定性可能受一定影响。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageUrl")]
        public string ImageUrl{ get; set; }

        /// <summary>
        /// <p>是否返回告警码，默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCopyWarn")]
        public bool? EnableCopyWarn{ get; set; }

        /// <summary>
        /// <p>是否返回自动拼接的有效期，默认为true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnablePeriodComplete")]
        public bool? EnablePeriodComplete{ get; set; }

        /// <summary>
        /// <p>是否支持营业类证件识别（包括营业执照和非营业执照的其他证件），默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableBusinessCertificate")]
        public bool? EnableBusinessCertificate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageBase64", this.ImageBase64);
            this.SetParamSimple(map, prefix + "ImageUrl", this.ImageUrl);
            this.SetParamSimple(map, prefix + "EnableCopyWarn", this.EnableCopyWarn);
            this.SetParamSimple(map, prefix + "EnablePeriodComplete", this.EnablePeriodComplete);
            this.SetParamSimple(map, prefix + "EnableBusinessCertificate", this.EnableBusinessCertificate);
        }
    }
}

