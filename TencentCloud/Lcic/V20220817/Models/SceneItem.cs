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

namespace TencentCloud.Lcic.V20220817.Models
{
    using System.Collections.Generic;

    public class SceneItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 场景名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scene")]
        public string Scene{ get; set; }

        /// <summary>
        /// logo地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogoUrl")]
        public string LogoUrl{ get; set; }

        /// <summary>
        /// 主页地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HomeUrl")]
        public string HomeUrl{ get; set; }

        /// <summary>
        /// 自定义的js
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JSUrl")]
        public string JSUrl{ get; set; }

        /// <summary>
        /// 自定义的css
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CSSUrl")]
        public string CSSUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Scene", this.Scene);
            this.SetParamSimple(map, prefix + "LogoUrl", this.LogoUrl);
            this.SetParamSimple(map, prefix + "HomeUrl", this.HomeUrl);
            this.SetParamSimple(map, prefix + "JSUrl", this.JSUrl);
            this.SetParamSimple(map, prefix + "CSSUrl", this.CSSUrl);
        }
    }
}

