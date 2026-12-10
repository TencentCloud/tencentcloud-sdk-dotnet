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

    public class CreateEncryptKeysRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 使用的DRM方案类型，接口取值WIDEVINE、FAIRPLAY、NORMALAES。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DrmType")]
        public string DrmType{ get; set; }

        /// <summary>
        /// 设置的加密密钥列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keys")]
        public KeyParam[] Keys{ get; set; }

        /// <summary>
        /// 一个加密内容的唯一标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentId")]
        public string ContentId{ get; set; }

        /// <summary>
        /// 内容类型。接口取值VodVideo,LiveVideo。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentType")]
        public string ContentType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DrmType", this.DrmType);
            this.SetParamArrayObj(map, prefix + "Keys.", this.Keys);
            this.SetParamSimple(map, prefix + "ContentId", this.ContentId);
            this.SetParamSimple(map, prefix + "ContentType", this.ContentType);
        }
    }
}

