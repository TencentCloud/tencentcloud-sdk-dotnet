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

namespace TencentCloud.Drm.V20181115.Models
{
    using System.Collections.Generic;

    public class CreateLicenseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DRM方案类型，接口取值：WIDEVINE，FAIRPLAY。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrmType")]
        public string DrmType{ get; set; }

        /// <summary>
        /// Base64编码的终端设备License Request数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseRequest")]
        public string LicenseRequest{ get; set; }

        /// <summary>
        /// 内容类型，接口取值：VodVideo,LiveVideo。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentType")]
        public string ContentType{ get; set; }

        /// <summary>
        /// 授权播放的Track列表。
        /// 该值为空时，默认授权所有track播放。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tracks")]
        public string[] Tracks{ get; set; }

        /// <summary>
        /// 播放策略参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlaybackPolicy")]
        public PlaybackPolicy PlaybackPolicy{ get; set; }

        /// <summary>
        /// Widevine安全级别，接口取值[L1, L2, L3]。
        /// 安全级别定义参考Widevine安全级别定义。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WidevineSecurityLevel")]
        public string WidevineSecurityLevel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DrmType", this.DrmType);
            this.SetParamSimple(map, prefix + "LicenseRequest", this.LicenseRequest);
            this.SetParamSimple(map, prefix + "ContentType", this.ContentType);
            this.SetParamArraySimple(map, prefix + "Tracks.", this.Tracks);
            this.SetParamObj(map, prefix + "PlaybackPolicy.", this.PlaybackPolicy);
            this.SetParamSimple(map, prefix + "WidevineSecurityLevel", this.WidevineSecurityLevel);
        }
    }
}

