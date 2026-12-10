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

namespace TencentCloud.Ai3d.V20250513.Models
{
    using System.Collections.Generic;

    public class ViewImage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 视角类型。
        /// 取值：back、left、right
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewType")]
        public string ViewType{ get; set; }

        /// <summary>
        /// 图片Url地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewImageUrl")]
        public string ViewImageUrl{ get; set; }

        /// <summary>
        /// 图片base64地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewImageBase64")]
        public string ViewImageBase64{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ViewType", this.ViewType);
            this.SetParamSimple(map, prefix + "ViewImageUrl", this.ViewImageUrl);
            this.SetParamSimple(map, prefix + "ViewImageBase64", this.ViewImageBase64);
        }
    }
}

