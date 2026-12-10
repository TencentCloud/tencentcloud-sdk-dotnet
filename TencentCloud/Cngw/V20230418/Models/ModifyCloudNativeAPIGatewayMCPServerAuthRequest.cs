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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class ModifyCloudNativeAPIGatewayMCPServerAuthRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网关实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>MCP服务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerId")]
        public string ServerId{ get; set; }

        /// <summary>
        /// <p>认证类型</p><p>枚举值：</p><ul><li>None： 无认证</li><li>ApiKey： API Key认证</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public string AuthType{ get; set; }

        /// <summary>
        /// <p>JWT认证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JWTAuthConfig")]
        public AIGWJWTAuthPluginConfig JWTAuthConfig{ get; set; }

        /// <summary>
        /// <p>OAuth认证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OAuthAuthConfig")]
        public AIGWOAuthAuthPluginConfig OAuthAuthConfig{ get; set; }

        /// <summary>
        /// <p>OIDC认证配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OIDCAuthConfig")]
        public AIGWOIDCAuthPluginConfig OIDCAuthConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ServerId", this.ServerId);
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamObj(map, prefix + "JWTAuthConfig.", this.JWTAuthConfig);
            this.SetParamObj(map, prefix + "OAuthAuthConfig.", this.OAuthAuthConfig);
            this.SetParamObj(map, prefix + "OIDCAuthConfig.", this.OIDCAuthConfig);
        }
    }
}

