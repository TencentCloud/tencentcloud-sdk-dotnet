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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class AuthConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>授权方式。</p><p>枚举值：</p><ul><li>0：无鉴权</li><li>1：API Key 鉴权</li><li>2：CAM 授权</li><li>3：OAuth 2.0 授权</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public long? AuthType{ get; set; }

        /// <summary>
        /// <p>API Key授权配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyAuthConfig")]
        public ApiKeyAuthConfig ApiKeyAuthConfig{ get; set; }

        /// <summary>
        /// <p>CAM授权配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CamAuthConfig")]
        public CamAuthConfig CamAuthConfig{ get; set; }

        /// <summary>
        /// <p>OAuth2.0授权配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OAuthConfig")]
        public OAuthConfig OAuthConfig{ get; set; }

        /// <summary>
        /// <p>AccessKey授权配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyAuthConfig")]
        public AccessKeyAuthConfig AccessKeyAuthConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamObj(map, prefix + "ApiKeyAuthConfig.", this.ApiKeyAuthConfig);
            this.SetParamObj(map, prefix + "CamAuthConfig.", this.CamAuthConfig);
            this.SetParamObj(map, prefix + "OAuthConfig.", this.OAuthConfig);
            this.SetParamObj(map, prefix + "AccessKeyAuthConfig.", this.AccessKeyAuthConfig);
        }
    }
}

