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

namespace TencentCloud.Eiam.V20210420.Models
{
    using System.Collections.Generic;

    public class ModifyApplicationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用ID，是应用的全局唯一标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// 安全级别。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecureLevel")]
        public string SecureLevel{ get; set; }

        /// <summary>
        /// 应用展示名称，长度限制：32个字符。 默认与应用名字相同。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// 应用状态，true表示启用，false表示禁用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppStatus")]
        public bool? AppStatus{ get; set; }

        /// <summary>
        /// 应用图标图片访问地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IconUrl")]
        public string IconUrl{ get; set; }

        /// <summary>
        /// 描述。长度不超过128。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "SecureLevel", this.SecureLevel);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "AppStatus", this.AppStatus);
            this.SetParamSimple(map, prefix + "IconUrl", this.IconUrl);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

